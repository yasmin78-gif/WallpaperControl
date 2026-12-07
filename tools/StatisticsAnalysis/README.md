# Statistics analysis (07C.1A)

This directory contains diagnosis only, no product fix.

Run `python tools/StatisticsAnalysis/run.py` from the repository with Python and
.NET 10 installed. The script reads five historical Git source versions (the last pins the pre-fix
analysis state to `930c25a`), creates a fresh temporary directory, redirects only the
derived storage directory, and runs 20 synthetic characterization checks per
version. Results and generated harnesses remain in the printed private temporary
directory. It does not modify product sources or invoke the application.

Checks prefixed `BUG-` deliberately reproduce undesirable current behavior.
A successful run does not mean the product defect is fixed.

`BinaryCalls.cs` is a separate metadata-only inspector. To use it, create a fresh
temporary .NET 10 console project with implicit usings and nullable enabled, copy
this file as its only C# source, then pass managed assembly paths as arguments.
It reads PE metadata/IL through `PEReader`; it never loads or runs the application.
The installed single-file bundle was extracted into a private copy for that
inspection, not executed or modified. Do not pass an apphost EXE as a managed DLL.

The generated statistics harness also accepts `--validate` followed by explicit
private **working-copy** paths. This invokes the real loader, which can preserve
malformed JSON by renaming it; never use original evidence or productive files.
No actual private paths or statistics identities belong in this directory.
