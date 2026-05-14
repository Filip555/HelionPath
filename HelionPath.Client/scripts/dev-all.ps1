$ErrorActionPreference = "Stop"

$clientRoot = Resolve-Path (Join-Path $PSScriptRoot "..")
$repoRoot = Resolve-Path (Join-Path $clientRoot "..")
$apiProject = Join-Path $repoRoot "HelionPath\HelionPath.csproj"
$apiUrl = "http://localhost:5175"
$localNpm = Join-Path $repoRoot ".tools\node-v22.16.0-win-x64\npm.cmd"
$npmCommand = "npm"

if (Test-Path $localNpm) {
    $nodeDir = Split-Path $localNpm -Parent
    $env:Path = "$nodeDir;$env:Path"
    $npmCommand = $localNpm
}

Write-Host "Starting HelionPath API on $apiUrl..."
$apiProcess = Start-Process -FilePath "dotnet" -ArgumentList @(
    "run",
    "--project",
    $apiProject,
    "--urls",
    $apiUrl
) -PassThru -NoNewWindow

try {
    Write-Host "Starting Vite on http://localhost:5173..."
    & $npmCommand run dev
}
finally {
    if ($apiProcess -and -not $apiProcess.HasExited) {
        Write-Host "Stopping HelionPath API..."
        Stop-Process -Id $apiProcess.Id -Force
    }
}
