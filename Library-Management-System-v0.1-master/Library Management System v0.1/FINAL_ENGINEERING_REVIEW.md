# LIBRARY MANAGEMENT SYSTEM – FINAL ENGINEERING REVIEW

Phase 21 • 2026-11-08 • Library Management System v0.1

## A. Executive Summary

**CONDITIONALLY READY.** Confirmed service-authorization and transaction-integrity defects were repaired without changing the production schema or records. Debug and Release build with zero warnings/errors; each configuration passed all 41 focused tests, including 11 actual SQL scenarios in an isolated database. Seven native-control/printing suites passed 693 assertions; a separate design-context inventory passed 119 checks across 37 types. Windows x64 self-contained publishing succeeded.

This is not a claim that all deployment gates passed. Guna's activation prompt limited native Designer inspection, and Computer Use approval denied published-executable launch. Published-process startup/login/basic operation, full Designer round-trip, human UAT, physical printers and actual 150% DPI/multi-monitor behavior remain unsigned. No licensing or Windows security bypass was attempted.

## B. System Overview

C# net10.0-windows Windows Forms; Guna.UI2.WinForms 2.0.4.8; Microsoft.Data.SqlClient 7.1.1; existing Forms/Presenters/Services/Repositories and SQL Server architecture. Tested on Windows 11 x64 build 26300, SDK 10.0.402, Visual Studio 18.11.0, LocalDB 17.0.4025.3. Both dashboard shells, embedded cached pages, HTML-inspired static designs, palette, auto-loading and vector receipts are retained. No new UI library or dependency-injection framework was added.

The old net9 target was moved to .NET 10 because .NET 9 support ends November 10, 2026 and the baseline dependency graph included a vulnerable cryptography package. The self-contained profile includes patched .NET/Windows Desktop 10.0.13. Four unused UI/chart packages were removed after code/resource searches; required Guna/SqlClient dependencies remain locked. See RELEASE_NOTES.md for primary support/advisory links.

## C. Files Modified

Paths below are relative to the solution root and compare against the Phase 21 starting snapshot, including earlier phases' existing uncommitted changes. Earlier phase work is not attributed to Phase 21. No unrelated duplicate nested repository was edited. Generated bin/obj/IDE caches, logs and release output are excluded from this source list.

