[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$ProductExe,
    [Parameter(Mandatory)][string]$HookAssembly,
    [Parameter(Mandatory)][string]$TestAssembly,
    [Parameter(Mandatory)][string]$OutputLog
)
$ErrorActionPreference = 'Stop'
$start = [Diagnostics.ProcessStartInfo]::new([IO.Path]::GetFullPath($ProductExe))
$start.UseShellExecute = $false
$start.CreateNoWindow = $true
$start.RedirectStandardOutput = $true
$start.RedirectStandardError = $true
$start.Environment['DOTNET_STARTUP_HOOKS'] = [IO.Path]::GetFullPath($HookAssembly)
$start.Environment['WC_BUILDIDENTITY_TEST_ASSEMBLY'] = [IO.Path]::GetFullPath($TestAssembly)
$process = [Diagnostics.Process]::Start($start)
$stdout = $process.StandardOutput.ReadToEndAsync()
$stderr = $process.StandardError.ReadToEndAsync()
if (!$process.WaitForExit(120000)) { throw 'Isolated build identity probe exceeded its deadline.' }
$text = $stdout.GetAwaiter().GetResult()
$errors = $stderr.GetAwaiter().GetResult()
$text + $errors | Set-Content -LiteralPath $OutputLog -Encoding UTF8
if ($process.ExitCode -ne 0) { throw "Isolated startup-hook probe failed: $errors" }
$result = ($text -split "`n" | Where-Object { $_.StartsWith('{') } | Select-Object -Last 1) | ConvertFrom-Json
if (!$result -or $result.ProductMainEntered -ne $false -or
    $result.BuildHash -ne (Get-FileHash -LiteralPath $ProductExe -Algorithm SHA256).Hash) {
    throw 'Independent EXE hash comparison failed.'
}
Write-Output "PASS: Actual bundled product: $($result.Checks) isolated assertions; independent EXE SHA-256 matches; Main not entered."
