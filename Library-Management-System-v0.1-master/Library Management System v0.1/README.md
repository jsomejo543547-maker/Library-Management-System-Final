# Library Management System v0.1

Native Windows Forms library catalog and circulation application. Students have a dashboard, catalog, liked books, current loans and rankings. Active Librarian and Admin accounts use the existing staff workspace for books, students, borrowing, returns, receipts and archive/restore.

Phase 21 review date: **2026-11-08**. Recommendation: **CONDITIONALLY READY**. Debug/Release builds, 41 automated tests including 11 isolated SQL tests, and Windows UI/printing regression harnesses passed. Published executable startup, complete native Designer inspection, physical printing and human UAT still need sign-off. See [FINAL_ENGINEERING_REVIEW.md](FINAL_ENGINEERING_REVIEW.md) and [TEST_REPORT.md](TEST_REPORT.md).

## Build and run

Use Windows x64, .NET 10 SDK and Visual Studio 2026 with .NET desktop development for editing. Verified SDK: 10.0.402; Visual Studio: 18.11.0. `global.json` at the solution root selects .NET 10 and the Microsoft Testing Platform runner. The application targets `net10.0-windows`; the prior .NET 9 target approaches end of support on November 10, 2026. [Microsoft support notice](https://devblogs.microsoft.com/dotnet/dotnet-8-9-end-of-support/).

From the solution directory:

```powershell
dotnet restore 'Library Management System v0.1.slnx' --locked-mode
dotnet build 'Library Management System v0.1.slnx' --no-restore -c Debug
dotnet build 'Library Management System v0.1.slnx' --no-restore -c Release
dotnet test --solution 'Library Management System v0.1.slnx' --no-restore -c Debug
```

Open the `.slnx` in Visual Studio and set **Library Management System v0.1**, rather than its Tests project, as the startup project. Start the application normally. No sample account or password is supplied. Student signup creates only Student accounts. An authorized database administrator must provision/assign a legitimate initial staff account through the organization's approved process; never embed staff credentials or convert anonymous signup into staff registration.

## Database configuration

The development default remains Windows integrated authentication to `(localdb)\MSSQLLocalDB`, database `LibraryDB`. SQL Server is separate from the application and is not bundled in the release. Set `LMS_CONNECTION_STRING` in the launching process to override the default. Example with no embedded password:

```powershell
$env:LMS_CONNECTION_STRING='Server=(localdb)\MSSQLLocalDB;Database=LibraryDB;Integrated Security=True;TrustServerCertificate=True'
```

Visual Studio inherits environment settings when it starts; restart it after changing the launching environment. For a managed remote server use a valid server certificate and `Encrypt=True;TrustServerCertificate=False`, appropriate Windows identities and only the necessary database permissions. LocalDB is per Windows user. Do not run the application under a different account and expect that user's development database to exist.

Existing databases and records are preserved. Back up an existing database before deployment. `Database/CreateEmptySchema.sql` reproduces the inspected schema for a **new empty database only** and refuses an existing populated schema. It is not an upgrade/migration script. Read [DATABASE_DOCUMENTATION.md](DATABASE_DOCUMENTATION.md) before using it.

## Tests

Unit tests require no SQL database. SQL tests skip unless explicitly opted in. Prepare a new, empty, specially tagged database using:

```powershell
& '.\Library Management System v0.1.Tests\Prepare-IsolatedDatabase.ps1' -Database LibraryDB_Phase21_Test_20261108_02
$env:LMS_TEST_CONNECTION_STRING='Server=(localdb)\MSSQLLocalDB;Database=LibraryDB_Phase21_Test_20261108_02;Integrated Security=True;TrustServerCertificate=True'
dotnet test --solution 'Library Management System v0.1.slnx' -c Debug
```

Choose a new suffix if that name already exists. Preparation never resets or deletes a database. Tests refuse ordinary database names and require the isolated-test extended property. They create synthetic records only in the tagged database, retain those fixtures, and remove only their own temporary fault-injection triggers. Do not use production for testing. See [TEST_REPORT.md](TEST_REPORT.md) for exact scope, limitations and opt-in UI harnesses under the solution's `validation` directory.

## Publish

```powershell
dotnet publish '.\Library Management System v0.1\Library Management System v0.1.csproj' -p:PublishProfile=WindowsFolder -o '.\artifacts\win-x64'
```

The profile produces a folder containing the Windows x64 app, .NET/Windows Desktop **10.0.13**, Guna UI2 and SqlClient dependencies. Copy/extract the entire folder, then run `Library Management System v0.1.exe`. It is self-contained, untrimmed and not single-file. No separate .NET runtime installation is needed for this package; SQL Server/database setup is still required. Runtime/security servicing requires republishing with a supported patched runtime. See [RELEASE_NOTES.md](RELEASE_NOTES.md).

Guna licensing remains the vendor's existing mechanism. Native Designer verification encountered its activation dialog; the license owner must complete the legitimate vendor procedure and verify redistribution rights. No license key is stored in source. Windows application-control policies are left intact; ask the responsible administrator to approve/sign the release through the normal process if a managed policy blocks it.

## Operations

Data loads on screen entry/activation and after committed changes; Refresh buttons stay removed. There is no continuous cross-instance polling. Return to/re-enter a page to pick up changes made by another application instance. Sidebar pages remain embedded and cached; both dashboards start maximized. Archive/restore preserves record identity and history.

Safe bounded diagnostics are under `%LOCALAPPDATA%\LibraryManagementSystem`: `application-diagnostics.log` with one rotated predecessor, and the existing bounded `account-diagnostics.log`. Messages contain fixed operation names, timings, exception types and numeric codes, not passwords, hashes, connection strings, SQL values or personal records. Use the displayed reference to correlate a failure. Do not collect private database backups for routine support.

Further documentation: [architecture](SYSTEM_ARCHITECTURE.md), [database](DATABASE_DOCUMENTATION.md), [design system](UI_UX_DESIGN_SYSTEM.md), [changes](CHANGELOG.md), [release notes](RELEASE_NOTES.md), [test report](TEST_REPORT.md).
