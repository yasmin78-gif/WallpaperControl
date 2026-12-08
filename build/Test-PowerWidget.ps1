param([switch]$IncludeNavigation)
$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path $PSScriptRoot -Parent
$outputRoot = Join-Path ([IO.Path]::GetTempPath()) ('WallpaperControl-PowerWidget-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $outputRoot | Out-Null
Write-Host "Private build/test artifacts: $outputRoot"

& dotnet build (Join-Path $repoRoot 'WallpaperControl.RegressionTests/WallpaperControl.RegressionTests.csproj') -c Release --artifacts-path $outputRoot -v minimal 2>&1 |
    Tee-Object -FilePath (Join-Path $outputRoot 'build.log')
if ($LASTEXITCODE -ne 0) { throw 'Private Release build failed.' }
$runner = Join-Path $outputRoot 'bin/WallpaperControl.RegressionTests/release/WallpaperControl.RegressionTests.dll'
if (-not (Test-Path -LiteralPath $runner)) { throw 'Private regression runner was not produced.' }
$groups = @('power-widget', 'localization', 'launcher-multi-widget', 'visitor-revision', 'widget-snapping', 'widget-display-position')
if ($IncludeNavigation) { $groups += 'widget-navigation' }

# Existing visual regressions use relative output paths. Keep those, logs and
# build binaries outside the checkout; every UI group runs sequentially.
Push-Location $outputRoot
try {
    foreach ($group in $groups) {
        $checkArguments = @($runner, "--$group-checks")
        if ($group -eq 'power-widget') { $checkArguments += (Join-Path $outputRoot 'power-checks') }
        $log = Join-Path $outputRoot "$group.log"
        & dotnet @checkArguments 2>&1 | Tee-Object -FilePath $log
        if ($LASTEXITCODE -ne 0) { throw "Regression group failed: $group" }
        if (-not (Select-String -LiteralPath $log -Pattern '^All [1-9][0-9]* .*checks passed\.$' -Quiet)) {
            throw "Missing non-zero executed check count: $group"
        }
    }
}
finally { Pop-Location }
Write-Host "Power-Widget validation passed. Artifacts: $outputRoot"
