# PROJECT CLEANUP REPORT — Phase 22

Completed 2026-11-09 (Asia/Manila). Scope follows the user's complete second Phase 22 attachment. This was maintenance of the existing system; no UI redesign, new feature, role-policy change or database-schema change was introduced.

## A. Project Overview

The maintained solution is `C:\Users\ryrym\OneDrive\Desktop\Library modified\Library-Management-System-v0.1-master\Library Management System v0.1.slnx`. It contains the Windows Forms application and its existing xUnit test project. The app's entry point remains Program.Main, output WinExe, target net10.0-windows, nullable/implicit imports enabled, native Guna UI2, SQL Server through Microsoft.Data.SqlClient, and win-x64 self-contained deployment. Debug and Release baseline builds both had **0 errors / 0 warnings**. Git already contained substantial earlier-phase modified/untracked files and one earlier deletion; these were preserved without reset, clean, index changes or a commit.

The live Visual Studio window inspected during cleanup was the **older Phase 21 QA copy** under `Documents/Codex/.../work/phase21/solution`, with its Tests startup selection and unsaved Designer buffers. It was left untouched. To use the cleaned application, open the maintained solution linked above and set **Library Management System v0.1** as startup project. The older QA workspace is outside this project and was not removed.

Recoverable baseline: `C:\Users\ryrym\Documents\Codex\2026-10-22\a\work\phase22\source-backup.zip` contains **335** source/configuration/reference files, including uncommitted/untracked earlier work and the nested copy's source. Archive CRC integrity was checked. A separate full nested-repository archive and intact quarantine retain its Git history and IDE state. No production database was opened for cleanup or modified.

## B. Original Structure

```text
Library-Management-System-v0.1-master/
  .git/                         existing active Git history
  .vs/                          active IDE state (preserved)
  Library Management System v0.1.slnx
  global.json
  Library Management System v0.1/
    Controls/ Data/ Database/ Domain/ Forms/ Helpers/ Printing/
    Properties/ Repositories/ Resources/ Security/ Services/
    Theme/ ViewModels/ Views/ Design/ Assets/ Licenses/
    bin/ obj/                   generated output/cache and older builds
  Library Management System v0.1.Tests/
  validation/                   eight opt-in Windows regression harnesses
  TestResults/                  generated/ignored
  Library-Management-System-v0.1-master/
    .git/ .vs/ old net9 solution/application
```

All source folders and project/configuration/resource files were inventoried. Git object contents and private generated/browser-cache contents were not treated as application source or printed. The active compiler input was analyzed with the installed Roslyn compiler using its real reference assemblies and generated application configuration: **231 syntax trees**. Named event subscriptions, constructor/factory references, inherited/partial classes, string/reflection use, resource links, startup and publishing metadata were inspected alongside reference candidates.

| Finding | Classification | Action |
|---|---|---|
| Inactive nested net9 repository with old dependencies | A — confirmed redundant in active project tree | Full verified archive, then moved intact outside project |
| Five unreferenced private methods | A — confirmed obsolete | Removed after compiler + Designer/event/reflection checks |
| Two obsolete inventory repository methods/contracts | A — confirmed obsolete | Removed; active service uses guarded atomic update |
| 143 unnecessary imports | A — compiler verified | Removed using actual compilation semantics, preserving BOM/newline style and code |
| CatalogCategoryPanel, CatalogCopyIndicators, RoundedPanel | B — uncertain toolbox/future design use | Preserved and listed for review |
| Uncalled StyleFieldLabel in StudentManagementForm.Designer.cs | B — sensitive Designer location | Preserved; no Designer surgery |
| Legitimate forms, controls, resources, diagnostics and tests | C — required | Preserved |
| bin/obj/.vs/TestResults, older net9/browser caches | D — generated/ignored | Retained; no tracked generated artifacts found, working installers protected |

## C. Files Removed

**No active source file, legitimate form, Designer file, resource, database, signing file or working deployment was permanently deleted.** The inactive nested repository was removed from the active project tree by moving all **483 files / 45,258,856 bytes** intact to:

