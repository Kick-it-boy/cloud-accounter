# InvoiceOps
Accounts payable for field service teams. IO-00 provides a local status page and shared fixtures. Invoice endpoints are planned for IO-02.

## Quick start (PowerShell from repository root)
Use .NET 10 SDK, Node 24 with npm and Docker Compose v2. Project-local Windows tools under .tools take precedence when present. Run the copy step only once.

```powershell
Copy-Item .env.example .env
. ./scripts/env.ps1
docker compose up -d --wait
dotnet build
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --project src/InvoiceOps.Api --urls http://127.0.0.1:5000
```

On Windows x64 without Docker, replace the Compose command with the following. Install the portable tools once per checkout. Use only one database at a time.

```powershell
npm.cmd install --prefix .tools @embedded-postgres/windows-x64@17.12.0-beta.19 pg@8
./scripts/local-db.ps1 start
```

In another terminal:

```powershell
. ./scripts/env.ps1
cd web
npm.cmd ci
npm.cmd run dev
```

Open http://127.0.0.1:5173 and check all three services. [Development notes](docs/development.md) · [Architecture](docs/architecture.md) · [Contract](docs/api-contract.md) · [Backlog](docs/backlog.md) · [Contributing](CONTRIBUTING.md)
