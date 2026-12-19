# DemoConsole ile sırasıyla: init (veritabanı + örnek veri), dashboard ve demo (uçtan uca senaryo).
# Ek argümanlar genel seçenek olarak DemoConsole'a aktarılır, örn.:
#   .\scripts\run-demo.ps1 --db .\demo\demo.db --models .\demo\models
$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '..')
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_NOLOGO = '1'
$project = 'src/ApartmentManagement.DemoConsole'
$extra = $args

dotnet build $project --nologo -v quiet
if ($LASTEXITCODE -ne 0) { throw "Derleme başarısız (çıkış kodu $LASTEXITCODE)." }

foreach ($command in 'init', 'dashboard', 'demo') {
    Write-Host "==> $command"
    dotnet run --no-build --project $project -- @extra $command
    if ($LASTEXITCODE -ne 0) { throw "'$command' başarısız (çıkış kodu $LASTEXITCODE)." }
}
