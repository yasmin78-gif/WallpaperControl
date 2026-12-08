# Isolated bundled build identity probe

This test-only external .NET startup hook runs the real bundled product before
`Program.Main`, invokes the shared recovery identity/approval assertions against
GUID-scoped synthetic profiles and process-local test HKCU, then exits. It never
starts the product UI, acquires its primary-instance mutex or opens its real profile.
It is not a product mode and is not included in the application or installer.

Build the hook project and normal regression harness separately. Run `Test-Probe.ps1`
with explicit `-ProductExe`, `-HookAssembly`, `-TestAssembly` and private `-OutputLog`.
The runner independently compares the reported identity against the actual EXE's
SHA-256. A successful hook run is not a complete regular-start/install acceptance
in a separate Windows user profile. The production artifact remains unchanged.