`C:\Users\ryrym\Documents\Codex\2026-10-22\a\work\phase22\quarantine\Library-Management-System-v0.1-master`

Full recovery archive: `C:\Users\ryrym\Documents\Codex\2026-10-22\a\work\phase22\nested-project-backup.zip`. ZIP CRC and every moved file's SHA256 were verified. Its old net9 project is absent from the maintained `.slnx`, project references and actual compiler inputs. Active resource file references resolve within the maintained app. It contains no library MDF/LDF/backup, ClickOnce setup/deployment manifest or signing key; its SQLite files are old `.vs` IDE indices. The original active `.git` and `.vs` were preserved.

[PROJECT_CLEANUP_REMOVED_FILES.csv](PROJECT_CLEANUP_REMOVED_FILES.csv) is the **complete per-file ledger**, including Git metadata and IDE cache files: original path, category, action, reason/dependency evidence, verification, recovery path and hash. The maintained-source portion of that moved copy is listed here:

| Original path | Category | Action/evidence |
|---|---|---|
| `Library-Management-System-v0.1-master/.gitattributes` | A — inactive project copy | Moved intact into recovery folder; archived and hash-verified |
| `Library-Management-System-v0.1-master/.gitignore` | A — inactive project copy | Moved intact into recovery folder; archived and hash-verified |
| `Library-Management-System-v0.1-master/Library Management System v0.1.slnx` | A — inactive project copy | Moved intact into recovery folder; archived and hash-verified |
| `Library-Management-System-v0.1-master/Library Management System v0.1/GlobalUsings.cs` | A — inactive project copy | Moved intact into recovery folder; archived and hash-verified |
| `Library-Management-System-v0.1-master/Library Management System v0.1/Library Management System v0.1.csproj` | A — inactive project copy | Moved intact into recovery folder; archived and hash-verified |
| `Library-Management-System-v0.1-master/Library Management System v0.1/Library Management System v0.1.csproj.user` | A — inactive project copy | Moved intact into recovery folder; archived and hash-verified |
| `Library-Management-System-v0.1-master/Library Management System v0.1/Program.cs` | A — inactive project copy | Moved intact into recovery folder; archived and hash-verified |
| `Library-Management-System-v0.1-master/Library Management System v0.1/Assets/.gitkeep` | A — inactive project copy | Moved intact into recovery folder; archived and hash-verified |

Removed code inside retained active files:

| Location | Removed member | Evidence / validation |
|---|---|---|
| Forms/Authentication/Form1.cs | Link_MouseEnter, Link_MouseLeave | Private, no named event/Designer/constructor/reflection caller; old HTML-label hover implementation; login route/Designer-construction regression suite passes |
| Forms/Authentication/SignUpForm.cs | Link_MouseEnter, Link_MouseLeave | Same unwired obsolete pair; current signup controls/handlers retained; signup/security tests pass |
| Forms/Students/StudentManagementForm.cs | btnClear_Click | No corresponding current button hookup/reference; ClearFields and current editor actions remain; build/control suites pass |
| Repositories/IBookManagementRepository.cs + SqlBookManagementRepository.cs | FindInventoryAsync and UpdateAsync | Unused split-read/compatibility API replaced by UpdateInventoryAsync; current service directly invokes atomic path; concurrency/stock-edit SQL tests pass |

## D. Code Consolidation

The duplicate obsolete hover implementations were removed from both authentication forms. Their unused event handlers cannot execute a user action. No active event subscription was removed. The static named-subscription audit found **no duplicate same-owner/control/event/handler connection**. Hover hooks on distinct child controls, per-row dynamic subscriptions and interface implementations were preserved.

Two identical no-op `async` loader delegates now return Task.CompletedTask directly with the same Func<Task> contract. Authentication, authorization, validation, logging and form lifetime handling are unchanged. Obsolete repository declarations and their unused SQL/read-update wrapper were removed from both interface and implementation; the shared atomic stock path remains the only service update path.

The repeated-body audit found **22 groups before / 20 after**. Remaining repetitions include Designer Dispose, framework focus/paint callbacks, separate ranking templates and view-specific loaders. They were retained because sharing them would add abstraction or risk control ownership/serialization or differing behavior. Student/staff navigation and distinct data/permission checks were not merged. Already-shared transactional borrowing and authorization remain unchanged.

