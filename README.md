# Sistemi i Monitorimit Territorial (Demo)

MVP lokal me:
- SQL Server Spatial (`GEOMETRY`, SRID 6870)
- .NET 8 Web API (JWT + GeoJSON)
- React + Leaflet (hartë dhe login)

## Struktura

- `database/001_init_schema.sql` - skema + indekse + seed data demo
- `backend/` - API
- `frontend/` - web app
- `docs/setup-local-demo.md` - udhëzuesi i ekzekutimit lokal

## Nisje e shpejtë

1. Ekzekuto `database/001_init_schema.sql` në SQL Server.
2. Nis API:
   - `cd backend`
   - `dotnet run`
3. Nis frontend:
   - `cd frontend`
   - `npm install`
   - `npm run dev`

Detaje të plota: `docs/setup-local-demo.md`.
