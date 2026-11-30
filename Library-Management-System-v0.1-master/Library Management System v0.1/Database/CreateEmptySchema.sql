-- Empty schema derived from the inspected LibraryDB catalog on 2026-11-08.
-- Run only in a newly created empty database. No accounts or private records are included.
SET XACT_ABORT ON;
IF EXISTS(SELECT 1 FROM sys.tables WHERE is_ms_shipped=0)
    THROW 51020, 'Schema setup requires an empty database. Existing data was not changed.', 1;
BEGIN TRY
BEGIN TRANSACTION;
CREATE TABLE dbo.[ActivityLog] (
    [ActivityID] bigint IDENTITY(1,1) NOT NULL,
    [OccurredAt] datetime2(7) NOT NULL DEFAULT (sysutcdatetime()),
    [Entity] nvarchar(30) NOT NULL,
    [RecordID] nvarchar(50) NOT NULL,
    [Action] nvarchar(30) NOT NULL,
    [ActorID] int NULL
);
CREATE TABLE dbo.[AppRevision] (
    [ID] int NOT NULL,
    [Revision] bigint NOT NULL
);
CREATE TABLE dbo.[BookLikes] (
    [LikeID] int IDENTITY(1,1) NOT NULL,
    [BookID] nvarchar(50) NOT NULL,
    [StudentID] int NOT NULL
);
CREATE TABLE dbo.[Books] (
    [BookID] nvarchar(50) NOT NULL,
    [Title] nvarchar(500) NOT NULL,
    [Author] nvarchar(250) NOT NULL,
    [Category] nvarchar(100) NULL,
    [Summary] nvarchar(max) NULL,
    [Quantity] int NOT NULL DEFAULT ((0)),
    [AvailableQuantity] int NOT NULL DEFAULT ((0)),
    [Likes] int NOT NULL DEFAULT ((0)),
    [Views] int NOT NULL DEFAULT ((0)),
    [IsActive] bit NOT NULL DEFAULT ((1)),
    [ArchivedAt] datetime2(7) NULL
);
CREATE TABLE dbo.[BookViews] (
    [ViewID] int IDENTITY(1,1) NOT NULL,
    [BookID] nvarchar(50) NOT NULL,
    [StudentID] int NOT NULL
);
CREATE TABLE dbo.[BorrowRecords] (
    [BorrowID] int IDENTITY(1,1) NOT NULL,
    [BookID] nvarchar(50) NOT NULL,
    [StudentID] int NOT NULL,
    [BorrowDate] datetime NOT NULL DEFAULT (getdate()),
    [DueDate] datetime NOT NULL,
    [ReturnDate] datetime NULL,
    [Status] nvarchar(50) NOT NULL DEFAULT (N'Borrowed')
);
CREATE TABLE dbo.[Users] (
    [UserID] int IDENTITY(1,1) NOT NULL,
    [Username] nvarchar(100) NOT NULL,
    [Password] nvarchar(255) NOT NULL,
    [FullName] nvarchar(200) NOT NULL,
    [Role] nvarchar(50) NOT NULL DEFAULT (N'Student'),
    [PasswordHash] nvarchar(255) NOT NULL,
    [IsActive] bit NOT NULL DEFAULT ((1)),
    [ArchivedAt] datetime2(7) NULL
);
ALTER TABLE dbo.[Users] ADD CONSTRAINT [PK__Users__1788CCACABFE42C8] PRIMARY KEY CLUSTERED ([UserID] ASC);
CREATE UNIQUE NONCLUSTERED INDEX [UQ__Users__536C85E4E3685935] ON dbo.[Users] ([Username] ASC);
ALTER TABLE dbo.[Books] ADD CONSTRAINT [PK__Books__3DE0C227D9B669F6] PRIMARY KEY CLUSTERED ([BookID] ASC);
ALTER TABLE dbo.[BorrowRecords] ADD CONSTRAINT [PK__BorrowRe__4295F85F0FF977F5] PRIMARY KEY CLUSTERED ([BorrowID] ASC);
ALTER TABLE dbo.[BookLikes] ADD CONSTRAINT [PK__BookLike__A2922CF45F9EA69B] PRIMARY KEY CLUSTERED ([LikeID] ASC);
CREATE UNIQUE NONCLUSTERED INDEX [UQ_BookLikes_Book_Student] ON dbo.[BookLikes] ([BookID] ASC,[StudentID] ASC);
ALTER TABLE dbo.[BookViews] ADD CONSTRAINT [PK__BookView__1E371C1629C9F8BE] PRIMARY KEY CLUSTERED ([ViewID] ASC);
ALTER TABLE dbo.[AppRevision] ADD CONSTRAINT [PK__AppRevis__3214EC2759CBB5FE] PRIMARY KEY CLUSTERED ([ID] ASC);
ALTER TABLE dbo.[ActivityLog] ADD CONSTRAINT [PK__Activity__45F4A7F1F8E74EAC] PRIMARY KEY CLUSTERED ([ActivityID] ASC);
ALTER TABLE dbo.[Books] ADD CONSTRAINT [CK_Books_Quantities] CHECK ([Quantity]>=(0) AND [AvailableQuantity]>=(0) AND [AvailableQuantity]<=[Quantity]);
ALTER TABLE dbo.[AppRevision] ADD CONSTRAINT [CK__AppRevision__ID__71D1E811] CHECK ([ID]=(1));
ALTER TABLE dbo.[Users] ADD CONSTRAINT [CK_Users_NoPlaintext] CHECK ([Password]=N'');
ALTER TABLE dbo.[BorrowRecords] ADD CONSTRAINT [FK__BorrowRec__BookI__5629CD9C] FOREIGN KEY ([BookID]) REFERENCES dbo.[Books]([BookID]);
ALTER TABLE dbo.[BorrowRecords] ADD CONSTRAINT [FK__BorrowRec__Stude__571DF1D5] FOREIGN KEY ([StudentID]) REFERENCES dbo.[Users]([UserID]);
ALTER TABLE dbo.[BookLikes] ADD CONSTRAINT [FK__BookLikes__BookI__5CD6CB2B] FOREIGN KEY ([BookID]) REFERENCES dbo.[Books]([BookID]);
ALTER TABLE dbo.[BookLikes] ADD CONSTRAINT [FK__BookLikes__Stude__5DCAEF64] FOREIGN KEY ([StudentID]) REFERENCES dbo.[Users]([UserID]);
ALTER TABLE dbo.[BookViews] ADD CONSTRAINT [FK__BookViews__BookI__60A75C0F] FOREIGN KEY ([BookID]) REFERENCES dbo.[Books]([BookID]);
ALTER TABLE dbo.[BookViews] ADD CONSTRAINT [FK__BookViews__Stude__619B8048] FOREIGN KEY ([StudentID]) REFERENCES dbo.[Users]([UserID]);
INSERT dbo.AppRevision(ID,Revision) VALUES(1,0);
EXEC(N'CREATE   TRIGGER dbo.TR_Users_Activity ON dbo.Users AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS(SELECT 1 FROM inserted) AND NOT EXISTS(SELECT 1 FROM deleted) RETURN;
    UPDATE dbo.AppRevision SET Revision=Revision+1 WHERE ID=1;
    INSERT dbo.ActivityLog(Entity,RecordID,Action,ActorID)
    SELECT N''Users'',CONVERT(nvarchar(50),i.UserID),CASE WHEN d.UserID IS NULL THEN ''Created'' WHEN i.IsActive=0 AND d.IsActive=1 THEN ''Archived'' WHEN i.IsActive=1 AND d.IsActive=0 THEN ''Restored'' ELSE ''Updated'' END,TRY_CONVERT(int,SESSION_CONTEXT(N''ActorID''))
    FROM inserted i LEFT JOIN deleted d ON i.UserID=d.UserID;
END;');
EXEC(N'CREATE   TRIGGER dbo.TR_Books_Activity ON dbo.Books AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS(SELECT 1 FROM inserted) AND NOT EXISTS(SELECT 1 FROM deleted) RETURN;
    UPDATE dbo.AppRevision SET Revision=Revision+1 WHERE ID=1;
    INSERT dbo.ActivityLog(Entity,RecordID,Action,ActorID)
    SELECT N''Books'',CONVERT(nvarchar(50),i.BookID),CASE WHEN d.BookID IS NULL THEN ''Created'' WHEN i.IsActive=0 AND d.IsActive=1 THEN ''Archived'' WHEN i.IsActive=1 AND d.IsActive=0 THEN ''Restored'' ELSE ''Updated'' END,TRY_CONVERT(int,SESSION_CONTEXT(N''ActorID''))
    FROM inserted i LEFT JOIN deleted d ON i.BookID=d.BookID;
END;');
EXEC(N'CREATE   TRIGGER dbo.TR_BorrowRecords_Activity ON dbo.BorrowRecords AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS(SELECT 1 FROM inserted) AND NOT EXISTS(SELECT 1 FROM deleted) RETURN;
    UPDATE dbo.AppRevision SET Revision=Revision+1 WHERE ID=1;
    INSERT dbo.ActivityLog(Entity,RecordID,Action,ActorID)
    SELECT N''BorrowRecords'',CONVERT(nvarchar(50),i.BorrowID),CASE WHEN d.BorrowID IS NULL THEN ''Borrowed'' WHEN i.Status=''Returned'' AND d.Status<>''Returned'' THEN ''Returned'' ELSE ''Updated'' END,TRY_CONVERT(int,SESSION_CONTEXT(N''ActorID''))
    FROM inserted i LEFT JOIN deleted d ON i.BorrowID=d.BorrowID;
END;');
EXEC(N'CREATE   TRIGGER dbo.TR_BookLikes_Activity ON dbo.BookLikes AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS(SELECT 1 FROM inserted) AND NOT EXISTS(SELECT 1 FROM deleted) RETURN;
    UPDATE dbo.AppRevision SET Revision=Revision+1 WHERE ID=1;
    INSERT dbo.ActivityLog(Entity,RecordID,Action,ActorID)
    SELECT N''BookLikes'',CONVERT(nvarchar(50),i.LikeID),''Liked'',TRY_CONVERT(int,SESSION_CONTEXT(N''ActorID''))
    FROM inserted i LEFT JOIN deleted d ON i.LikeID=d.LikeID;
END;');
EXEC(N'CREATE   TRIGGER dbo.TR_BookViews_Activity ON dbo.BookViews AFTER INSERT, UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS(SELECT 1 FROM inserted) AND NOT EXISTS(SELECT 1 FROM deleted) RETURN;
    UPDATE dbo.AppRevision SET Revision=Revision+1 WHERE ID=1;
    INSERT dbo.ActivityLog(Entity,RecordID,Action,ActorID)
    SELECT N''BookViews'',CONVERT(nvarchar(50),i.ViewID),''Viewed'',TRY_CONVERT(int,SESSION_CONTEXT(N''ActorID''))
    FROM inserted i LEFT JOIN deleted d ON i.ViewID=d.ViewID;
END;');
EXEC(N'CREATE   TRIGGER dbo.TR_Users_ArchiveGuard ON dbo.Users AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS(SELECT 1 FROM inserted i JOIN deleted d ON i.UserID=d.UserID
        JOIN dbo.BorrowRecords br WITH(UPDLOCK,HOLDLOCK) ON br.StudentID=i.UserID
        WHERE i.IsActive=0 AND d.IsActive=1 AND br.Status IN(''Borrowed'',''Overdue''))
        THROW 51000, ''Return all borrowed books before archiving this student.'',1;
END;');
EXEC(N'CREATE   TRIGGER dbo.TR_Books_ArchiveGuard ON dbo.Books AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS(SELECT 1 FROM inserted i JOIN deleted d ON i.BookID=d.BookID
        JOIN dbo.BorrowRecords br WITH(UPDLOCK,HOLDLOCK) ON br.BookID=i.BookID
        WHERE i.IsActive=0 AND d.IsActive=1 AND br.Status IN(''Borrowed'',''Overdue''))
        THROW 51000, ''Return all copies before archiving this book.'',1;
END;');
COMMIT TRANSACTION;
END TRY
BEGIN CATCH
IF @@TRANCOUNT>0 ROLLBACK TRANSACTION;
THROW;
END CATCH;
