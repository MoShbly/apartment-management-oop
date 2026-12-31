# DevExpress'li Windows derlemesini ve testleri doğrular.
# Örnek: .\scripts\validate-windows-devexpress.ps1 -DevExpressVersion <kurulu-tam-surum> -LaunchIsolated
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidatePattern('^\d+\.\d+\.\d+(\.\d+)?$')]
    [string]$DevExpressVersion,

    [switch]$LaunchIsolated
)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$solution = Join-Path $root 'ApartmentManagement.sln'
$desktop = Join-Path $root 'src\ApartmentManagement.Desktop'
if ([version]$DevExpressVersion -lt [version]'25.2.0') {
    throw 'NET 10 icin uyumlu DevExpress 25.2 veya sonrasini kullanin.'
}
$sdkVersion = & dotnet --version
if ($LASTEXITCODE -ne 0 -or $sdkVersion -notmatch '^\d+' -or [int]$Matches[0] -lt 10) {
    throw 'NET 10 SDK kurulu ve etkin olmalidir.'
}

$dx = @('-p:UseDevExpress=true', "-p:DevExpressVersion=$DevExpressVersion")
function Invoke-CheckedDotnet {
    param([string[]]$Arguments)
    & dotnet @Arguments
    if ($LASTEXITCODE -ne 0) { throw "dotnet basarisiz (kod: $LASTEXITCODE)." }
}
Push-Location $root
try {
    Invoke-CheckedDotnet -Arguments (@('restore', $solution) + $dx)
    Invoke-CheckedDotnet -Arguments (@('build', $solution, '--no-restore', '--no-incremental') + $dx)
    Invoke-CheckedDotnet -Arguments (@('test', $solution, '--no-build', '--no-restore') + $dx)

    $bin = Join-Path $desktop 'bin\Debug\net10.0-windows'
    if (-not (Test-Path (Join-Path $bin 'ApartmentManagement.Desktop.exe'))) {
        throw 'Windows uygulama ciktisi bulunamadi.'
    }
    if (-not (Get-ChildItem $bin -Filter 'DevExpress*.dll' -File)) {
        throw 'DevExpress DLL bulunamadi; bu derleme teslim icin uygun degil.'
    }

    if ($LaunchIsolated) {
        $testFolder = Join-Path ([System.IO.Path]::GetTempPath()) ('ApartmentManagement-manual-' + [guid]::NewGuid().ToString('N'))
        $null = New-Item -ItemType Directory -Path $testFolder
        Copy-Item (Join-Path $bin '*') -Destination $testFolder -Recurse
        $settingsPath = Join-Path $testFolder 'appsettings.json'
        $settings = Get-Content -LiteralPath $settingsPath -Raw | ConvertFrom-Json
        $settings.ConnectionStrings.Default = 'Data Source=' + (Join-Path $testFolder 'manual-test.db')
        $settings.Ai.ModelDirectory = Join-Path $testFolder 'models'
        $settings | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $settingsPath -Encoding UTF8
        Write-Host "Izole test klasoru: $testFolder"
        # Keep logs from the demo separate from the user's real logs as well as the database.
        $priorLogDirectory = $env:APARTMENTMANAGEMENT_LOG_DIRECTORY
        $env:APARTMENTMANAGEMENT_LOG_DIRECTORY = Join-Path $testFolder 'logs'
        try {
            $process = Start-Process -FilePath (Join-Path $testFolder 'ApartmentManagement.Desktop.exe') -WorkingDirectory $testFolder -PassThru
            Start-Sleep -Seconds 3
            $process.Refresh()
            if ($process.HasExited) {
                throw "Uygulama basladi ancak erken kapandi (kod: $($process.ExitCode)). Log klasorunu inceleyin."
            }
            Write-Host "Uygulama sureci: $($process.Id); pencere taniticisi: $($process.MainWindowHandle)"
            Write-Host "Izole log klasoru: $env:APARTMENTMANAGEMENT_LOG_DIRECTORY"
            Write-Host 'Baslatma kontrolu tamamlandi. Manuel test raporunu gercek gozlemlere gore doldurun.'
        }
        finally {
            if ($null -eq $priorLogDirectory) {
                Remove-Item Env:APARTMENTMANAGEMENT_LOG_DIRECTORY -ErrorAction SilentlyContinue
            } else {
                $env:APARTMENTMANAGEMENT_LOG_DIRECTORY = $priorLogDirectory
            }
        }
    }
    Write-Host 'DevExpress derleme ve otomatik test komutlari tamamlandi.'
}
finally {
    Pop-Location
}
