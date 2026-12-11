# ProEventos

The demo is split into an Angular storefront for Vercel and an ASP.NET Core API. The original Angular 14 source is preserved in `FRONT/ProEventos-App`; the modern storefront is in `FRONT/ProEventos.Storefront`.

## Run locally

1. From this directory, run `dotnet run --project BACK/src/ProEventos.API`. Development uses a local SQLite file and needs no database server.
2. In `FRONT/ProEventos.Storefront`, use Node.js 24.15+ and run `npm install`, then `npm start`.
3. Open `http://localhost:4200`. The local API base URL is in `FRONT/ProEventos.Storefront/public/runtime-config.json`.

Development enables `Demo:InitializeDatabase`, which creates the schema with `EnsureCreated` and inserts three illustrative events when empty. Use a new SQLite database: this does not update an existing schema. The API exposes read-only `GET /api/Eventos` and `GET /api/Eventos/{id}` endpoints.

## Deploy

- **Vercel:** set the project root to `FRONT/ProEventos.Storefront` and add `API_BASE_URL` with the HTTPS base URL of the deployed API, without `/api`.
- The API and database need an independently chosen hosting provider. Configure `Database__Provider`, `ConnectionStrings__ProEventos` and the exact Vercel origin in `Cors__AllowedOrigins__0`. Never commit credentials.

Automatic schema creation and demo data are disabled outside Development unless explicitly enabled. `EnsureCreated` is only suitable for a disposable demo database; a tested, versioned migration strategy is required before deploying or upgrading a persistent database.

The original EF Core 5 SQLite migration history has been retained, but it does not
describe the current demo model or a SQL Server schema. Do not apply it to Azure
SQL as-is. The database migration strategy must be completed and tested for each
supported provider before deploying the API.
