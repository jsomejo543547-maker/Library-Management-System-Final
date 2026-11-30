# Phase 21 test report

Executed on **2026-11-08**, Windows 11 x64 build 26300, .NET SDK 10.0.402, Visual Studio 18.11.0. SQL integration used LocalDB 17.0.4025.3 and **LibraryDB_Phase21_Test_20261108_01**, a new tagged empty-schema database populated only with synthetic fixtures. Production inspection used read-only syscatalog/aggregate queries; no production DML/DDL was performed.

## Executed results

| Check | Result | Evidence / qualification |
|---|---|---|
| Baseline Debug build | PASS, 0 errors / 13 warnings | Original net9 candidate: nullable/resource warnings and unused ModernUI NU1701 |
| Baseline receipt tests | 3 passed after runner configuration fix | Installed .NET 10 SDK required MTP global runner selection; initial VSTest run failed before tests |
| Final dependency restore | PASS | Exact package versions plus committed lock files; final locked-mode check required before delivery |
| Final Debug solution build | PASS, 0 errors / 0 warnings | final-debug-build.log |
| Final Release solution build | PASS, 0 errors / 0 warnings | final-release-build.log |
| Final Debug automated tests | **41 passed, 0 failed, 0 skipped** | 30 non-SQL cases plus 11 actual SQL cases; tests-final-debug.log |
| Final Release automated tests | **41 passed, 0 failed, 0 skipped** | tests-final-release.log; same scenarios, not 82 distinct tests |
| NuGet vulnerability audit | No known vulnerable packages reported | final-dependency-audit.json; this does not certify all application code or vendor licensing |
| Windows folder publish | PASS | Self-contained win-x64 .NET/Windows Desktop 10.0.13; final-publish.log |
| Transition/navigation suite | PASS, 90 assertions | Cached pages/handles, delayed reads, rapid navigation, first-frame geometry, one detail view event, redraw scope safety |
| Student sidebar suite | PASS, 84 assertions | Native composition, five destinations, cached pages, no full-sidebar redraw toggles/unrelated invalidations |
| Staff sidebar suite | PASS, 65 assertions | Receipts/archives switching, pending-read navigation, cached pages and three window sizes |
| Receipt print suite | PASS, 106 assertions | Actual form binding and PreviewPrintController; A4/80mm/58mm, color/mono, long/unbroken text, pagination, disposal |
| Cover color suite | PASS, 136 assertions | Catalog/liked/details colors/spines across eight category cases, identity, rebind and heart backgrounds |
| Embedded-page / login-route suite | PASS, 122 assertions | Eight pages without Close controls/handlers; Student/Librarian/Admin maximized routing and return-to-login lifecycle with fake services |
| Heart / auto-load suite | PASS, 90 assertions | Rose-filled liked hearts, no Refresh controls, 13 loader-wired screens, initial/activation/change/hidden/queued loads |
| Form/control design-context inventory | PASS, 119 assertions | 37 types: 15 concrete Forms, one intentional logic base and 21 UserControls; construction, fonts, DrawToBitmap at 1366x768/1600x900/1920x1080 window bounds |
| Native Visual Studio Designer | **PARTIAL / NOT SIGNED OFF** | Archived-books static layout rendered, then Guna activation dialog obstructed full inspection. Other screens and save/reopen round-trip unverified |
| Published-process startup | **UNVERIFIED** | Computer Use approval denied launching the published exe: “Computer Use was not approved to use 1” |
| Human end-to-end UAT | **PENDING** | Service/repository and control-harness evidence below is not a human walkthrough |
| Physical printers / actual 150% DPI / multi-monitor / clean machine | **UNVERIFIED** | No claim these passed |

The seven control/printing suites total **693 assertions**, separate from the 119 inventory checks and xUnit cases. Their native DeviceDpi was **120 (125%)**. The corrected inventory (119 checks) and transition suite (90 checks) also passed in a separate **DPI-unaware 96-DPI** run; that is not a changed physical display setting. Resized offscreen/normal windows at three sizes are not three different physical monitors. No measured flicker-free guarantee is made for every GPU/session; these tests verified the specific redraw/caching regressions. Earlier phases' results were not substituted for current executions.