Unused-import analysis found **143 imports in 76 files**. After cleanup it reports **0 unnecessary imports** and only the deliberately retained private Designer helper. Compiler analysis excludes explicit interface implementations and framework overrides from dead-method removal. Existing global/SDK implicit imports remain available. No new application dependency or utility framework was added.

All **79** modified source/configuration files (paths relative to maintained solution):

| File | Change |
|---|---|
| `.gitignore` | allow only the two reviewed shared .pubxml profiles; retain private user/signing/build exclusions |
| `Library Management System v0.1/Controls/Chip.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Controls/ReceiptBarcode.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Controls/ReceiptPaper.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Controls/ReceiptPlaceholder.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Controls/ReceiptRule.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Controls/RoundedButton.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Controls/RoundedComboBox.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Controls/RoundedDatePicker.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Controls/RoundedPanel.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Controls/RoundedTextBox.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Controls/StatusBadge.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Controls/StudentGridView.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Controls/VectorIcon.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Forms/Authentication/Form1.cs` | remove two unwired hover handlers; simplify no-op loader delegate |
| `Library Management System v0.1/Forms/Authentication/SignUpForm.cs` | Remove 9 compiler-proven unnecessary imports; remove two unwired hover handlers; simplify no-op loader delegate |
| `Library Management System v0.1/Forms/Loans/ReturnBooks.cs` | Remove 8 compiler-proven unnecessary imports |
| `Library Management System v0.1/Forms/Reporting/ReceiptForm.cs` | Remove 8 compiler-proven unnecessary imports |
| `Library Management System v0.1/Forms/Students/StudentManagementForm.cs` | remove obsolete unwired btnClear_Click; keep ClearFields and active actions |
| `Library Management System v0.1/GlobalUsings.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Presenters/BookManagementPresenter.cs` | Remove 3 compiler-proven unnecessary imports |
| `Library Management System v0.1/Presenters/BorrowingPresenter.cs` | Remove 4 compiler-proven unnecessary imports |
| `Library Management System v0.1/Presenters/LeaderboardPresenter.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Presenters/LibrarianDashboardPresenter.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Presenters/LoginPresenter.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Presenters/MyBorrowedBooksPresenter.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Presenters/ReceiptPresenter.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Presenters/ReturnBooksPresenter.cs` | Remove 3 compiler-proven unnecessary imports |
| `Library Management System v0.1/Presenters/StudentDashboardPresenter.cs` | Remove 4 compiler-proven unnecessary imports |
| `Library Management System v0.1/Presenters/StudentManagementPresenter.cs` | Remove 3 compiler-proven unnecessary imports |
| `Library Management System v0.1/Presenters/StudentRegistrationPresenter.cs` | Remove 4 compiler-proven unnecessary imports |
| `Library Management System v0.1/Presenters/UnavailableBooksPresenter.cs` | Remove 3 compiler-proven unnecessary imports |
| `Library Management System v0.1/Presenters/ViewBookPresenter.cs` | Remove 3 compiler-proven unnecessary imports |
| `Library Management System v0.1/Repositories/IAccountRepository.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Repositories/IArchiveRepository.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Repositories/IBookManagementRepository.cs` | Remove 1 compiler-proven unnecessary imports; remove unused legacy inventory read/update declarations |
| `Library Management System v0.1/Repositories/IBorrowingRepository.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Repositories/ILeaderboardRepository.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Repositories/ILibrarianDashboardRepository.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Repositories/IMyBorrowedBooksRepository.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Repositories/IReceiptRepository.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Repositories/IReturnBooksRepository.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Repositories/IStudentCatalogRepository.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Repositories/IStudentManagementRepository.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Repositories/SqlAccountRepository.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Repositories/SqlArchiveRepository.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Repositories/SqlBookManagementRepository.cs` | Remove 2 compiler-proven unnecessary imports; remove unused FindInventoryAsync query and UpdateAsync compatibility wrapper; retain atomic UpdateInventoryAsync |
| `Library Management System v0.1/Repositories/SqlBorrowingRepository.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Repositories/SqlLeaderboardRepository.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Repositories/SqlLibrarianDashboardRepository.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Repositories/SqlMyBorrowedBooksRepository.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Repositories/SqlReceiptRepository.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Repositories/SqlReturnBooksRepository.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Repositories/SqlStudentCatalogRepository.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Repositories/SqlStudentManagementRepository.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Repositories/SqlStudentRegistrationRepository.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Security/UserSession.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Services/ArchiveService.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Services/AuthenticationResult.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Services/AuthenticationService.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Services/AuthorizationService.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Services/BookManagementService.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Services/BorrowingService.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Services/IArchiveService.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Services/IBookManagementService.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Services/IBorrowingService.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Services/IStudentCatalogService.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Services/IStudentRegistrationService.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Services/LeaderboardService.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Services/LibrarianDashboardService.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Services/MyBorrowedBooksService.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Services/ReceiptService.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Services/ReturnBooksService.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Services/StudentCatalogService.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Services/StudentManagementService.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Services/StudentRegistrationService.cs` | Remove 2 compiler-proven unnecessary imports |
| `Library Management System v0.1/Theme/DrawingHelpers.cs` | Remove 1 compiler-proven unnecessary imports |
| `Library Management System v0.1/Theme/Theme.cs` | Remove 3 compiler-proven unnecessary imports |
| `Library Management System v0.1/Views/ILoginView.cs` | Remove 1 compiler-proven unnecessary imports |

