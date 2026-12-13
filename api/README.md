# Royal Treatment API

ASP.NET Core 9 + PostgreSQL back end for online booking and the `/rt-admin` panel.

## Structure

```
api/
├── RoyalTreatment.Api/             HTTP only: thin controllers, error middleware, Program.cs
├── RoyalTreatment.Core/            Entities, DTOs, interfaces, error codes, options (no EF/ASP.NET)
├── RoyalTreatment.Services/        Business rules, one folder per feature
│   ├── Catalog/                    treatments + add-ons, totals a selection
│   ├── Schedule/                   weekly hours + special dates
│   ├── Availability/               open start times (SlotCalculator = pure math)
│   ├── Booking/                    public booking, cancel, .ics
│   └── Appointments/               admin create / edit / delete
├── RoyalTreatment.Infrastructure/  EF Core + Npgsql, repositories, migrations, seed (Seed/services.json)
└── RoyalTreatment.Tests/           xUnit, in-memory fakes (no database needed)
```

Dependency direction: Api → Services → Core ← Infrastructure.

## Endpoints

All under `/api/v1`. Errors always look like `{ "code": "...", "message": "...", "fields": { ... } }`.

**Public**

| Method | Route | |
|---|---|---|
| GET | `/services` | Treatments + add-ons |
| GET | `/availability?serviceId=3&addOnIds=4,30&from=2027-01-04&to=2027-01-10` | Open start times per day |
| POST | `/bookings` | Book (send an `Idempotency-Key` header) |
| GET | `/bookings/{token}` | Look up a booking from the private link |
| POST | `/bookings/{token}/cancel` | Customer cancels |
| GET | `/bookings/{token}/calendar.ics` | Add-to-calendar file |
| POST | `/auth/login`, `/auth/logout`; GET `/auth/me` | Admin session |
| GET | `/health` | Includes a database check |

**Admin** (login cookie required)

| Method | Route | |
|---|---|---|
| GET | `/admin/appointments?from=&to=` | Calendar range |
| GET/PUT/DELETE | `/admin/appointments/{id}` | DELETE is a soft cancel |
| POST | `/admin/appointments` | `allowOutsideHours` lets the admin book after hours |
| GET | `/admin/schedule` | Weekly hours + special dates |
| PUT | `/admin/schedule/weekly` | All 7 days |
| POST | `/admin/schedule/overrides` | Add a special date, or a range with `endDate` (e.g. a week off) |
| DELETE | `/admin/schedule/overrides/{yyyy-MM-dd}` | Remove one day |
| DELETE | `/admin/schedule/overrides?from=&to=` | Remove a range |

Error codes: `VALIDATION_FAILED`, `SLOT_UNAVAILABLE`, `OUTSIDE_HOURS`, `TOO_SOON`, `TOO_FAR_AHEAD`,
`IN_THE_PAST`, `SERVICE_UNAVAILABLE`, `NOT_FOUND`, `CANCEL_TOO_LATE`, `ALREADY_CANCELLED`,
`RATE_LIMITED`, `UNAUTHORIZED`, `SERVER_ERROR`.

## Double-booking protection

1. Availability is recomputed from live data on every booking request (stale pages can't slip through).
2. A Postgres `EXCLUDE USING gist` constraint rejects overlapping `Booked` appointments, so two
   simultaneous requests can never both succeed.
3. `Idempotency-Key` makes a double-tap return the first booking instead of creating two.

## Deploy to Railway

1. **New project → Deploy from GitHub repo**, pick this repo.
2. In the service's **Settings → Root Directory**, enter `/api`. Railway finds `Dockerfile` and `railway.json`.
3. **New → Database → PostgreSQL** in the same project.
4. In the API service's **Variables**, add:

   | Variable | Value |
   |---|---|
   | `DATABASE_URL` | `${{Postgres.DATABASE_URL}}` (reference to the Postgres service) |
   | `Admin__Username` | `rtadmin` |
   | `Admin__PasswordHash` | output of `dotnet run --project RoyalTreatment.Api -- hash-password "<password>"` |
   | `Studio__Address` | studio street address (shows in calendar invites), optional |
   | `Studio__PublicSiteUrl` | the website URL, e.g. `https://www.royaltreatmentskincare.net` |

5. **Settings → Networking → Generate Domain**. Open `https://<domain>/api/v1/health` — it should say `ok`.

On first start the app applies migrations: it creates the tables, the no-overlap constraint,
all 42 services and the weekly hours. Later deploys only apply new migrations.

### Connecting the website

The admin login cookie is `SameSite=Strict`, so the website should reach the API on **its own
domain** by proxying `/api`. On Vercel, add to `vercel.json`:

```json
{ "rewrites": [{ "source": "/api/:path*", "destination": "https://<railway-domain>/api/:path*" }] }
```

This repo's `vercel.json` already does that for the Railway domain. Every "Book" button on the
site uses the built-in booking page.

To run the website locally against the live API, create `.env.local` (not committed) with
`API_PROXY_TARGET=https://royal-treatment-skincare-production.up.railway.app`, then `npm run dev`.

If you'd rather call Railway directly from the browser instead, set `VITE_API_BASE_URL` on the
website, and on the API set `Cors__AllowedOrigins=https://your-site` and `Auth__CookieSameSite=None`.
(Safari may block that cross-site admin cookie, which is why the proxy is recommended.)

## Booking rules (env vars override)

| Setting | Default |
|---|---|
| `Booking__SlotIntervalMinutes` | 30 |
| `Booking__BufferMinutes` | 0 |
| `Booking__MinNoticeMinutes` | 120 |
| `Booking__MaxAdvanceDays` | 90 |
| `Booking__CancelCutoffHours` | 24 |
| `Booking__TimeZone` | America/Los_Angeles |

## Local development

```bash
dotnet test                                    # unit tests, no database needed
dotnet ef migrations add <Name> --project RoyalTreatment.Infrastructure --startup-project RoyalTreatment.Infrastructure --output-dir Persistence/Migrations
```

Running the API locally needs a Postgres connection (`ConnectionStrings__DefaultConnection` or `DATABASE_URL`).
