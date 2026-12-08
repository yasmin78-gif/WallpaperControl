$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Read-ReleaseVersion.ps1')
$root = Join-Path ([IO.Path]::GetTempPath()) ('WC-Version-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $root | Out-Null
$actual = Get-ReleaseVersion -ProjectPath (Join-Path $PSScriptRoot '../WallpaperControl/WallpaperControl.csproj')
if ($actual.Version -ne '2.8.0' -or $actual.FileVersion -ne '2.8.0.0') { throw 'Actual product version mismatch' }
$count = 1
Write-Output 'PASS: Actual multiple-PropertyGroup product project.'
$valid = '<PropertyGroup><Version>2.8.0</Version><FileVersion>2.8.0.0</FileVersion></PropertyGroup>'
$cases = @(
    @($valid, $true),
    @(('<PropertyGroup Condition="marketing"><DefineConstants>MARKETING_EXPORT</DefineConstants></PropertyGroup>' + $valid), $true),
    @($valid.Replace('<Version>2.8.0</Version>', ''), $false),
    @($valid.Replace('<FileVersion>2.8.0.0</FileVersion>', ''), $false),
    @($valid.Replace('<Version>2.8.0</Version>', '<Version/>'), $false),
    @($valid.Replace('<Version>2.8.0</Version>', '<Version> 2.8.0</Version>'), $false),
    @($valid.Replace('<Version>2.8.0</Version>', '<Version>2.8</Version>'), $false),
    @($valid.Replace('<Version>2.8.0</Version>', '<Version>2.8.0-beta</Version>'), $false),
    @($valid.Replace('<FileVersion>2.8.0.0</FileVersion>', '<FileVersion>2.7.0.0</FileVersion>'), $false),
    @($valid.Replace('<FileVersion>2.8.0.0</FileVersion>', '<FileVersion/>'), $false),
    @($valid.Replace('<Version>2.8.0</Version>', '<Version>2.8.0</Version><Version>2.8.0</Version>'), $false),
    @($valid.Replace('<FileVersion>2.8.0.0</FileVersion>', '<FileVersion>2.8.0.0</FileVersion><FileVersion>2.8.0.0</FileVersion>'), $false),
    @($valid.Replace('<PropertyGroup>', '<PropertyGroup Condition="marketing">'), $false),
    @($valid.Replace('<Version>', '<Version Condition="marketing">'), $false),
    @(($valid + '<PropertyGroup Condition="marketing"><Version>9.9.9</Version></PropertyGroup>'), $false)
)
foreach ($case in $cases) {
    $count++
    $path = Join-Path $root "fixture-$count.csproj"
    '<Project>' + $case[0] + '</Project>' | Set-Content -LiteralPath $path -Encoding UTF8
    $accepted = $true
    try { $null = Get-ReleaseVersion -ProjectPath $path } catch { $accepted = $false }
    if ($accepted -ne $case[1]) { throw "Version case failed: $count" }
    Write-Output "PASS: Version case $count"
}
Write-Output "All $count release-version checks passed."