Additional deliverables: this report and the complete CSV ledger. The protected starting source ZIP and Phase-22-only review diff are in the external Codex workspace.

## E. Dependency Changes

**No package, package version, project file or dependency lock changed.** Application direct packages remain Guna.UI2.WinForms 2.0.4.8 and Microsoft.Data.SqlClient 7.1.1. The existing test SDK 18.11.0, xUnit v3 4.0.2 and Visual Studio runner 4.0.1 remain for test execution/discovery. Required transitive Microsoft/runtime libraries were inspected through restored assets/package inventory and retained. No NuGet-cache DLL was deleted. Final NuGet audit reported **no known vulnerable packages**; this is an execution-time feed result, not a general security certification.

`.gitignore` already excludes bin, obj, .vs, TestResults and private publish/signing outputs. It now makes only the two reviewed nonsecret shared profiles eligible for source control: ClickOnceProfile.pubxml and WindowsFolder.pubxml. The generic profile exclusion and `*.user`/PFX exclusions remain for other/private settings. `git check-ignore` verified the two profiles are eligible and ClickOnceProfile.pubxml.user stays ignored. Nothing was automatically staged or committed.

## F. Designer Verification

Every `.Designer.cs` and `.resx` is **byte-for-byte unchanged** from the Phase 22 starting snapshot. Project/resource generation settings and all static layouts, ownership, event hookups and Dispose methods remain intact. All **16 Form classes** were mapped (15 concrete screens + the intentional StudentCollectionForm base); all remain:

| Form | Purpose / opener | Design association |
|---|---|---|
| `LibrarianDashboard` | Only staff navigation/home shell; login factory | Designer + resx retained |
| `Form1` | Login and role routing; Program composition root | Designer + resx retained |
| `SignUpForm` | Student signup; login factory | Designer + resx retained |
| `BookManagement` | Staff inventory/editor; staff shell factory | Designer + resx retained |
| `UnavailableBooksForm` | Archived catalog/restore; staff shell factory | Designer + resx retained |
| `BookCatalogForm` | Student catalog; StudentDashboard factory | Designer + resx retained |
| `LikedBooksForm` | Own liked collection; StudentDashboard factory | Designer + resx retained |
| `StudentCollectionForm` | Intentional shared logic base for Catalog/Liked Books | Logic-only base; concrete child designs retained |
| `StudentDashboard` | Only student navigation/home shell; login factory | Designer + resx retained |
| `ViewBookForm` | Selected book details; catalog/liked factories | Designer + resx retained |
| `BorrowingForm` | Staff borrowing; staff shell factory | Designer + resx retained |
| `MyBorrowedBooksForm` | Own current loans; student shell factory | Designer + resx retained |
| `ReturnBooks` | Active loans/due-date edits/returns; staff shell factory | Designer + resx retained |
| `LeaderboardsForm` | Full rankings; student/staff factories | Designer + resx retained |
| `ReceiptForm` | Borrowing receipts/printing; staff shell factory | Designer + resx retained |
| `StudentManagementForm` | Student accounts/archive/restore; staff shell factory | Designer + resx retained |

