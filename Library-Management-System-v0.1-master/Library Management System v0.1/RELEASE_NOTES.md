# Release notes — 0.1.0 / Phase 21

Review date: 2026-11-08. **CONDITIONALLY READY** for a controlled demonstration after the remaining manual checks. This is not an unconditional production release certification.

## Delivered behavior

Service authorization now uses a verified login and the current active SQL role, rather than trusting which dashboard opened a form. Student records/actions remain scoped to that student. Borrowing, returns, stock edits, likes and views now commit their related changes together. A mismatched or repeated return cannot credit another book. Dashboard and leaderboard ties use the same stable order. Existing HTML-inspired layouts, burgundy/cream/ivory/rose styling, embedded pages, maximized dashboards, automatic loading, heart colors, cover mapping, archive/restore history and vector receipts are retained.

## Platform and package

Windows x64 folder publish, self-contained .NET/Windows Desktop 10.0.13, untrimmed, not single-file. Runtime source packages: Guna.UI2.WinForms 2.0.4.8 and Microsoft.Data.SqlClient 7.1.1. Development requires .NET 10 SDK; tested with 10.0.402/Visual Studio 18.11.0. Dependencies are locked. No SQL Server engine, database, user accounts, passwords, hashes or private records are packaged.

The move from net9.0-windows avoids the imminent .NET 9 end of support and the vulnerable cryptography dependency resolved by the baseline. The published runtime is pinned to 10.0.13; the final NuGet scan reported no known vulnerable packages. The original advisories concern CMS processing; the application was not found to parse CMS directly. Presence of the old package was not described as proof of an exploitable app path. [Microsoft support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core), [Microsoft/runtime advisory CVE-2026-84008](https://github.com/dotnet/runtime/security/advisories/GHSA-846f-f764-76mx), [Microsoft/runtime advisory CVE-2026-70162](https://github.com/dotnet/runtime/security/advisories/GHSA-2fmv-rv2c-59x7).

## Deployment

Back up the existing database. Extract/copy the **whole** win-x64 folder to a user-readable location. Configure the launching process's LMS_CONNECTION_STRING as documented in README.md. Use an existing compatible database or create a separate empty installation with the guarded schema script. No live-schema migration is required. Run Library Management System v0.1.exe. Verify legitimate Guna licensing/redistribution, SQL permissions/certificates and the deployment computer's managed application-control policy. Do not disable Windows protection to run it. This package is not code-signed by Phase 21.

If rollback is needed, close the app and restore the prior application folder and its SDK/project source from the retained source backup/version control. Phase 21 makes no production schema/data migration to reverse. Restoring a database backup is a separate DBA decision because it can discard later valid transactions. Do not overwrite an active database as routine app rollback.

## Evidence and remaining gates

Debug/Release: zero errors and zero warnings. Both configurations: 41/41 tests, no skips, including real SQL concurrency/rollback tests in a tagged isolated database. Seven existing UI suites: 693 assertions at 120 DPI; static form/control inventory: 119 assertions over 37 types. Printing verified vector layout and real PreviewPrintController, not physical paper.

The archived-books native Designer rendered its layout but a vendor activation prompt prevented full inspection. Native Designer round-trip for all screens is not signed off. The published executable was built, but Computer Use approval denied its launch; startup, login/dashboard/basic operation in the published process and clean-machine deployment are **UNVERIFIED**. Human student/staff/Admin UAT, physical printers, actual 150% DPI/multi-monitor operation and production authorization/backup configuration remain manual gates. Do not label the release fully deployment-tested until those checks pass. See TEST_REPORT.md for expected results and FINAL_ENGINEERING_REVIEW.md for the recommendation.