| File | Status | Reason |
|---|---|---|
| `global.json` | Added | Select .NET 10 SDK and the supported Microsoft Testing Platform runner. |
| `Library Management System v0.1/CHANGELOG.md` | Added | Record justified Phase 21 changes and unresolved manual gates. |
| `Library Management System v0.1/Controls/RoundedComboBox.cs` | Modified | Clear null selection without violating nullable SelectedValue contract. |
| `Library Management System v0.1/Data/DatabaseConnection.cs` | Modified | Support process environment configuration while preserving integrated-security fallback. |
| `Library Management System v0.1/Data/TransactionCleanup.cs` | Added | Attempt uncancelled rollback and retain original exception with safe cleanup diagnostics. |
| `Library Management System v0.1/Database/CreateEmptySchema.sql` | Added | Reproduce the inspected existing schema for a new empty database, guarded and transactionally created. |
| `Library Management System v0.1/DATABASE_DOCUMENTATION.md` | Added | Describe inspected schema, invariants, statistics, audit limitations and safe setup. |
| `Library Management System v0.1/Domain/BusinessRuleException.cs` | Added | Identify fixed safe business-rule feedback without exposing arbitrary exception messages. |
| `Library Management System v0.1/FINAL_ENGINEERING_REVIEW.md` | Added | Provide requested A–K review and evidence-based conditional recommendation. |
| `Library Management System v0.1/Forms/Authentication/Form1.cs` | Modified | Clear verified session/password on dashboard exit and dispose the owned signup dialog. |
| `Library Management System v0.1/Forms/Books/BookManagement.cs` | Modified | Preserve existing handlers/layout and show safe logged failure feedback. |
| `Library Management System v0.1/Forms/Books/BookManagement.Designer.cs` | Modified | Use nullable Image resource cast; static layout/control hierarchy unchanged. |
| `Library Management System v0.1/Forms/Books/UnavailableBooksForm.cs` | Modified | Preserve existing handlers/layout and show safe logged failure feedback. |
| `Library Management System v0.1/Forms/Loans/BorrowingForm.cs` | Modified | Preserve existing handlers/layout and show safe logged failure feedback. |
| `Library Management System v0.1/Forms/Loans/ReturnBooks.cs` | Modified | Guard nullable grid paint/date values and provide safe logged failure feedback. |
| `Library Management System v0.1/Forms/Reporting/ReceiptForm.cs` | Modified | Preserve existing handlers/layout and show safe logged failure feedback. |
| `Library Management System v0.1/Forms/Students/StudentManagementForm.cs` | Modified | Preserve existing handlers/layout and show safe logged failure feedback. |
| `Library Management System v0.1/Helpers/ApplicationDiagnostics.cs` | Added | Bounded credential-free diagnostics and safe user-facing failure messages. |
| `Library Management System v0.1/Helpers/DataRefresh.cs` | Modified | Isolate committed-notification subscribers and marshal cross-thread refresh events. |
| `Library Management System v0.1/Library Management System v0.1.csproj` | Modified | Target supported net10 Windows, lock dependencies; remove unused app packages / retain test runner and schema fixture. |
| `Library Management System v0.1/Licenses/Guna.UI2.WinForms/LICENSE.txt` | Added | Preserve dependency-provided license/notice text; no credential or activation data. |
| `Library Management System v0.1/Licenses/Microsoft.Data.SqlClient.SNI.runtime/LICENSE.txt` | Added | Preserve dependency-provided license/notice text; no credential or activation data. |
| `Library Management System v0.1/Licenses/microsoft.netcore.app.runtime.win-x64/LICENSE.TXT` | Added | Preserve dependency-provided license/notice text; no credential or activation data. |
| `Library Management System v0.1/Licenses/microsoft.netcore.app.runtime.win-x64/THIRD-PARTY-NOTICES.TXT` | Added | Preserve dependency-provided license/notice text; no credential or activation data. |
| `Library Management System v0.1/Licenses/microsoft.windowsdesktop.app.runtime.win-x64/LICENSE` | Added | Preserve dependency-provided license/notice text; no credential or activation data. |
| `Library Management System v0.1/packages.lock.json` | Added | Freeze resolved dependency versions for reproducible locked restore and vulnerability review. |
| `Library Management System v0.1/Presenters/BookManagementPresenter.cs` | Modified | Keep existing orchestration while replacing unsafe raw exception text with safe logged feedback. |
| `Library Management System v0.1/Presenters/BorrowingPresenter.cs` | Modified | Keep existing orchestration while replacing unsafe raw exception text with safe logged feedback. |
| `Library Management System v0.1/Presenters/LeaderboardPresenter.cs` | Modified | Keep existing orchestration while replacing unsafe raw exception text with safe logged feedback. |
| `Library Management System v0.1/Presenters/MyBorrowedBooksPresenter.cs` | Modified | Keep existing orchestration while replacing unsafe raw exception text with safe logged feedback. |
| `Library Management System v0.1/Presenters/ReceiptPresenter.cs` | Modified | Keep existing orchestration while replacing unsafe raw exception text with safe logged feedback. |
| `Library Management System v0.1/Presenters/ReturnBooksPresenter.cs` | Modified | Keep existing orchestration while replacing unsafe raw exception text with safe logged feedback. |
| `Library Management System v0.1/Presenters/StudentDashboardPresenter.cs` | Modified | Keep existing orchestration while replacing unsafe raw exception text with safe logged feedback. |
| `Library Management System v0.1/Presenters/UnavailableBooksPresenter.cs` | Modified | Keep existing orchestration while replacing unsafe raw exception text with safe logged feedback. |
| `Library Management System v0.1/Presenters/ViewBookPresenter.cs` | Modified | Keep existing orchestration while replacing unsafe raw exception text with safe logged feedback. |
| `Library Management System v0.1/Printing/ReceiptPrintDocument.cs` | Modified | Mark fixed paper/layout validation as safe business feedback; retain vector printing behavior. |
| `Library Management System v0.1/Printing/ReceiptPrintRenderer.cs` | Modified | Mark fixed paper/layout validation as safe business feedback; retain vector printing behavior. |
| `Library Management System v0.1/Program.cs` | Modified | Compose one verified session/authorization instance and connect safe application exception handling. |
| `Library Management System v0.1/Properties/AssemblyInfo.cs` | Added | Grant the existing test assembly access to security helpers for focused tests. |
| `Library Management System v0.1/Properties/PublishProfiles/WindowsFolder.pubxml` | Added | Reproducible untrimmed self-contained Windows x64 Release profile, runtime 10.0.13. |
| `Library Management System v0.1/README.md` | Added | Provide accurate build/run/configuration/test/publish and operations instructions. |
| `Library Management System v0.1/RELEASE_NOTES.md` | Added | Describe the Windows package, deployment/rollback, compatibility and outstanding checks. |
| `Library Management System v0.1/Repositories/IAccountRepository.cs` | Modified | Add active identity/role lookup needed by service authorization. |
| `Library Management System v0.1/Repositories/IBookManagementRepository.cs` | Modified | Expose one atomic inventory-edit outcome instead of stale read/write composition. |
| `Library Management System v0.1/Repositories/SqlAccountRepository.cs` | Modified | Read active identity/role without exposing hashes to authorization consumers. |
| `Library Management System v0.1/Repositories/SqlArchiveRepository.cs` | Modified | Log rollback cleanup failures while retaining existing SQL authorization/archive transaction. |
| `Library Management System v0.1/Repositories/SqlBookManagementRepository.cs` | Modified | Serialize inventory edits with borrowing and handle complete numeric MFI suffixes. |
| `Library Management System v0.1/Repositories/SqlBorrowingRepository.cs` | Modified | Validate dates, exact active loans and conditional decrement inside the stock transaction. |
| `Library Management System v0.1/Repositories/SqlLeaderboardRepository.cs` | Modified | Deterministic Title/BookID tie order matching the dashboard. |
| `Library Management System v0.1/Repositories/SqlLibrarianDashboardRepository.cs` | Modified | Match deterministic ranking order with the full leaderboard. |
| `Library Management System v0.1/Repositories/SqlMyBorrowedBooksRepository.cs` | Modified | Require ReturnDate NULL for active-loan reads. |
| `Library Management System v0.1/Repositories/SqlReturnBooksRepository.cs` | Modified | Use database loan identity, serialize exact return/stock credit, guard duplicate returns and due-today status. |
| `Library Management System v0.1/Repositories/SqlStudentCatalogRepository.cs` | Modified | Share guarded borrowing and atomically commit like/view detail records and counters. |
| `Library Management System v0.1/Repositories/SqlStudentManagementRepository.cs` | Modified | Count actual active loans and reject vanished/inactive student update instead of false success. |
| `Library Management System v0.1/Security/UserSession.cs` | Added | Hold only verified identity and invalidate pending checks at logout. |
| `Library Management System v0.1/Services/ArchiveService.cs` | Modified | Enforce current verified role/ownership before existing use case; validate applicable identifiers/inputs. |
| `Library Management System v0.1/Services/AuthenticationService.cs` | Modified | Canonicalize supported roles, reject invalid inputs, begin verified session and clear failed session. |
| `Library Management System v0.1/Services/AuthorizationService.cs` | Added | Recheck verified account against current active database role and exact student ownership. |
| `Library Management System v0.1/Services/BookManagementService.cs` | Modified | Enforce current verified role/ownership before existing use case; validate applicable identifiers/inputs. |
| `Library Management System v0.1/Services/BorrowingService.cs` | Modified | Enforce current verified role/ownership before existing use case; validate applicable identifiers/inputs. |
| `Library Management System v0.1/Services/IAuthorizationService.cs` | Added | Define focused service guard contract and fail-closed default. |
| `Library Management System v0.1/Services/InputValidation.cs` | Added | Centralize actual schema limits and retained positive-quantity/nonpast-date rules. |
| `Library Management System v0.1/Services/LeaderboardService.cs` | Modified | Enforce current verified role/ownership before existing use case; validate applicable identifiers/inputs. |
| `Library Management System v0.1/Services/LibrarianDashboardService.cs` | Modified | Enforce current verified role/ownership before existing use case; validate applicable identifiers/inputs. |
| `Library Management System v0.1/Services/MyBorrowedBooksService.cs` | Modified | Enforce current verified role/ownership before existing use case; validate applicable identifiers/inputs. |
| `Library Management System v0.1/Services/PasswordSecurity.cs` | Modified | Reject null/malformed encoded hashes without changing the compatible password format. |
| `Library Management System v0.1/Services/ReceiptService.cs` | Modified | Enforce current verified role/ownership before existing use case; validate applicable identifiers/inputs. |
| `Library Management System v0.1/Services/ReturnBooksService.cs` | Modified | Enforce current verified role/ownership before existing use case; validate applicable identifiers/inputs. |
| `Library Management System v0.1/Services/StudentCatalogService.cs` | Modified | Enforce current verified role/ownership before existing use case; validate applicable identifiers/inputs. |
| `Library Management System v0.1/Services/StudentHomeDashboardService.cs` | Modified | Enforce current verified role/ownership before existing use case; validate applicable identifiers/inputs. |
| `Library Management System v0.1/Services/StudentManagementService.cs` | Modified | Enforce current verified role/ownership before existing use case; validate applicable identifiers/inputs. |
| `Library Management System v0.1/Services/StudentRegistrationService.cs` | Modified | Validate inputs and handle duplicate username races without permitting staff signup. |
| `Library Management System v0.1/SYSTEM_ARCHITECTURE.md` | Added | Document retained layers, session boundary, transactions, navigation and servicing. |
| `Library Management System v0.1/TEST_REPORT.md` | Added | Record executed results, failed initial attempts, limitations and role-based human UAT checklist. |
| `Library Management System v0.1/THIRD_PARTY_NOTICES.md` | Added | Record package license metadata and vendor license responsibilities without storing keys. |
| `Library Management System v0.1/UI_UX_DESIGN_SYSTEM.md` | Modified | Preserve established specification and append honest Phase 21 verification scope. |
| `Library Management System v0.1.Tests/BusinessBoundaryTests.cs` | Added | Exercise authorization-before-repository, actor spoofing, validation and atomic inventory contract. |
| `Library Management System v0.1.Tests/Library Management System v0.1.Tests.csproj` | Modified | Target supported net10 Windows, lock dependencies; remove unused app packages / retain test runner and schema fixture. |
| `Library Management System v0.1.Tests/packages.lock.json` | Added | Freeze resolved dependency versions for reproducible locked restore and vulnerability review. |
| `Library Management System v0.1.Tests/Prepare-IsolatedDatabase.ps1` | Added | Provision only a new guarded test database and marker; refuse reset/deletion. |
| `Library Management System v0.1.Tests/ReceiptServiceTests.cs` | Modified | Retain the original receipt cases with explicit authorized test access. |
| `Library Management System v0.1.Tests/SecurityTests.cs` | Added | Exercise password/role/session/revocation/ownership and error-sanitization cases. |
| `Library Management System v0.1.Tests/SqlIntegrationTests.cs` | Added | Eleven opt-in real-SQL concurrency, rollback, lifecycle, identity, ownership and statistics scenarios. |
| `Library Management System v0.1.Tests/TestSupport.cs` | Added | Explicit test authorization and repository proxies that fail on unexpected data access. |
| `validation/form-inventory/Checks.csproj` | Added | Portable opt-in Windows control regression harness; synthetic services, no SQL, excluded from app publish. |
| `validation/form-inventory/Program.cs` | Added | Portable opt-in Windows control regression harness; synthetic services, no SQL, excluded from app publish. |
| `validation/heart-color-auto-load/Checks.csproj` | Added | Portable opt-in Windows control regression harness; synthetic services, no SQL, excluded from app publish. |
| `validation/heart-color-auto-load/Program.cs` | Added | Portable opt-in Windows control regression harness; synthetic services, no SQL, excluded from app publish. |
| `validation/librarian-sidebar-flicker/Checks.csproj` | Added | Portable opt-in Windows control regression harness; synthetic services, no SQL, excluded from app publish. |
| `validation/librarian-sidebar-flicker/Program.cs` | Added | Portable opt-in Windows control regression harness; synthetic services, no SQL, excluded from app publish. |
| `validation/match-book-cover-colors/Checks.csproj` | Added | Portable opt-in Windows control regression harness; synthetic services, no SQL, excluded from app publish. |
| `validation/match-book-cover-colors/Program.cs` | Added | Portable opt-in Windows control regression harness; synthetic services, no SQL, excluded from app publish. |
| `validation/README.md` | Added | Explain opt-in UI checks and evidence limits. |
| `validation/receipt-print-design/Checks.csproj` | Added | Portable opt-in Windows control regression harness; synthetic services, no SQL, excluded from app publish. |
| `validation/receipt-print-design/Program.cs` | Added | Portable opt-in Windows control regression harness; synthetic services, no SQL, excluded from app publish. |
| `validation/remove-page-close-buttons/Checks.csproj` | Added | Portable opt-in Windows control regression harness; synthetic services, no SQL, excluded from app publish. |
| `validation/remove-page-close-buttons/Program.cs` | Added | Portable opt-in Windows control regression harness; synthetic services, no SQL, excluded from app publish. |
| `validation/smooth-transitions/Checks.csproj` | Added | Portable opt-in Windows control regression harness; synthetic services, no SQL, excluded from app publish. |
| `validation/smooth-transitions/Program.cs` | Added | Portable opt-in Windows control regression harness; synthetic services, no SQL, excluded from app publish. |
| `validation/student-sidebar-flicker/Checks.csproj` | Added | Portable opt-in Windows control regression harness; synthetic services, no SQL, excluded from app publish. |
| `validation/student-sidebar-flicker/Program.cs` | Added | Portable opt-in Windows control regression harness; synthetic services, no SQL, excluded from app publish. |

