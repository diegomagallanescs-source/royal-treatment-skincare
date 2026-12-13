# Royal Treatment API — production image for Railway.
# Build context is this api/ folder (set Railway's Root Directory to /api).

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Restore first so package downloads are cached between builds
COPY RoyalTreatment.sln ./
COPY RoyalTreatment.Api/RoyalTreatment.Api.csproj RoyalTreatment.Api/
COPY RoyalTreatment.Core/RoyalTreatment.Core.csproj RoyalTreatment.Core/
COPY RoyalTreatment.Services/RoyalTreatment.Services.csproj RoyalTreatment.Services/
COPY RoyalTreatment.Infrastructure/RoyalTreatment.Infrastructure.csproj RoyalTreatment.Infrastructure/
RUN dotnet restore RoyalTreatment.Api/RoyalTreatment.Api.csproj

COPY RoyalTreatment.Api/ RoyalTreatment.Api/
COPY RoyalTreatment.Core/ RoyalTreatment.Core/
COPY RoyalTreatment.Services/ RoyalTreatment.Services/
COPY RoyalTreatment.Infrastructure/ RoyalTreatment.Infrastructure/
RUN dotnet publish RoyalTreatment.Api/RoyalTreatment.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Time zone data so "America/Los_Angeles" resolves (DST-aware studio hours)
RUN apt-get update \
    && apt-get install -y --no-install-recommends tzdata \
    && rm -rf /var/lib/apt/lists/*

ENV ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true

COPY --from=build /app .

# Run as the non-root user the base image provides
USER $APP_UID

# Railway injects PORT; Program.cs listens on it (defaults to 8080 otherwise)
EXPOSE 8080
ENTRYPOINT ["dotnet", "RoyalTreatment.Api.dll"]
