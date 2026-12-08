<#
.SYNOPSIS
Tests the installer with an isolated application identity and registry key.
.PARAMETER InnoCompiler
Path to the Inno Setup compiler.
.PARAMETER PublishDir
An existing self-contained x64 publish directory to package for testing.
.OUTPUTS
Installation logs under artifacts/installer/test-<unique identifier>.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$InnoCompiler,
    [Parameter(Mandatory)][string]$PublishDir,
    [string]$PreviousPublishDir
)
$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
. (Join-Path $PSScriptRoot 'Read-ReleaseVersion.ps1')
$releaseVersion = Get-ReleaseVersion -ProjectPath (Join-Path $repo 'WallpaperControl/WallpaperControl.csproj')
$version = $releaseVersion.Version
$fileVersion = $releaseVersion.FileVersion
$id = 'WCTest.' + [guid]::NewGuid().ToString('N')
$testRoot = Join-Path $repo "artifacts/installer/test-$id"
$installDir = Join-Path $testRoot 'Installed App'
$registryPath = "Software\$id"
$registryProviderPath = "HKCU:\$registryPath"
$uninstallKey = "HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\${id}_is1"
$shortcut = Join-Path ([Environment]::GetFolderPath('Programs')) "$id.lnk"
New-Item -ItemType Directory -Force $testRoot | Out-Null

function Invoke-TestProcess {
    <# .SYNOPSIS Runs a silent setup or uninstall and requires successful completion. #>
    param([string]$Path, [string[]]$Arguments)
    $process = Start-Process -FilePath $Path -ArgumentList $Arguments -WindowStyle Hidden -Wait -PassThru
    if ($process.ExitCode -ne 0) { throw "Process failed with exit code $($process.ExitCode): $Path" }
}

function Assert-Installer {
    <# .SYNOPSIS Reports a successful installer assertion or stops the test. #>
    param([bool]$Condition, [string]$Message)
    if (!$Condition) { throw $Message }
    Write-Output "PASS: $Message"
}