The eight Windows suites constructed/rendered the native controls in their existing design contexts; the inventory passed **119 checks across 37 Form/UserControl types**. All **14 resource entries** were inspected; file references resolve, with **0 broken links**. Identical empty/header resx files were preserved because their individual names and associations belong to separate Designer components. All four authentication icon assets and the original HTML design references remain.

**Native Visual Studio Designer open/save/reopen was not re-executed against the cleaned original solution in this phase.** The current Visual Studio window is an older QA copy with unsaved Designer buffers; it was not closed, reloaded, saved or discarded. Cleanup was kept low risk: no Designer/resource edits or uncertain component removal. The design-context rendering checks and clean builds are separate evidence and are not presented as a native Designer round-trip pass.

## G. Regression Testing

| Executed check | Result | Scope |
|---|---|---|
| Baseline Debug and Release | PASS, 0 errors / 0 warnings | Maintained original solution before cleanup |
| Locked restore | PASS | Actual maintained project; package/lock files unchanged |
| Cleaned Debug and Release builds | PASS, 0 errors / 0 warnings | Actual maintained project |
| Debug automated suite | 41 passed, 0 failed, 0 skipped | Cleaned staged sources; 30 non-SQL + 11 actual isolated SQL scenarios |
| Release automated suite | 41 passed, 0 failed, 0 skipped | Actual maintained project after cleanup/quarantine |
| Smooth transitions | PASS, 90 assertions | Cached navigation/geometry, delayed reads, one details/view action, redraw scopes |
| Student sidebar | PASS, 84 assertions | Five destinations, caching, redraw isolation, three window sizes |
| Staff sidebar | PASS, 65 assertions | Receipts/archives, pending reads, caching, three window sizes |
| Receipt printing | PASS, 106 assertions | Form binding, PreviewPrintController, A4/80mm/58mm, wrapping/pagination/disposal |
| Cover colors | PASS, 136 assertions | Catalog/liked/details identity, cover/spine/heart bindings |
| Embedded close/login routing | PASS, 122 assertions | Eight embedded pages; Student/Librarian/Admin route and maximized/close lifecycle with fake services |
| Heart/auto-load | PASS, 90 assertions | Liked fill, no Refresh buttons, 13 loaders and change/visibility queuing |
| Form inventory | PASS, 119 checks | 37 types; design-context construction/rendering at three window bounds |
| Post-cleanup compiler audit | PASS | 0 compilation errors, 0 unnecessary imports; retained Designer-helper candidate documented |
| Resource audit | PASS | 0 broken references; no resource deletions |
| ClickOnce generation | PASS | Visual Studio MSBuild with existing profile; isolated output and locked restore |
| ClickOnce manifest/package verification | PASS | 309 files, 307 referenced sizes/hashes and both manifests; setup.exe present; runtime/Windows Desktop 10.0.13 |
| Existing working ClickOnce package | PRESERVED | All 309 original file hashes identical before/after cleanup |
| Native Designer round-trip / human end-to-end / physical printer / new ClickOnce install | UNVERIFIED | Not substituted with automated build/render results |

The seven behavior/printing suites total **693 assertions**, separate from the 119 inventory checks and xUnit cases. Actual native DeviceDpi was **120 (125%)**; three resized windows are not three physical monitors. No physical print or new software installation was performed. The SQL suite uses only the explicitly tagged `LibraryDB_Phase21_Test_20261108_01`, containing synthetic fixtures; it never falls back to production. It verifies authentication/role/ownership, duplicate signup, borrowing/last-copy races, exact/double returns, rollback, stock edits, archive/restore history, like/view counters, student counts/rankings, due-today status and connection-failure recovery. Production schema, records and password format remain unchanged.

