param([Parameter(Mandatory)][string]$OutputPath)
$ErrorActionPreference = 'Stop'
if (Test-Path -LiteralPath $OutputPath) { throw 'Snapshot already exists.' }
function Digest([string]$text) {
    [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($text)))
}
# Only digests leave memory. No registry values, notes or credentials are exported.
function RegistryDigest([string]$relative) {
    $root = [Microsoft.Win32.Registry]::CurrentUser.OpenSubKey($relative)
    if (!$root) { return 'absent' }
    $entries = [Collections.Generic.List[string]]::new()
    function Visit($key, [string]$prefix) {
        foreach ($name in ($key.GetValueNames() | Sort-Object)) {
            $value = $key.GetValue($name, $null, [Microsoft.Win32.RegistryValueOptions]::DoNotExpandEnvironmentNames)
            $encoded = ConvertTo-Json -InputObject $value -Depth 30 -Compress
            $entries.Add("$prefix/$name|$($key.GetValueKind($name))|$encoded")
        }
        foreach ($name in ($key.GetSubKeyNames() | Sort-Object)) {
            $child = $key.OpenSubKey($name)
            try { Visit $child "$prefix/$name" } finally { $child.Dispose() }
        }
    }
    try { Visit $root ''; Digest ($entries -join "`n") } finally { $root.Dispose() }
}
function FilesDigest([string]$root, [switch]$ConfigurationOnly) {
    if (!(Test-Path -LiteralPath $root)) { return @{exists=$false; count=0; sha256='absent'} }
    $entries = @(Get-ChildItem -LiteralPath $root -File -Recurse |
        Where-Object { !$ConfigurationOnly -or ($_.FullName -notmatch '\\(Deployment|logs?|cache)\\' -and $_.Extension -ne '.log') } |
        Sort-Object FullName | ForEach-Object {
            $relative = $_.FullName.Substring($root.Length)
            "$relative|$((Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash)"
        })
    @{exists=$true;count=$entries.Count;sha256=(Digest ($entries -join "`n"))}
}
$snapshot = [ordered]@{
    schema=1
    registry=(RegistryDigest 'Software\WallpaperControl')
    installation=(FilesDigest (Join-Path $env:LOCALAPPDATA 'Programs\Wallpaper Control'))
    roaming=(FilesDigest (Join-Path $env:APPDATA 'WallpaperControl') -ConfigurationOnly)
    local=(FilesDigest (Join-Path $env:LOCALAPPDATA 'WallpaperControl') -ConfigurationOnly)
}
$snapshot | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $OutputPath -Encoding utf8
Write-Output 'Read-only production digest snapshot saved.'
