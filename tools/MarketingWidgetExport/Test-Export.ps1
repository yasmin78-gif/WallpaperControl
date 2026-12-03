param(
    [Parameter(Mandatory)][string]$ExporterDll,
    [Parameter(Mandatory)][string]$WebsiteRoot,
    [Parameter(Mandatory)][string]$ReviewDirectory,
    [Parameter(Mandatory)][string]$RegularReleaseDll
)
$ErrorActionPreference = 'Stop'
$snapshot = Join-Path $PSScriptRoot 'demo-snapshot.json'
$existing = Join-Path $ReviewDirectory 'hero-widgets-de.png'
$before = (Get-FileHash -LiteralPath $existing).Hash
$outside = Join-Path $WebsiteRoot 'public\hero-export-negative-test'
$missing = Join-Path $WebsiteRoot ('marketing\hero-widget-export\negative-' + [guid]::NewGuid().ToString('N'))
if (Test-Path -LiteralPath $outside) { throw 'Negative-test path already exists.' }
function MustFail([string]$Name, [string[]]$Arguments, [string]$Expected) {
    $result = & dotnet $ExporterDll @Arguments 2>&1
    if ($LASTEXITCODE -eq 0 -or ($result -join "`n") -notlike "*$Expected*") {
        throw "Unexpected result for $Name"
    }
    Write-Output "PASS: $Name"
}
MustFail 'Missing CLI arguments rejected' @() 'Usage:'
MustFail 'Existing review preserved' @($WebsiteRoot,$ReviewDirectory,$snapshot) 'Output already exists'
MustFail 'Output in public rejected' @($WebsiteRoot,$outside,$snapshot) 'Output must be a NEW directory'
MustFail 'Missing snapshot rejected before output creation' @($WebsiteRoot,$missing,(Join-Path $missing 'absent.json')) 'Could not find'
if ((Test-Path -LiteralPath $outside) -or (Test-Path -LiteralPath $missing)) { throw 'A rejected output path was created.' }
if ((Get-FileHash -LiteralPath $existing).Hash -ne $before) { throw 'Existing review was changed.' }
$binary = [Text.Encoding]::UTF8.GetString([IO.File]::ReadAllBytes((Resolve-Path -LiteralPath $RegularReleaseDll)))
foreach ($name in @('RenderMarketingBitmap','MarketingTime','MarketingToday','SetMarketingSnapshot','MarketingRenderSurface','WallpaperControl.MarketingWidgetExport')) {
    if ($binary.Contains($name)) { throw "Export hook $name leaked into regular release." }
}
if ([Diagnostics.FileVersionInfo]::GetVersionInfo((Resolve-Path -LiteralPath $RegularReleaseDll)).FileVersion -ne '2.7.0.0') {
    throw 'Regular release version changed.'
}
Write-Output 'PASS: All export hooks absent from regular release; version remains 2.7.0.0'