The ClickOnce check used separate directories under `outputs/phase22`, with maximum final path 197 characters. The original working installer's location, profile fields, version/revision, signing configuration and all package files were retained. This phase did not repeat the Visual Studio GUI copy step; it verified MSBuild generation and the copied manifest-referenced package. Original Phase 21 release/source/evidence ZIPs were not removed or overwritten.

## H. Final Structure

```text
Library-Management-System-v0.1-master/
  .git/ .vs/                    original history/live IDE state preserved
  .gitignore                    reviewed profiles now eligible
  global.json                   unchanged SDK/test runner
  Library Management System v0.1.slnx
  Library Management System v0.1/
    Controls/ Data/ Database/ Domain/ Forms/ Helpers/ Printing/
    Properties/ Repositories/ Resources/ Security/ Services/
    Theme/ ViewModels/ Views/ Design/ Assets/ Licenses/
    PROJECT_CLEANUP_REPORT.md
    PROJECT_CLEANUP_REMOVED_FILES.csv
    bin/ obj/                   retained generated/ignored artifacts
  Library Management System v0.1.Tests/   all regression coverage retained
  validation/                   all eight useful UI/printing harnesses retained
  TestResults/                  generated/ignored

External recovery (not compiled or included in source control):
  Codex/.../work/phase22/source-backup.zip
  Codex/.../work/phase22/nested-project-backup.zip
  Codex/.../work/phase22/quarantine/Library-Management-System-v0.1-master/
```

The active project no longer contains the second nested solution/repository. All legitimate feature folders and namespaces stay in their established locations. To recover the inactive copy, move the intact quarantine folder back to its original path only when that destination does not already exist. For individual code rollback, extract/review the needed starting file from source-backup.zip; do not overwrite later unrelated edits blindly.

## I. Preserved Uncertain Files

| File / group | Evidence and reason retained |
|---|---|
| Controls/CatalogCategoryPanel.cs | No active named use found; public designer/toolbox-capable derived panel; current surface measures its own category rows. Preserved for ownership/future-toolbox review |
| Controls/CatalogCopyIndicators.cs | No active named use found; current details use Designer-defined copyDot controls. Public reusable control retained until toolbox use is explicitly retired |
| Controls/RoundedPanel.cs | No active named use found; explicit ToolboxItem(true) and serializable appearance properties indicate reusable Designer intent. Preserved |
| StudentManagementForm.Designer.cs:StyleFieldLabel | Compiler candidate has no caller, but it is in sensitive Designer source. Preserved with every Designer byte unchanged |
| Empty/identical resx associations | Distinct components need their own names/round-trip resources; duplicate boilerplate alone is not removal evidence |
| Design/*.html, Assets/.gitkeep, licenses and engineering docs | Design references, intentional placeholder or required documentation/notices; absence from runtime calls does not make them dead code |
| validation/* and all Tests files | Executed regression coverage and isolation guards; Console output/fake records are test-only, not production debug/demo data |
| Existing generated outputs / old net9 WebView cache | Already ignored and not active compiler source. Retained to avoid deleting historical deployments or user/browser state during source maintenance |

DataGridViewExtensions was retained despite the initial type-name triage: its extension method is actively invoked by LibrarianDashboard, and reflection is required to access the native double-buffered property. Explicit interface view methods, nested printing records/font holders, framework overrides and partial Designer types were also retained after semantic review. No class was deleted solely on a name/reference count.

## J. Outstanding Issues

The three public toolbox controls and one private Designer helper remain optional manual-review candidates. Full native Designer save/reopen, human account workflows, physical printer acceptance and installation of the newly generated ClickOnce test package remain unverified. No new critical defect was found in the executed checks. No new package/API/business framework or unrelated feature was introduced.

Current working ClickOnce publication remains at `C:/Users/ryrym/Documents/LMS-Publish/ClickOnce`. Preserve the complete installer folder. Keep the external recovery archives until the owner accepts this cleanup. The original production database and existing release packages were not deleted or migrated. Phase 22 stops here.