$setup = Join-Path $testRoot "WallpaperControl-$version-Setup-x64.exe"
$uninstall = Join-Path $installDir 'unins000.exe'
$commonArgs = @('/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART', '/NOCLOSEAPPLICATIONS', '/TASKS=""', '/LANG=german', "/DIR=`"$installDir`"")
try {
    & $InnoCompiler /Q "/DAppVersion=$version" "/DPublishDir=$([IO.Path]::GetFullPath($PublishDir))" `
        "/DOutputDir=$testRoot" "/DInstallerAppId=$id" "/DProductName=$id" "/DStartupKey=$registryPath" `
        (Join-Path $PSScriptRoot 'WallpaperControl.iss')
    if ($LASTEXITCODE -ne 0) { throw 'Test installer compilation failed.' }

    Invoke-TestProcess $setup ($commonArgs + "/LOG=`"$testRoot/fresh.log`"")
    Assert-Installer (Test-Path $uninstallKey) 'Fresh installation registers an uninstaller.'
    Assert-Installer (Test-Path $shortcut) 'Start menu shortcut is created.'
    Assert-Installer (!(Test-Path $registryProviderPath)) 'Fresh installation leaves autostart disabled.'
    $installedExe = Join-Path $installDir 'WallpaperControl.exe'
    Assert-Installer ((Get-Item $installedExe).VersionInfo.FileVersion -eq $fileVersion) 'Installed executable has the expected version.'
    foreach ($file in Get-ChildItem -LiteralPath $PublishDir -File -Recurse) {
        $relative = [IO.Path]::GetRelativePath([IO.Path]::GetFullPath($PublishDir), $file.FullName)
        Assert-Installer ((Get-FileHash $file.FullName).Hash -eq (Get-FileHash (Join-Path $installDir $relative)).Hash) "Installed payload matches: $relative"
    }

    New-Item $registryProviderPath -Force | Out-Null
    New-ItemProperty $registryProviderPath -Name WallpaperControl -Value '"C:\Old Portable Copy\WallpaperControl.exe" --tray' -PropertyType String -Force | Out-Null
    Invoke-TestProcess $setup ($commonArgs + "/LOG=`"$testRoot/upgrade.log`"")
    $expected = '"' + $installedExe.Replace('/', '\') + '" --tray'
    Assert-Installer ((Get-ItemPropertyValue $registryProviderPath WallpaperControl) -eq $expected) 'Upgrade redirects enabled autostart to the installed executable.'
    Invoke-TestProcess $uninstall @('/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART', "/LOG=`"$testRoot/uninstall.log`"")
    Assert-Installer (!(Test-Path $installedExe)) 'Uninstall removes the installed executable.'
    Assert-Installer (!(Test-Path $shortcut)) 'Uninstall removes its shortcut.'
    Assert-Installer (!(Test-Path $uninstallKey)) 'Uninstall removes its Windows registration.'
    Assert-Installer ((Get-ItemProperty $registryProviderPath).PSObject.Properties.Name -notcontains 'WallpaperControl') 'Uninstall removes its own autostart command.'

    Invoke-TestProcess $setup ($commonArgs + "/LOG=`"$testRoot/reinstall.log`"")
    $otherCommand = '"C:\Other Copy\WallpaperControl.exe" --tray'
    New-ItemProperty $registryProviderPath -Name WallpaperControl -Value $otherCommand -PropertyType String -Force | Out-Null
    Invoke-TestProcess $uninstall @('/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART', "/LOG=`"$testRoot/uninstall-other-copy.log`"")
    Assert-Installer ((Get-ItemPropertyValue $registryProviderPath WallpaperControl) -eq $otherCommand) 'Uninstall preserves autostart redirected to another copy.'
    if ($PreviousPublishDir) {
        $previousExe = Join-Path $PreviousPublishDir 'WallpaperControl.exe'
        if ((Get-Item -LiteralPath $previousExe).VersionInfo.FileVersion -ne '2.7.0.0') { throw 'Upgrade fixture must be the actual 2.7.0 payload.' }
        & $InnoCompiler /Q /DAppVersion=2.7.0 "/DPublishDir=$([IO.Path]::GetFullPath($PreviousPublishDir))" `
            "/DOutputDir=$testRoot" "/DInstallerAppId=$id" "/DProductName=$id" "/DStartupKey=$registryPath" `
            (Join-Path $PSScriptRoot 'WallpaperControl.iss')
        if ($LASTEXITCODE -ne 0) { throw 'Previous-version fixture compilation failed.' }
        $previousSetup = Join-Path $testRoot 'WallpaperControl-2.7.0-Setup-x64.exe'
        Invoke-TestProcess $previousSetup ($commonArgs + "/LOG=`"$testRoot/previous-270.log`"")
        Assert-Installer ((Get-Item $installedExe).VersionInfo.FileVersion -eq '2.7.0.0') 'Upgrade fixture installs the actual 2.7.0 executable.'
        $dataDir = Join-Path $testRoot 'Preserved User Data'
        New-Item -ItemType Directory -Force $dataDir | Out-Null
        foreach ($name in @('settings.json', 'statistics.json', 'legacy-launcher.json')) {
            '{"SyntheticOnly":true,"Sentinel":"preserve exact bytes"}' | Set-Content -LiteralPath (Join-Path $dataDir $name) -Encoding UTF8
        }
        $dataHashes = @{}
        Get-ChildItem -LiteralPath $dataDir -File | ForEach-Object { $dataHashes[$_.Name] = (Get-FileHash -LiteralPath $_.FullName).Hash }
        New-Item $registryProviderPath -Force | Out-Null
        New-ItemProperty $registryProviderPath -Name PreservedSettings -Value 'synthetic settings sentinel' -PropertyType String -Force | Out-Null
        Invoke-TestProcess $setup ($commonArgs + "/LOG=`"$testRoot/upgrade-270-to-280.log`"")
        Assert-Installer ((Get-Item $installedExe).VersionInfo.FileVersion -eq $fileVersion) 'Actual 2.7.0 payload upgrades to the current file version.'
        Assert-Installer ((Get-ItemPropertyValue $registryProviderPath PreservedSettings) -eq 'synthetic settings sentinel') 'Upgrade preserves isolated registry settings.'
        foreach ($name in $dataHashes.Keys) { Assert-Installer ((Get-FileHash -LiteralPath (Join-Path $dataDir $name)).Hash -eq $dataHashes[$name]) "Upgrade preserves synthetic user data: $name" }
        Invoke-TestProcess $uninstall @('/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART', "/LOG=`"$testRoot/uninstall-upgrade.log`"")
        Assert-Installer ((Get-ItemPropertyValue $registryProviderPath PreservedSettings) -eq 'synthetic settings sentinel') 'Uninstall preserves isolated registry settings.'
        foreach ($name in $dataHashes.Keys) { Assert-Installer ((Get-FileHash -LiteralPath (Join-Path $dataDir $name)).Hash -eq $dataHashes[$name]) "Uninstall preserves synthetic user data: $name" }
    }
    Write-Output "Installer tests passed. Logs: $testRoot"
}
finally {
    if (Test-Path $uninstall) { Invoke-TestProcess $uninstall @('/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART') }
    # Only this invocation's unique test registry key is removed.
    if (Test-Path $registryProviderPath) { Remove-Item -LiteralPath $registryProviderPath -Recurse -Force }
}