## D. Defects Identified and Resolved

| Issue | Severity | Module | Root cause | Fix | Verification |
|---|---|---|---|---|---|
| Sensitive operations trusted dashboard routing | High | Services/session | No verified identity/ownership at many service boundaries | Shared verified session, active database role/own-student checks, fail-closed defaults and actor matching | Unit checks across 34 entry points; real Student/staff/Admin/revocation SQL cases pass |
| Return could trust a mismatched UI BookID | High | Returns | Loan update and inventory key could diverge | Resolve exact database identity; compare expected ID and conditionally update one active loan plus stock in one transaction | Wrong-book/double/concurrent return and rollback pass |
| Inventory edit could overwrite a concurrent borrow | High | Stock editing | Separate active-loan/stock reads and writes | Shared book lock and atomic count/derived availability update | Concurrent edit/borrow and below-loans rejection pass |
| Likes/views detail and counter could separate | High | Student catalog | Multi-command operations lacked one guarded transaction | Student/book locks; detail/counter writes commit together; unique preference retained | Six-way likes/views, repeated unlike and injected failures pass |
| Due-today loan could be flagged overdue | Medium | Returns | Compared due date to current time | Compare to calendar day and require active loan | Real SQL due-today test passes |
| Duplicate signup/update race and missing service validation | Medium | Accounts/book/loan services | UI-only validation; duplicate precheck not sufficient | Schema limits, fixed Student signup role, duplicate SQL-code handling and affected-row validation | Boundary and SQL signup race pass |
| Raw provider text/inconsistent diagnostics | Medium | Presenters/Forms | Arbitrary exception.Message displayed or generic catches lost evidence | Safe fixed business feedback; bounded metadata-only diagnostics/references; cleanup logs | Sanitization test and source review pass; interactive error dialogs still human UAT |
| Notification failure could misreport a committed save | Medium | Refresh | Subscriber exceptions escaped publication; cross-thread invalidation unsafe | Isolate/log subscribers; marshal to form thread | Existing auto-load suite passes; source path review |
| Imminent EOL/vulnerable resolved package and unused legacy dependency warnings | High dependency risk | Build/release | net9 graph, four unreferenced packages | net10, patched self-contained runtime, unused package removal, locks | Debug/Release/publish pass; NuGet audit reports none known |
| Installed SDK test-runner incompatibility | Medium | Tests | MTP v2 project invoked through VSTest default | global.json runner selection and --solution usage | Baseline 3 and final 41 tests actually executed |
| Nullability warnings and unstable ranking ties | Low/Medium | Grids/resources/rankings | Nullable paint/resource assumptions; overview/top-five SQL tie order differed | Guard null paths; clear nullable combo selection; Title/BookID tie order on both views | Zero-warning builds, SQL ranking comparison and UI harnesses pass |
| Session/dialog lifetime gaps | Medium | Login | Old verified identity could remain; signup dialog not deterministically disposed | Clear session at failed login/dashboard exit; clear/re-mask password; using-owned signup | Session and fake-service route/lifecycle tests pass |

