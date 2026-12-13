using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RoyalTreatment.Api.Auth;
using RoyalTreatment.Api.Middleware;
using RoyalTreatment.Core.Contracts;
using RoyalTreatment.Core.Errors;
using RoyalTreatment.Core.Options;
using RoyalTreatment.Core.Time;
using RoyalTreatment.Infrastructure;
using RoyalTreatment.Infrastructure.Persistence;
using RoyalTreatment.Services;

// ── Utility mode: `dotnet run -- hash-password <password>` prints a hash for Admin:PasswordHash ──
if (args.Length == 2 && args[0] == "hash-password")
{
    Console.WriteLine(PasswordHashing.Hash(args[1]));
    return;
}

var builder = WebApplication.CreateBuilder(args);

// Railway (and most PaaS hosts) tell the app which port to listen on
if (Environment.GetEnvironmentVariable("PORT") is { Length: > 0 } port)
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

// ── Options ──
builder.Services.Configure<AdminOptions>(builder.Configuration.GetSection(AdminOptions.Section));
builder.Services.Configure<BookingOptions>(builder.Configuration.GetSection(BookingOptions.Section));
builder.Services.Configure<StudioOptions>(builder.Configuration.GetSection(StudioOptions.Section));
builder.Services.AddSingleton(sp => StudioTime.FromId(sp.GetRequiredService<IOptions<BookingOptions>>().Value.TimeZone));

// ── Layers ──
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddBookingServices();

builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // Malformed JSON / wrong types get the same error shape as everything else
        options.InvalidModelStateResponseFactory = ctx =>
        {
            var fields = ctx.ModelState
                .Where(e => e.Value?.Errors.Count > 0)
                .ToDictionary(
                    e => FieldName(e.Key),
                    e => "This value isn't valid.");
            return new BadRequestObjectResult(new ErrorResponse(ErrorCodes.ValidationFailed, "Please fix the highlighted fields.", fields));
        };
    });

// Keys that sign the admin cookie live in Postgres, so redeploys don't log the admin out
builder.Services.AddDataProtection()
    .SetApplicationName("RoyalTreatment")
    .PersistKeysToDbContext<RoyalTreatmentDbContext>();

// ── Auth: one admin, HTTP-only session cookie (no tokens readable by JavaScript) ──
var sameSite = Enum.TryParse<SameSiteMode>(builder.Configuration["Auth:CookieSameSite"], true, out var parsed)
    ? parsed
    : SameSiteMode.Strict;

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "rt_admin";
        options.Cookie.HttpOnly = true;
        // Strict when the site proxies /api (same site). Set Auth__CookieSameSite=None only if
        // the site calls the API on another domain directly.
        options.Cookie.SameSite = sameSite;
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;

        // API: answer 401/403 instead of redirecting to a login page
        options.Events.OnRedirectToLogin = ctx => WriteError(ctx.Response, 401, ErrorCodes.Unauthorized, "Please sign in again.");
        options.Events.OnRedirectToAccessDenied = ctx => WriteError(ctx.Response, 403, ErrorCodes.Unauthorized, "You don't have access to this.");
    });
builder.Services.AddAuthorization();

// ── CORS (only needed if the website calls the API on a different domain) ──
var allowedOrigins = (builder.Configuration["Cors:AllowedOrigins"] ?? "")
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
{
    if (allowedOrigins.Length > 0)
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .WithMethods("GET", "POST", "PUT", "DELETE")
            .AllowCredentials();
    }
}));

// ── Rate limiting, per client IP ──
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (ctx, token) =>
        await ctx.HttpContext.Response.WriteAsJsonAsync(
            new ErrorResponse(ErrorCodes.RateLimited, "Too many requests. Please wait a minute and try again."), token);

    options.AddPolicy(RateLimitPolicies.Login, http => FixedWindow(http, 5, TimeSpan.FromMinutes(1)));
    options.AddPolicy(RateLimitPolicies.PublicRead, http => FixedWindow(http, 120, TimeSpan.FromMinutes(1)));
    options.AddPolicy(RateLimitPolicies.BookingWrite, http => FixedWindow(http, 10, TimeSpan.FromMinutes(10)));
});

// Railway sits behind a proxy: trust X-Forwarded-For/Proto for client IPs and HTTPS
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

// ── Apply database migrations on startup (creates tables + seed data on first deploy) ──
if (app.Configuration.GetValue("Database:MigrateOnStartup", true))
{
    await MigrateAsync(app);
}

app.UseForwardedHeaders();
app.UseMiddleware<ErrorHandlingMiddleware>();

// Security headers on every API response
app.Use(async (ctx, next) =>
{
    var h = ctx.Response.Headers;
    h.XContentTypeOptions = "nosniff";
    h.XFrameOptions = "DENY";
    h["Referrer-Policy"] = "no-referrer";
    h.ContentSecurityPolicy = "default-src 'none'; frame-ancestors 'none'";
    h.CacheControl = "no-store";
    await next();
});

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/api/v1/health", async (RoyalTreatmentDbContext db, CancellationToken ct) =>
    await db.Database.CanConnectAsync(ct)
        ? Results.Ok(new { status = "ok" })
        : Results.Json(new { status = "database unavailable" }, statusCode: 503));

app.MapControllers();

app.Run();

// ── Helpers ──

static RateLimitPartition<string> FixedWindow(HttpContext http, int permits, TimeSpan window) =>
    RateLimitPartition.GetFixedWindowLimiter(
        http.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = permits, Window = window, QueueLimit = 0 });

static Task WriteError(HttpResponse response, int status, string code, string message)
{
    response.StatusCode = status;
    return response.WriteAsJsonAsync(new ErrorResponse(code, message));
}

// "$.serviceId" / "ServiceId" → "serviceId", to match the JSON the client sent
static string FieldName(string key)
{
    var name = key.StartsWith("$.") ? key[2..] : key;
    if (string.IsNullOrEmpty(name) || name == "request") return "form";
    return char.ToLowerInvariant(name[0]) + name[1..];
}

static async Task MigrateAsync(WebApplication app)
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    for (var attempt = 1; ; attempt++)
    {
        try
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<RoyalTreatmentDbContext>();
            if (attempt == 1)
            {
                var conn = db.Database.GetDbConnection(); // host + database name only, never the password
                logger.LogInformation("Connecting to database '{Database}' on {Host}", conn.Database, conn.DataSource);
            }
            await db.Database.MigrateAsync();
            logger.LogInformation("Database is up to date");
            return;
        }
        catch (Exception ex) when (attempt < 5)
        {
            // The database may still be starting on a fresh deploy
            logger.LogWarning(ex, "Migration attempt {Attempt} failed; retrying", attempt);
            await Task.Delay(TimeSpan.FromSeconds(attempt * 3));
        }
    }
}

public partial class Program;
