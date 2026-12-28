param([ValidateSet("start","stop")] [string]$Action = "start")
$ErrorActionPreference = "Stop"
. "$PSScriptRoot/env.ps1"
$bin = "$root/.tools/node_modules/@embedded-postgres/windows-x64/native/bin"
$data = "$root/.tools/pgdata"
if ($Action -eq "stop") {
    & "$bin/pg_ctl.exe" -D $data -w stop
    return
}
if (!(Test-Path "$data/PG_VERSION")) {
    $pw = "$root/.tools/pg-password"
    try {
        [IO.File]::WriteAllText($pw, $env:POSTGRES_PASSWORD)
        & "$bin/initdb.exe" -D $data -U $env:POSTGRES_USER --pwfile=$pw --auth=scram-sha-256 --locale=C -E UTF8
        if ($LASTEXITCODE) { throw "initdb failed" }
    } finally { Remove-Item -LiteralPath $pw -ErrorAction SilentlyContinue }
}
& "$bin/pg_ctl.exe" -D $data status
if ($LASTEXITCODE) {
    & "$bin/pg_ctl.exe" -D $data -l "$root/.tools/postgres.log" -o "-h 127.0.0.1 -p $env:POSTGRES_PORT" -w start
    if ($LASTEXITCODE) { throw "PostgreSQL startup failed" }
}
Push-Location "$root/.tools"
try {
    Get-Content "$PSScriptRoot/create-db.cjs" -Raw | node
    if ($LASTEXITCODE) { throw "Database setup failed" }
} finally { Pop-Location }