## E. Security Review

Password format remains compatible PBKDF2-SHA256, 600,000 iterations, random 16-byte salt, 32-byte key and fixed-time comparison. Valid older-iteration hashes upgrade only after verification. Malformed encodings fail safely. Aggregate inspection found no nonempty legacy Password or non-PBKDF2-format account; no account credentials were exported. Supported roles remain Student/Librarian/Admin. Anonymous signup cannot choose staff roles. Staff operations recheck current active role; students cannot substitute another student ID; archive actors match the verified session and archive SQL independently validates active staff.

Repository inputs are parameters. Dynamic production archive identifiers are selected from a fixed enum/whitelist. No new secrets/default passwords are embedded. Local development retains integrated-security fallback; managed-server identity, certificate and least-privilege configuration remain deployment responsibilities. Direct SQL privileges are outside the in-process role boundary. Diagnostics omit arbitrary messages, credentials, hashes, SQL parameters and private records. NuGet audit found no known vulnerable packages at execution time; that is not a general security certification. Guna license ownership/redistribution and release signing/application-control approval require legitimate deployment verification.

## F. Database Integrity Review

Read-only inspection documented seven actual application tables, their constraints/indexes and seven existing triggers. Seven aggregate integrity checks all returned zero. No production record/schema was repaired or migrated. A new tagged test database reproduced that schema without copying user records. Synthetic fixtures exercised borrow/return, last-copy competition, duplicate returns, quantity edits, failure rollback, likes/unlikes/views, archive/restore and current-role ownership. Borrowing entry points share the guarded transaction. Return trusts database record identity and credits once. Inventory editing derives availability under the book lock. Archive/restore keeps original IDs/history and prevents active-loan archival.

