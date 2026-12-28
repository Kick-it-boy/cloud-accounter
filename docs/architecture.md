# Local architecture
Browser → Vite (5173) → ASP.NET Core (5000) → PostgreSQL (5432).
Vite proxies /health and /api. API and Worker reference Core. Core owns the shared status vocabulary. Worker stays idle until IO-06. IO-01 adds EF Core migrations and repeatable seeds. The API image will serve the built SPA for Azure. Local development requires no cloud credentials.
