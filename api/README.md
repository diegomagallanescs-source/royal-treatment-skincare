# Royal Treatment API

ASP.NET Core 9 back end for the `/rt-admin` panel. Right now it only handles admin
login; appointments, availability and services endpoints come next (with PostgreSQL).

## Run locally

```bash
# Terminal 1 — API on http://localhost:5080
cd api/RoyalTreatment.Api
dotnet run

# Terminal 2 — website on http://localhost:5173 (proxies /api to the API)
npm run dev
```

Open http://localhost:5173/#/rt-admin. The dev login is set in `appsettings.Development.json`.

## Endpoints

| Method | Route | Auth |
|---|---|---|
| POST | `/api/v1/auth/login` | public, 5 attempts/min per IP |
| POST | `/api/v1/auth/logout` | public |
| GET | `/api/v1/auth/me` | admin cookie |
| GET | `/api/v1/health` | public |

## Security notes

- There is exactly one admin account, defined in config. No sign-up endpoint exists.
- Only a PBKDF2 hash of the password is stored, never the password itself.
- The session is an HTTP-only, `SameSite=Strict` cookie, so JavaScript can't read it and
  other sites can't send it.
- Wrong username and wrong password return the same message.

## Production settings (Railway environment variables)

`appsettings.json` ships with an empty admin account, so login is disabled until you set:

```
Admin__Username=rtadmin
Admin__PasswordHash=<output of the command below>
```

Generate a hash (use a stronger password than the dev one for production):

```bash
dotnet run -- hash-password "your-new-password"
```

The site and API should be served from the same domain (for example a Vercel rewrite of
`/api/*` to the Railway URL), because the `SameSite=Strict` cookie is not sent across sites.