There is no implemented global outstanding-loan cap to test; none was invented. Existing per-title duplicate/eligibility/stock rules remain. SQL connection failure/recovery and injected transaction errors passed; actual network loss at COMMIT is unverified. Audit ActorID may be null because the existing SESSION_CONTEXT attribution is not set by the client. Dashboard statistics and their different existing student/staff due-soon windows are documented in DATABASE_DOCUMENTATION.md.

## G. Testing Results

Debug: 41 passed, 0 failed, 0 skipped. Release: 41 passed, 0 failed, 0 skipped. These are the same 41 cases, not 82 unique scenarios. Thirty cases cover independent security/business/receipt behavior; eleven use real isolated SQL. Seven native UI/printing harnesses: 693 passing assertions. Design-context form/control inventory: 119 passing checks over 37 types at three window sizes. NuGet audit: no known vulnerable packages reported. Initial fixture/runner failures and their actual corrections are recorded in TEST_REPORT.md.

Human Student/Librarian/Admin journeys remain pending. TEST_REPORT.md supplies expected results, actual automation coverage, negative cases and explicit pending status. No production test data was inserted. No physical print was sent. No old phase's pass was substituted for this candidate's execution.

## H. UI/UX Verification

The established UI_UX_DESIGN_SYSTEM.md remains authoritative and has verification notes appended. Burgundy/Cream/Ivory/Dusty Rose, Georgia/Segoe UI, Designer-defined cards/headers/covers/empty states, shared sidebars and embedded pages remain. No Refresh controls or duplicate page Close actions were reintroduced. Heart fills, matching cover colors, selected IDs, detail prebinding, automatic loaders, maximized route behavior and native redraw/cached-page regressions passed focused tests. A4/80mm/58mm vector printing, long text and pagination passed with PreviewPrintController.

