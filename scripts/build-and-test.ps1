# Paketleri ve yerel araçları geri yükler, çözümü derler ve tüm testleri çalıştırır.
# Ek argümanlar "dotnet test" komutuna aktarılır, örn.:
#   .\scripts\build-and-test.ps1 --filter "FullyQualifiedName~PolymorphismTests"
$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '..')
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_NOLOGO = '1'
$testArgs = $args  # betiğe verilen ek argümanlar (scriptblock içindeki $args farklıdır)

function Invoke-Step([string]$Title, [scriptblock]$Command) {
    Write-Host "==> $Title"
    & $Command
    if ($LASTEXITCODE -ne 0) { throw "$Title başarısız (çıkış kodu $LASTEXITCODE)." }
}

Invoke-Step 'dotnet restore' { dotnet restore ApartmentManagement.sln }
Invoke-Step 'dotnet tool restore' { dotnet tool restore }
Invoke-Step 'dotnet build' { dotnet build ApartmentManagement.sln --no-restore }
Invoke-Step 'dotnet test' { dotnet test ApartmentManagement.sln --no-build @testArgs }
Write-Host '==> Tamamlandı: derleme ve testler başarılı.'
