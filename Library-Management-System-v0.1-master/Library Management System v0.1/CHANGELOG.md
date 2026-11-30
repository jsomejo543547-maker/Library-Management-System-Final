# Changelog

## 0.1.0 — Phase 21 — 2026-11-08

- Added verified-session/current-database-role checks at sensitive service boundaries, own-student checks and archive actor matching; retained Student/Librarian/Admin routing.
- Made inventory edits, borrowing, returns, likes and view-counter changes consistent under concurrency and rollback. Returns now use database record identity. Due today no longer becomes overdue prematurely.
- Reused the guarded borrow transaction for student borrowing; retained existing due-date and duplicate-title policies. Archive/restore retains original identity/history and active-loan restrictions.
- Added schema-aligned validation, duplicate username race handling, malformed-hash rejection, safe bounded diagnostics, logout/session clearing and signup-dialog disposal.
- Protected committed notifications from subscriber errors and marshaled refresh notifications to the UI thread. Existing automatic loading, embedded navigation and flicker repairs remain.
- Corrected nullable grid/resource/combo-box paths and synchronized deterministic ranking ties between staff overview and full rankings.
- Moved from .NET 9 to supported .NET 10 and published patched 10.0.13 self-contained Windows x64 output. Removed four unreferenced UI/chart packages; retained Guna UI2 and SqlClient. Added dependency lock files and the installed SDK's Microsoft Testing Platform configuration.
- Expanded the original 3 receipt tests to 41 tests, including 11 isolated SQL workflows, and preserved portable opt-in UI/printing regression harnesses.
- Added a guarded schema-only script for new empty databases, isolated-test provisioning and the requested architecture/database/test/release/review documents. Production schema and records were not changed.

Outstanding: full native Designer verification encountered a Guna activation prompt; published-app launch was denied by Computer Use approval; human UAT, physical printers, real 150% DPI/multi-monitor checks and clean-machine deployment remain unverified. See TEST_REPORT.md.
