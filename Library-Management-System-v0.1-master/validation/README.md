# Opt-in Windows UI regression checks

These are portable copies of the existing focused regression harnesses plus the Phase 21 form inventory. They reference the adjacent application project and use synthetic in-memory services/reflection to test actual controls. They are not application features and are not part of the normal solution build or published application. They make no SQL reads/writes. Run on an interactive Windows desktop; receipt-print-design needs a functioning Microsoft Print to PDF driver for PreviewPrintController checks. No physical print is sent by the default run. The optional --pdf mode is a separate explicit PDF print job and was not executed in Phase 21.

From the solution root:

```powershell
dotnet run --project '.\validation\smooth-transitions\Checks.csproj' -- --native
dotnet run --project '.\validation\student-sidebar-flicker\Checks.csproj' -- --native
dotnet run --project '.\validation\librarian-sidebar-flicker\Checks.csproj' -- --native
dotnet run --project '.\validation\match-book-cover-colors\Checks.csproj' -- --native
dotnet run --project '.\validation\remove-page-close-buttons\Checks.csproj' -- --native
dotnet run --project '.\validation\heart-color-auto-load\Checks.csproj' -- --native
dotnet run --project '.\validation\receipt-print-design\Checks.csproj'
dotnet run --project '.\validation\form-inventory\Checks.csproj' -- --native
```

`--native` uses the current desktop DPI. Omitting it in the DPI-aware navigation/cover/form harnesses tests DPI-unaware 96 DPI behavior, not a changed physical monitor. Evidence is written under each built harness's `evidence` folder (form-inventory writes JSON to standard output). Screenshots contain only synthetic fixtures. Do not confuse design-context construction/DrawToBitmap with Visual Studio Designer serialization or a complete human UAT run.
