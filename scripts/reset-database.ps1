# Veritabanı dosyasını (ve -wal/-shm yardımcı dosyalarını) onay alarak siler.
# Uygulama veya DemoConsole bir sonraki açılışta veritabanını yeniden oluşturur ve örnek verileri ekler.
# Kullanım:
#   .\scripts\reset-database.ps1                       # varsayılan: %LOCALAPPDATA%\ApartmentManagement
#   .\scripts\reset-database.ps1 -DatabasePath .\demo\demo.db
#   .\scripts\reset-database.ps1 -Yes                  # onay sormadan
# Not: ML model dosyalarına (MLModels klasörü) dokunulmaz.
param(
    [string]$DatabasePath = (Join-Path $env:LOCALAPPDATA 'ApartmentManagement\apartment_management.db'),
    [switch]$Yes
)
$ErrorActionPreference = 'Stop'

$files = @($DatabasePath, "$DatabasePath-wal", "$DatabasePath-shm") | Where-Object { Test-Path $_ }
if ($files.Count -eq 0) {
    Write-Host "Silinecek veritabanı bulunamadı: $DatabasePath"
    exit 0
}

Write-Host "Silinecek dosya: $DatabasePath (varsa -wal ve -shm dosyalarıyla birlikte)"
Write-Host "Uygulamanın ve DemoConsole'un kapalı olduğundan emin olun. TÜM kayıtlar silinecek."
if (-not $Yes) {
    $answer = Read-Host 'Devam edilsin mi? (e/H)'
    if ($answer -notmatch '^(e|evet|y)$') {
        Write-Host 'İptal edildi.'
        exit 1
    }
}

$files | ForEach-Object { Remove-Item -LiteralPath $_ -Force }
Write-Host 'Veritabanı silindi. Yeniden oluşturmak için: dotnet run --project src/ApartmentManagement.DemoConsole -- init'
