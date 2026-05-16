# Setup lokal i demo-s

Ky projekt përfshin:
- `database/`: skriptin SQL për skemën, spatial index dhe seed data.
- `backend/`: .NET 8 Web API me JWT + endpoint-e GeoJSON.
- `frontend/`: React + Vite + Tailwind + Leaflet.

## 1) Krijo databazën në SQL Server

1. Hap SSMS dhe krijo DB:
   - `MonitorimTerritorial`
2. Ekzekuto skriptin:
   - `database/001_init_schema.sql`

Ky skript krijon:
- skemën `mt`
- tabelat `roles`, `users`, `bashki`, `anomali_ilegale`, `audit_log`
- indekset (përfshirë spatial)
- view/procedure për konsum API
- seed data demo për `Kamëz` dhe `Fushë-Krujë`

## 2) Nis backend-in (.NET 8)

Nga folderi `backend`:

```powershell
dotnet restore
dotnet build
dotnet run
```

API do ekspozohet në:
- `http://localhost:5000` (sipas defaults lokale)
- Swagger: `http://localhost:5000/swagger`

### Kredenciale demo

Përdoruesit seed janë:
- `analist.demo`
- `inspektor.demo`
- `admin`

Password demo (fallback për hash placeholder):
- `demo123!`

## 3) Nis frontend-in (React)

Nga folderi `frontend`:

```powershell
npm install
npm run dev
```

Aplikacioni hapet në:
- `http://localhost:5173`

## 4) Rrjedha që duhet të funksionojë

1. Hyr me `analist.demo / demo123!`.
2. Frontend thërret `POST /api/auth/login`.
3. Merr token JWT dhe bën `GET /api/anomalite`.
4. API lexon geometri nga SQL Server dhe i kthen si `FeatureCollection`.
5. Leaflet i vizaton anomalitë në hartë.

## Endpoint-et kryesore

- `POST /api/auth/login`
- `GET /api/anomalite?bashkia={id}&status={status}`
- `GET /api/anomalite/{id}`

## Shënime të rëndësishme

- Të dhënat ruhen me SRID `6870` sipas skemës.
- Backend-i bën transformim drejt `4326` për konsum në web map; në mungesë definicionesh të plota CRS në mjedis lokal, aplikohet fallback për demo që të mos bllokohet vizualizimi.
- Fotot/rastrat ruhen si skedarë lokalë nën `backend/uploads/imagery` dhe në DB ruhet vetëm URL/path.
