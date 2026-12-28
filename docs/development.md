# Development
In each PowerShell session run `. ./scripts/env.ps1` from the root. The loader accepts unquoted POSTGRES_* entries from .env. Use local-only credentials. If 5432 is busy change POSTGRES_PORT before starting services. Restart the API after changes.

GET /health returns running. GET /health/ready executes SELECT 1 and returns ready or HTTP 503. Development OpenAPI is at http://127.0.0.1:5000/openapi/v1.json. Run the optional worker with `dotnet run --project src/InvoiceOps.Worker`.

Run `dotnet build` and `dotnet test --no-build` at the root. In web run `npm.cmd ci`, `npm.cmd run lint`, `npm.cmd test` and `npm.cmd run build`. Use `npm.cmd run format` to format source.

Stop foreground processes with Ctrl+C. Stop PostgreSQL with `docker compose down` or `./scripts/local-db.ps1 stop`. Credentials are applied on first initialization. For an intentional empty Compose reset, back up first since `docker compose down -v` deletes the volume. For portable PostgreSQL, stop it and rename .tools/pgdata to a backup before restarting.