The finalized source was applied back to the user's original OneDrive project after comparing each existing file with the starting hash snapshot. Debug/Release there also built with zero warnings/errors, locked restore succeeded, all 41 Release tests passed with no skips against the isolated database, and publishing/auditing from that original project succeeded. Existing unrelated/unsaved work was not overwritten; prior modified files were backed up in the Phase 21 workspace. The x64 runtime graph is explicitly included in the NuGet lock file so ordinary locked restore and folder publish agree.

## Automated security/business cases

Password checks cover random salts, correct/incorrect verification, malformed formats, bounded iteration parsing and compatible weak-iteration upgrades without exposing password/hash values in assertion output. Authorization checks cover supported canonical roles, unsupported/unknown identities, active-account revalidation, current role changes, logout during a pending check, cancellation, student ownership and 34 sensitive entry points failing before a repository is touched. Input checks exercise actual schema limits, blank fields/passwords, zero/negative quantity, nonpast due dates, missing selection, numeric MFI suffixes above 999 and overflow. Receipt tests preserve correct IDs/status mapping and missing records. Error tests ensure generic exceptions do not echo credential-like contents.

## Eleven real SQL scenarios

1. Borrow -> reject duplicate -> receipt identity -> own current loans -> reject cross-student access -> refuse mismatched book return -> due-date edit -> return -> refuse repeated return -> retain history.
2. Two students compete for the last copy: one succeeds, one gets unavailable, stock never goes negative; two returns credit once.
3. Refuse quantity below active loans; concurrent stock edit and borrow leave availability equal to total minus loans.
4. Injected book-update failures roll back both sides of borrow and return; subsequent operations succeed.
5. Concurrent likes insert once; repeated unlike does not decrement twice; six views create six events/counter increments; injected failures leave no partial likes/views.
6. Librarian/Admin archive/restore preserves book/student IDs/history, refuses outstanding loans, excludes archived books and rejects archived login until restore.
7. Student cannot invoke staff borrowing/receipts, a forged staff actor is rejected and an archived staff identity loses access.
8. Duplicate signup race creates one Student with an empty legacy Password field; SQL-like search input is treated as literal parameter data.
9. Staff totals follow borrow/return and a due-today loan stays Borrowed rather than becoming overdue.
10. A new student's home counts/next loan/recent likes contain only that student's records; overview and leaderboard BookID/value orders agree.
11. Reapplying the empty schema refuses an existing schema; a deliberately unreachable connection fails and a following valid database read succeeds.

Injected SQL errors test transaction failure/rollback, not an actual network cable/process crash during COMMIT. A real lost connection at commit can leave an uncertain outcome; reload/check the existing record before retrying. No automatic blind write retry was added. Revocation checks are verified at operation start, not a claim that arbitrary external SQL cannot race a later statement.

Initial fixture failures were genuine test setup defects: OUTPUT without INTO is invalid on a trigger-enabled Users table. Replaced with SCOPE_IDENTITY; final SQL tests all executed. Initial analyzer warnings were fixed by propagating test cancellation; no warning suppression was added. A repeated portable form-inventory run completed its checks but failed during native teardown (Win32 1406). The inventory harness was corrected to own a normal WinForms message loop, drain disposal callbacks and report callback failures before PASS; the corrected native run exited successfully. The seven other portable suites also passed. This was a verification harness fix, not a hidden application exception suppression.

## Reproduce

From the solution root on Windows:

```powershell
dotnet restore 'Library Management System v0.1.slnx' --locked-mode
dotnet build 'Library Management System v0.1.slnx' -c Debug --no-restore
dotnet test --solution 'Library Management System v0.1.slnx' -c Debug --no-build --no-restore
```

Without LMS_TEST_CONNECTION_STRING, SQL cases intentionally skip; do not describe that run as a SQL pass. Prepare a **new** tagged database with the Tests project's Prepare-IsolatedDatabase.ps1, set the test connection as shown in README and run again. The fixture checks both database prefix and extended-property marker before selecting it. Production never becomes the test fallback. `validation/README.md` describes the opt-in Windows control/printing harnesses; they use synthetic services and no SQL. Native Designer and physical/human checks must be performed separately.

## Human UAT sign-off checklist

All rows below remain **PENDING human execution**. “Automated evidence” records what actually ran; it is not a claim that someone clicked through the published application. Use synthetic accounts/books in an isolated deployment and record date/operator/actual result for each row.

