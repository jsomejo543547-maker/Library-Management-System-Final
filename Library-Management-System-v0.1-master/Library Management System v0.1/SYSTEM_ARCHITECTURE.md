# System architecture

Reviewed 2026-11-08. The existing Forms/Presenters/Services/Repositories architecture is retained. There is no new dependency-injection framework, embedded browser, ORM, database schema migration or navigation shell.

## Request flow

```text
Designer-defined Form/UserControl
  -> UI event + presenter -> service authorization/validation
  -> repository -> parameterized Microsoft.Data.SqlClient commands
  -> existing SQL Server schema and transactional constraints
  -> view model -> bind existing controls
```

`Program.cs` is the composition root. It builds one verified `UserSession`, one authorization service and the existing repository/service/presenter factories. Parameterless form constructors retain design-time behavior without opening SQL connections. `StudentCollectionForm` is the intentional logic-only base; concrete `BookCatalogForm` and `LikedBooksForm` own the editable static surfaces. Both dashboards remain their sole sidebar owners.

## Responsibilities

| Area | Responsibility |
|---|---|
| `.Designer.cs` / `.resx` | Permanent layout, controls, palette, fonts, resources and event connections |
| Forms / Controls | User input, selection identity, loading/empty/error states, binding, scrolling, navigation and native painting |
| Presenters | Orchestrate existing use cases and communicate view models/messages |
| Services | Verified identity/role/ownership, actual schema input limits, existing business rules and domain-to-view-model mapping |
| Repositories | Parameterized SQL, async reads, short transactions, lock order and affected-row checks |
| Domain / ViewModels | Structured data, outcomes and presentation calculations |
| Printing | Shared vector receipt layout, preview/driver printing, pagination, document lifetime |
| Helpers | Auto-load coordination, committed-change notifications, safe diagnostics and short synchronous redraw scopes |

## Authorization and session lifecycle

Authentication retains salted PBKDF2-SHA256 (600,000 iterations, 16-byte random salt, 32-byte key and fixed-time comparison). Existing valid older-iteration hashes upgrade after successful verification. Malformed formats are rejected. Supported roles are canonical Student, Librarian and Admin. Failed login clears an old session. Dashboard close/logout ends it and clears/re-masks the login password.

Sensitive services fail closed if authorization is omitted. Each operation validates the verified session against the account's current active SQL role. Student-specific actions/read models require that student's own ID; staff operations require active Librarian/Admin. Archive actor IDs must match the verified actor, and archive SQL retains its transaction-level active staff check. The former UI-only trust is removed. Direct access to the database is a separate trust boundary: a Windows principal with broad SQL rights can modify data outside this desktop application. Deploy with appropriate SQL permissions and trusted managed clients; in-process checks do not replace server/network policy.

## Transaction design

Borrow and return use consistent student -> book -> loan ordering where they share those records. Book rows use update/range locks to serialize stock changes; inventory editing holds the same book lock and calculates active loans before deriving availability. Likes/views lock the active student and book before writing both detail and counter in one transaction. Archive/restore retains serializable restrictions and original IDs. Transaction cleanup attempts rollback without cancellation and records cleanup failures without replacing the original failure. No automatic retry of uncertain commits is introduced.

Connections, readers, commands and transactions are disposed with `using`/`await using`. Repository SQL remains asynchronous; password work runs off the UI thread. Publication of a committed-change notification isolates a failed subscriber so it cannot turn a completed save into a reported database failure. Cross-thread notifications marshal to the owning form.

## Navigation and refresh

`FormDataRefresh` coordinates initial/activation/navigation reads, write guards, queued invalidations, cancellation and event unsubscription. Hidden pages defer reads; cached pages revalidate on navigation. `LibraryChanges` publishes committed Books/Students/Loans/Activity changes within this process. Existing AppRevision/ActivityLog database triggers remain, but no continuous cross-process polling is added.

Pages retain cached native handles. The existing native sidebar/content composition and short `ControlRedrawScope` swaps are retained; no redraw lock crosses an `await` or dialog loop. Details bind the already-selected book before display, then revalidate against active SQL data and record the existing one-view-per-open event. Hearts remain independent actions.

## Dependencies and servicing

Runtime packages are Guna.UI2.WinForms 2.0.4.8 and Microsoft.Data.SqlClient 7.1.1, with committed NuGet lock files. Four unreferenced UI/chart packages were removed after source/resource searches. Tests retain xUnit v3 and the existing .NET test SDK. `global.json` configures Microsoft Testing Platform for .NET 10; the command uses `dotnet test --solution ...`. Test-only fakes and injected-failure code are not compiled into the app. Self-contained publishing carries patched .NET/Windows Desktop 10.0.13 and avoids trimming/single-file resource risks.
