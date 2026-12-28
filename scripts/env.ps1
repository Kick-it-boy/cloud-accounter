$root = Split-Path $PSScriptRoot
if (Test-Path "$root/.tools/sdk/dotnet.exe") {
    $env:DOTNET_ROOT = "$root/.tools/sdk"
    $env:PATH = "$env:DOTNET_ROOT;$env:PATH"
}
if (Test-Path "$root/.tools/node/node.exe") { $env:PATH = "$root/.tools/node;$env:PATH" }
if (Test-Path "$root/.env") {
    foreach ($line in Get-Content "$root/.env") {
        if ($line -match '^(POSTGRES_(?:USER|PASSWORD|DB|PORT))=(.+)$') {
            Set-Item "Env:$($Matches[1])" $Matches[2]
        }
    }
}
