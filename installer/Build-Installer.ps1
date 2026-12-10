<#
.SYNOPSIS
Publishes Wallpaper Control and builds its self-contained Windows x64 installer.
.PARAMETER InnoCompiler
Optional path to ISCC.exe from Inno Setup 6.3 or later.
.OUTPUTS
The setup executable and its SHA-256 checksum in artifacts/installer.
#>
[CmdletBinding()]
param([string]$InnoCompiler, [string]$SourceRevision, [switch]$KeepPublish)

$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
$project = Join-Path $repo 'WallpaperControl/WallpaperControl.csproj'
. (Join-Path $PSScriptRoot 'Read-ReleaseVersion.ps1')
$releaseVersion = Get-ReleaseVersion -ProjectPath $project
$version = $releaseVersion.Version
$fileVersion = $releaseVersion.FileVersion

if (!$InnoCompiler) {
    $compilerCommand = Get-Command ISCC.exe -ErrorAction SilentlyContinue
    if ($compilerCommand) { $InnoCompiler = $compilerCommand.Source }
    else {
        $candidates = @(
            "${env:ProgramFiles(x86)}/Inno Setup 6/ISCC.exe",
            "$env:ProgramFiles/Inno Setup 7/ISCC.exe",
            "$env:LOCALAPPDATA/Programs/Inno Setup 6/ISCC.exe",
            "$env:LOCALAPPDATA/Programs/Inno Setup 7/ISCC.exe"
        )
        $InnoCompiler = $candidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
    }
}
if (!$InnoCompiler -or !(Test-Path -LiteralPath $InnoCompiler)) {
    throw 'Install Inno Setup or pass -InnoCompiler with the path to ISCC.exe.'
}

$output = Join-Path $repo 'artifacts/installer'
# A fresh publish directory prevents obsolete files from entering later releases.
$publish = Join-Path $output ('publish-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Force -Path $publish | Out-Null
try {
    $publishProperties = @('-p:DebugType=None', '-p:DebugSymbols=false', '-p:MarketingExport=false', "-p:PathMap=$repo=/_/WallpaperControl")
    if ($SourceRevision) {
        if ($SourceRevision -notmatch '^[a-fA-F0-9]{40}$') { throw 'SourceRevision must be a complete Git commit hash.' }
        $publishProperties += "-p:SourceRevisionId=$SourceRevision"
    }
    & dotnet publish $project -c Release -r win-x64 --self-contained true `
        -p:PublishSingleFile=true -p:PublishReadyToRun=false @publishProperties -o $publish
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed: $LASTEXITCODE" }
    $exe = Join-Path $publish 'WallpaperControl.exe'
    if ((Get-Item -LiteralPath $exe).VersionInfo.FileVersion -ne $fileVersion) {
        throw 'Published executable version does not match the project version.'
    }
    # The pinned video runtime must remain external even in a single-file app.
    # Its loader resolves the complete package relative to the installed EXE.
    $sourcePackage = Join-Path $repo 'WallpaperControl/video-runtime/package'
    $publishedPackage = Join-Path $publish 'video-runtime/package'
    $manifestPath = Join-Path $sourcePackage 'runtime-package.json'
    $publishedManifest = Join-Path $publishedPackage 'runtime-package.json'
    if ((Get-FileHash -LiteralPath $manifestPath).Hash -ne (Get-FileHash -LiteralPath $publishedManifest).Hash) {
        throw 'Published video runtime manifest differs from the accepted package.'
    }
    $runtimeManifest = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
    foreach ($runtimeFile in $runtimeManifest.files) {
        $publishedFile = Join-Path $publishedPackage $runtimeFile.name
        if (!(Test-Path -LiteralPath $publishedFile -PathType Leaf) -or
            (Get-Item -LiteralPath $publishedFile).Length -ne $runtimeFile.size -or
            (Get-FileHash -LiteralPath $publishedFile -Algorithm SHA256).Hash -ne $runtimeFile.sha256) {
            throw "Published video runtime DLL missing or modified: $($runtimeFile.name)"
        }
    }
    & $InnoCompiler "/DAppVersion=$version" "/DPublishDir=$publish" "/DOutputDir=$output" `
        (Join-Path $PSScriptRoot 'WallpaperControl.iss')
    if ($LASTEXITCODE -ne 0) { throw "Inno Setup compilation failed: $LASTEXITCODE" }
    $installer = Join-Path $output "WallpaperControl-$version-Setup-x64.exe"
    $hash = (Get-FileHash -LiteralPath $installer -Algorithm SHA256).Hash.ToLowerInvariant()
    "$hash  $([IO.Path]::GetFileName($installer))" | Set-Content -LiteralPath "$installer.sha256" -Encoding ascii
    $payloadFiles = @(Get-ChildItem -LiteralPath $publish -Recurse -File | Sort-Object FullName | ForEach-Object {
        [ordered]@{
            Path = [IO.Path]::GetRelativePath($publish, $_.FullName).Replace('\', '/')
            Bytes = $_.Length
            SHA256 = (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
        }
    })
    [ordered]@{
        Version = $version
        FileVersion = $fileVersion
        SourceCommit = $SourceRevision
        Architecture = 'win-x64'
        SelfContained = $true
        ProductMode = 'normal'
        Installer = [ordered]@{ Path = [IO.Path]::GetFileName($installer); Bytes = (Get-Item $installer).Length; SHA256 = $hash }
        Payload = $payloadFiles
    } | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath "$installer.manifest.json" -Encoding UTF8
    Get-Item -LiteralPath $installer, "$installer.sha256"
}
finally {
    # Only remove the unique temporary directory created by this invocation.
    $resolvedPublish = [IO.Path]::GetFullPath($publish)
    $resolvedOutput = [IO.Path]::GetFullPath($output).TrimEnd('\') + '\'
    if (!$resolvedPublish.StartsWith($resolvedOutput, [StringComparison]::OrdinalIgnoreCase)) {
        throw 'Refusing to clean a publish directory outside the installer output folder.'
    }
    if (!$KeepPublish -and (Test-Path -LiteralPath $resolvedPublish)) { Remove-Item -LiteralPath $resolvedPublish -Recurse -Force }
    elseif ($KeepPublish) { Write-Output "Retained publish for isolated payload validation: $resolvedPublish" }
}
