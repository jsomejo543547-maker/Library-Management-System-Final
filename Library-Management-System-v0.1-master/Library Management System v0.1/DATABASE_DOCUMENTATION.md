# Database documentation

Inspected read-only on 2026-11-08 against the existing `LibraryDB` under per-user SQL Server LocalDB. Engine version: 17.0.4025.3. Collation: SQL_Latin1_General_CP1_CI_AS. Production records, passwords and hashes were not exported. No production DDL or DML was executed during Phase 21.

## Actual schema

| Table | Key and significant columns | Relationships / rules |
|---|---|---|
| Users | UserID int identity PK; Username nvarchar(100); FullName nvarchar(200); Role nvarchar(50); Password nvarchar(255); PasswordHash nvarchar(255); IsActive bit; ArchivedAt datetime2 nullable | Unique username; legacy Password must be empty by CK_Users_NoPlaintext; new signup is Student; no password/hash in list models |
| Books | BookID nvarchar(50) PK; Title nvarchar(500); Author nvarchar(250); Category nvarchar(100) nullable; Summary nvarchar(max) nullable; Quantity, AvailableQuantity, Likes, Views int; IsActive bit; ArchivedAt datetime2 nullable | Quantities >=0 and AvailableQuantity <= Quantity; Summary is the actual description field; active records drive catalog/borrowing |
| BorrowRecords | BorrowID int identity PK; BookID; StudentID; BorrowDate datetime; DueDate datetime; ReturnDate datetime nullable; Status nvarchar(50) | Foreign keys to Books and Users, NO ACTION; history retained after return/archive |
| BookLikes | LikeID int identity PK; BookID; StudentID | Foreign keys to Books/Users; unique (BookID,StudentID); removing a preference removes only that like |
| BookViews | ViewID int identity PK; BookID; StudentID | Foreign keys to Books/Users; one existing detail-view event per open, not a unique-user count |
| AppRevision | ID int PK, Revision bigint | Singleton ID=1; existing change triggers increment it |
| ActivityLog | ActivityID bigint identity PK; OccurredAt datetime2; Entity nvarchar(30); RecordID nvarchar(50); Action nvarchar(30); ActorID int nullable | Existing trigger audit, no credential values; ActorID reads SESSION_CONTEXT and may be null because the application does not currently set that context |

Users, Books, BorrowRecords, BookLikes and BookViews have existing write/audit triggers updating AppRevision/ActivityLog. Two further triggers prevent archiving a book/student with Borrowed/Overdue records. These triggers do not maintain inventory/like/view counters; repositories must update those transactionally. Audit ActorID attribution is a documented limitation, not a newly invented audit guarantee.

## Circulation invariants

An active loan has `ReturnDate IS NULL` and Status Borrowed/Overdue. Both entry points require an eligible active Student, an active book, available stock, a nonpast due date and no existing active same-student/same-book loan. Borrow inserts the historical record and decrements stock atomically. The student service retains the existing seven-day due-date rule; staff retain the chosen valid due date. There is **no implemented global maximum-loans policy** in the inspected application/schema; no new cap was invented.

Return uses BorrowID and the database's BookID/StudentID, validates the UI's expected BookID and changes exactly one active record. Return date/status and stock increment commit together. Repeated or mismatched returns cannot increment stock. Inventory editing locks the same book, counts active loans and derives `AvailableQuantity=Quantity-activeLoans`; quantity below active loans is refused. Existing zero-availability books display unavailable; existing zero-total records remain readable, while add/update retains the original positive-quantity validation.

Archive sets IsActive=0 and UTC ArchivedAt; restore sets IsActive=1 and clears ArchivedAt on the same row. Outstanding loans prevent archive. Neither action creates a duplicate or removes borrowing history. An archived account cannot authenticate. Existing archival SQL independently checks active Librarian/Admin and restricts student targets to Role Student. There is no permanent book/student/loan deletion path. Unlike removes only a student's BookLikes preference in the same transaction as its counter change.

## Statistic definitions

| Display / model | Actual meaning |
|---|---|
| Staff total books | Sum of Quantity for active titles: physical copies, not title count |
| Staff available | Sum of AvailableQuantity for active titles |
| Outstanding / overdue | Active loan count; overdue is DueDate before today's date, due today is not overdue |
| Registered/active accounts | All active Users, including supported staff roles; not a student-only count |
| Staff due soon | Today through seven days ahead (SQL range ending before day eight) |
| Low stock | Active titles with AvailableQuantity <=1 |
| Inventory summary | Active title count, active total copies, Quantity-AvailableQuantity copies on loan, inactive title count |
| Student borrowed / next return | Only signed-in student's active loans; next by earliest due date then BorrowID |
| Student due soon | Existing today-through-two-days window; overdue is before today |
| Student liked / recently liked | Only that student's likes joined to active books; recent LikeID order |
| Most liked / viewed | Active Books.Likes / Views counters; view count is event count |
| Most borrowed | Historical borrowing record count for each active book, including returned records |
| Ranking ties | Value descending, Title ascending, BookID ascending; overview and full rankings now agree |
| Recent transactions | Latest 20 borrow/return events derived from BorrowDate/ReturnDate; title/student joins preserve historical identity |

Dashboard queries are read-only statements, not a single serializable snapshot across the whole workspace. Re-entry/committed notifications refresh displayed values; no continuous cross-instance push is claimed.

## Inspection results

All seven aggregate integrity checks returned zero: invalid quantities, inventory versus active-loan mismatches, like-counter mismatches, view-counter mismatches, inconsistent loan status/dates, duplicate active same-title loans, and active loans for inactive/ineligible records. Aggregate credential-format checks found no nonempty legacy Password or non-PBKDF2-format account. This is an audit result for the inspected instant, not a repair script or a guarantee about future external SQL writes.

## Existing installation

Back up the database using the DBA's approved SQL backup process. Keep existing tables/data unchanged. Configure `LMS_CONNECTION_STRING` for the process launching the app; unset/blank uses the original integrated-security development fallback. Validate SQL permissions, server certificate, Windows account, database reachability and restore procedure on the deployment machine. App users do not need table creation/deletion privileges. Database administrators retain schema/backup duties.

## New empty installation

1. Create a new database with the inspected collation under the intended SQL Server and Windows identity.
2. Inspect and execute `Database/CreateEmptySchema.sql` against **that empty database only**, using sqlcmd/SSMS. It refuses any existing user table, wraps DDL in a transaction and seeds only AppRevision ID=1, Revision=0.
3. Point the app to this database. Use normal student signup to create Student accounts. Have the authorized administrator provision the initial staff role through an approved process; the package contains no default credentials or private records.
4. Perform the role-based UAT checklist and take a verified backup.

This script copies existing table/constraint/index/trigger definitions. It is not a migration for a live database. A failed setup leaves the new database for inspection; no automatic drop/reset occurs. A complete clean-machine installation has not been tested.

## Isolated integration tests

`Prepare-IsolatedDatabase.ps1` in the Tests project creates only a **new** name matching `LibraryDB_Phase21_Test_YYYYMMDD_NN`, applies the inspected empty schema and writes database extended property `LMS_Phase21_Isolated_Test=20261108`. The test fixture verifies name and marker before changing its process connection. Never mark a production database for testing. The executed database was `LibraryDB_Phase21_Test_20261108_01`; it contains synthetic fixtures only and was not dropped. Tests intentionally keep their own historical records. Temporary failure triggers are scoped to a generated book and removed in `finally`.