| Role / journey | Expected result | Actual automated evidence | Human status |
|---|---|---|---|
| Student sign in / home | Correct Student route, maximized shell, own counts | Authentication/service SQL and fake-service route harness passed | Pending |
| Catalog search / category / sort / grid-list | Real matching records, correct selected BookID, no duplicate sidebar | Parameterized SQL search and control harnesses passed; full sort/category combinations not manually exercised | Pending |
| Details / summary / due information | Selected title/author/category, matching cover, actual availability, wrapped/scrollable summary | Cover/transition harnesses passed; long summary binding and close-during-read checked | Pending |
| Like -> Liked Books -> Unlike | Own preference, rose heart, counts/current list update | Real SQL concurrency and auto-load/heart harnesses passed | Pending |
| Current loans / next return / due status | Own current loans, correct dates/status and two-day student due-soon rule | SQL ownership/dashboard and control checks passed | Pending |
| Student rankings | Same counts/order for active titles as staff overview | Real SQL ranking comparison passed | Pending |
| Student logout / next account | Session cleared, masked empty password, no prior student data | Session tests and fake-service shell lifecycle passed | Pending |
| Staff login / navigation | Librarian/Admin staff route, maximized single shell, embedded pages | Route/sidebar/navigation harnesses passed | Pending |
| Add / update / search book | Actual schema limits, correct identity/quantity, duplicate feedback | SQL add, stock-edit race, search and service-boundary tests passed | Pending |
| Register / edit / archive / restore student | Student-only account creation, empty legacy Password, loan restrictions/history | Signup race and archive/login SQL passed; normal student-edit UI flow still manual | Pending |
| Borrow / stock / duplicate / last copy | One correct record and decrement; stale duplicate/unavailable rejected | Real SQL full lifecycle and races passed | Pending |
| Receipt / preview / print | Selected borrowing identity, readable actual fields, suitable paper | Real SQL receipt and 106 print-layout assertions passed; physical paper unverified | Pending |
| Due-date edit / return | Valid dates, exact active loan, correct stock/history and auto-load | SQL lifecycle, double return, rollback and due-today checks passed | Pending |
| Archive / restore book | Refuse active-loan archive; same record restores without duplicates | Real SQL Librarian/Admin archive/restore passed | Pending |
| Staff overview / recent transactions / rankings | Correct physical-copy/account/loan statistics, historical events | Count transitions and ranking SQL passed; manual recent-event visual inspection pending | Pending |
| Admin allowed staff workflow | Existing staff operations/archives allowed; no new unrestricted admin feature | Admin authorization/route/archive SQL passed | Pending |
| Invalid/blank input / bad dates / missing selection | Clear safe feedback, no database change | Focused boundary tests passed | Pending |
| Invalid/archived login / student staff access / forged actor | Rejected at service/SQL boundary | Real SQL and unit security tests passed | Pending |
| Empty results / zero stock / repeated navigation / failure recovery | Stable empty/loading states, no bogus data, usable after failure | Control harnesses, last-copy SQL and disconnect/recovery tests passed | Pending |
| Visual Studio all forms/UserControls | Editable static surfaces without SQL, save/reopen succeeds | All types construct/render; one native layout seen, license dialog blocked remaining inspection | Pending license owner |
| Deployment laptop / desktop / printers | Published app starts, logs in, basic operation, clean exit; 100/125/150% DPI and hardware printing | Build/publish and native-125% harnesses passed; published launch denied by approval | Pending |

## Release gates

Engineering build, automated service/SQL checks, dependency audit and focused native-control regressions passed. Full native Designer save/reopen, Guna license/redistribution confirmation, published-process start/login/basic workflow/clean exit, human UAT, real 150%/multi-monitor checks and physical printer acceptance are not signed off. The correct recommendation is **CONDITIONALLY READY**, not READY FOR RELEASE. Treat a failed remaining manual gate as a reason to withhold deployment until resolved.

The [computer-use skill](<C:/Users/ryrym/.codex/plugins/cache/openai-bundled/computer-use/26.1103.32239/skills/computer-use/SKILL.md>) requires its [Windows automation guidance](<C:/Users/ryrym/.codex/plugins/cache/openai-bundled/computer-use/26.1103.32239/docs/guidance.md>), which states: **“Do not automate user authentication dialogs.”** This applies to the Guna purchase-email/license activation dialog encountered during native Designer inspection. The legitimate license owner must handle that dialog; no activation details were entered or bypassed. Separately, Computer Use approval denied the published executable launch. Neither limitation is a passing runtime/Designer test.