The actual desktop DPI was 120 (125%). Window-size checks covered 1366x768, 1600x900 and 1920x1080; this is not three physical-monitor tests. All concrete static form/control types constructed/rendered without SQL; StudentCollectionForm is the intentional empty logic base. Native Visual Studio displayed the archived-books design but Guna's activation dialog limited inspection. Full native Designer serialization/save/reopen, other native designs, real 150% DPI/multi-monitor behavior and human visual acceptance remain unverified. A clean build is not used as evidence that these passed.

## I. Build and Deployment

Dependency restore, Debug and Release compilation succeeded with zero warnings/errors. Microsoft Testing Platform is explicitly selected and dependencies are locked. WindowsFolder.pubxml publishes untrimmed, non-single-file, self-contained win-x64 output including .NET/Windows Desktop 10.0.13. No database, real records, test assemblies, credentials or development caches are part of the application publish. README, release notes, schema-only setup and dependency notices accompany the package.

The published executable was not successfully launched: Computer Use approval rejected that action (“Computer Use was not approved to use 1”). This is an approval limitation, not evidence of an application crash or evidence it runs. Published-process startup/login/dashboard/basic action/clean exit and a clean-machine install remain UNVERIFIED. The package is not Phase-21 code-signed. Existing managed application-control/Mark-of-the-Web policies were not disabled or bypassed. Database backups/rights/server certificates, Guna licensing and the remaining installation smoke test must be verified before rollout.

## J. Known Issues

| Item | Severity / state | Required follow-up |
|---|---|---|
| Native Designer complete round-trip limited by Guna activation prompt | Verification/licensing gate | License owner resolves legitimate vendor activation; open/save/reopen all concrete forms and reusable controls |
| Published executable startup and human end-to-end journeys | Outstanding release verification | Run published package against isolated deployment, complete role-based UAT and clean exit |
| Physical printer, actual 150%/multi-monitor and clean-machine environment | Noncritical unverified environment | Verify target hardware/layout/driver and small-paper readability |
| SQL lost connection during COMMIT not physically fault-tested | Reliability limitation | Inspect record before retry after uncertain outcome; stage a controlled infrastructure failure test if required |
| Existing audit ActorID can be null; no cross-process push | Existing documented limitation | Do not present audit as complete actor attribution; navigate/reactivate to reload external changes |
| Direct database trust/permissions and unsigned app policy | Deployment security responsibility | DBA/platform owner validates least privilege, backup recovery and approved signing/application-control process |

No known unresolved critical/high application-code defect was identified in the inspected/tested paths. This bounded statement does not certify untested environments or future external database edits. No global loan policy, business-schema change, permanent delete feature or additional phase was introduced.

## K. Release Recommendation

**CONDITIONALLY READY.** Core service/SQL functionality, builds, dependency review, focused native-control regressions and publishing are verified. Full native Designer round-trip, published-process installation smoke test, legitimate vendor licensing, human UAT and physical environment checks remain outstanding. Withhold an unconditional production release until these gates are signed off; if one fails, resolve that failure before deployment. Phase 21 engineering changes and deliverables are complete within the documented verification limits. Stop here; no later phase is started.
