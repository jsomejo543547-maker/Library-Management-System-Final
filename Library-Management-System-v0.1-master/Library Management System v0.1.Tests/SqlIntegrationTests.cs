using System.Security.Cryptography;
using Library_Management_System_v0._1.Data;
using Library_Management_System_v0._1.Domain;
using Library_Management_System_v0._1.Repositories;
using Library_Management_System_v0._1.Security;
using Library_Management_System_v0._1.Services;
using Microsoft.Data.SqlClient;
using Xunit;

namespace Library_Management_System_v0._1.Tests;

[CollectionDefinition("Isolated SQL", DisableParallelization = true)]
public sealed class SqlCollection : ICollectionFixture<SqlFixture>;

public sealed class SqlFixture : IAsyncLifetime
{
    private string? previousConnection;
    private readonly string password = Convert.ToBase64String(RandomNumberGenerator.GetBytes(24));
    private string hash = "";
    internal bool Enabled;
    internal SqlUser Staff = null!, Admin = null!, Student = null!, OtherStudent = null!;
    internal sealed record SqlUser(int Id, string Username, string Role);

    public async ValueTask InitializeAsync()
    {
        string? configured = Environment.GetEnvironmentVariable("LMS_TEST_CONNECTION_STRING");
        if (string.IsNullOrWhiteSpace(configured)) return;
        var settings = new SqlConnectionStringBuilder(configured);
        if (!settings.InitialCatalog.StartsWith("LibraryDB_Phase21_Test_",StringComparison.Ordinal))
            throw new InvalidOperationException("Integration tests require an explicitly named, isolated Phase 21 database.");
        await using var connection = new SqlConnection(configured); await connection.OpenAsync();
        await using var marker = new SqlCommand("SELECT CONVERT(nvarchar(50),value) FROM sys.extended_properties WHERE class=0 AND name=N'LMS_Phase21_Isolated_Test'",connection);
        if (!Equals(await marker.ExecuteScalarAsync(),"20261108"))
            throw new InvalidOperationException("The database does not have the required isolated-test marker.");
        previousConnection = Environment.GetEnvironmentVariable(DatabaseConnection.ConnectionEnvironmentVariable);
        Environment.SetEnvironmentVariable(DatabaseConnection.ConnectionEnvironmentVariable,configured);
        Enabled=true; hash=await PasswordSecurity.HashAsync(password,TestContext.Current.CancellationToken);
        Staff=await NewUser("Librarian"); Admin=await NewUser("Admin"); Student=await NewUser("Student"); OtherStudent=await NewUser("Student");
    }

    public ValueTask DisposeAsync()
    {
        if(Enabled)Environment.SetEnvironmentVariable(DatabaseConnection.ConnectionEnvironmentVariable,previousConnection);
        return ValueTask.CompletedTask;
    }
    internal void Require() { if(!Enabled)Assert.Skip("Set LMS_TEST_CONNECTION_STRING to a tagged, isolated Phase 21 database to run SQL integration tests."); }
    internal async Task<SqlUser> NewUser(string role="Student",bool active=true)
    {
        string username="P21_"+Guid.NewGuid().ToString("N");
        int id=Convert.ToInt32(await Scalar("INSERT Users(Username,Password,PasswordHash,FullName,Role,IsActive) VALUES(@U,N'',@H,N'QA test account',@R,@A); SELECT CONVERT(int,SCOPE_IDENTITY());",("@U",username),("@H",hash),("@R",role),("@A",active)));
        return new(id,username,role);
    }
    internal async Task<IAuthorizationService> Login(SqlUser user)
    {
        var session=new UserSession();var repository=new SqlAccountRepository();
        var result=await new AuthenticationService(repository,session).AuthenticateAsync(user.Username,password,TestContext.Current.CancellationToken);
        Assert.True(result.Succeeded);
        return new AuthorizationService(session,repository);
    }
    internal Task<AuthenticationResult> Attempt(SqlUser user)=>new AuthenticationService(new SqlAccountRepository(),new UserSession()).AuthenticateAsync(user.Username,password,TestContext.Current.CancellationToken);
    internal async Task<string> NewBook(int quantity=2,string? id=null)
    {
        id??="P21_"+Guid.NewGuid().ToString("N");
        await new SqlBookManagementRepository().AddAsync(Details(id,quantity),TestContext.Current.CancellationToken);return id;
    }
    internal static Book Details(string id,int quantity)=>new(){BookID=id,Title="QA library title",Author="QA author",Category="Quality assurance",Summary="",Quantity=quantity,AvailableQuantity=quantity};
    internal async Task<object?> Scalar(string sql,params (string Name,object Value)[] parameters)
    {
        await using var connection=DatabaseConnection.GetConnection();await connection.OpenAsync();await using var command=new SqlCommand(sql,connection);
        foreach(var item in parameters)command.Parameters.AddWithValue(item.Name,item.Value);
        return await command.ExecuteScalarAsync();
    }
    internal async Task Execute(string sql,params (string Name,object Value)[] parameters)=>_ = await Scalar(sql,parameters);
    internal async Task<int> Number(string sql,params (string Name,object Value)[] parameters)=>Convert.ToInt32(await Scalar(sql,parameters));
    internal Task<int> Stock(string book)=>Number("SELECT AvailableQuantity FROM Books WHERE BookID=@B",("@B",book));
    internal Task<int> Loan(string book)=>Number("SELECT TOP(1) BorrowID FROM BorrowRecords WHERE BookID=@B ORDER BY BorrowID DESC",("@B",book));
    internal async Task<string> RejectBookUpdates(string book)
    {
        string name="TR_Phase21_Failure_"+Guid.NewGuid().ToString("N");
        await Execute($"CREATE TRIGGER dbo.[{name}] ON dbo.Books AFTER UPDATE AS IF EXISTS(SELECT 1 FROM inserted WHERE BookID=N'{book.Replace("'","''")}') THROW 51090,'Injected isolated-test failure.',1;");
        return name;
    }
    internal Task RemoveFailure(string trigger)=>Execute($"DROP TRIGGER dbo.[{trigger}]");
}

[Collection("Isolated SQL")]
public sealed class SqlIntegrationTests(SqlFixture db)
{
    [Fact]
    public async Task Borrow_due_date_receipt_and_return_preserve_exact_record_identity_and_history()
    {
        db.Require();var staff=await db.Login(db.Staff);var student=await db.Login(db.Student);
        string book=await db.NewBook(),other=await db.NewBook(3);
        var borrowing=new BorrowingService(new SqlBorrowingRepository(),staff);var returns=new ReturnBooksService(new SqlReturnBooksRepository(),staff);
        Assert.Equal(BorrowingOutcome.Success,await borrowing.BorrowAsync(db.Student.Id,book,DateTime.Today.AddDays(7),TestContext.Current.CancellationToken));
        Assert.Equal(1,await db.Stock(book));int loan=await db.Loan(book);
        Assert.Equal(BorrowingOutcome.AlreadyBorrowed,await borrowing.BorrowAsync(db.Student.Id,book,DateTime.Today.AddDays(7),TestContext.Current.CancellationToken));
        var receipts=new ReceiptService(new SqlReceiptRepository(),staff);var receipt=await receipts.GetReceiptAsync(loan,TestContext.Current.CancellationToken);
        Assert.NotNull(receipt);Assert.Equal(book,receipt.BookID);Assert.Equal(loan,receipt.BorrowID);
        var ownLoans=new MyBorrowedBooksService(new SqlMyBorrowedBooksRepository(),student);
        Assert.Contains(await ownLoans.GetActiveBorrowingsAsync(db.Student.Id,TestContext.Current.CancellationToken),r=>r.BookID==book);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(()=>ownLoans.GetActiveBorrowingsAsync(db.OtherStudent.Id,TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<BusinessRuleException>(()=>returns.ReturnAsync(loan,other,TestContext.Current.CancellationToken));
        Assert.Equal(1,await db.Stock(book));Assert.Equal(3,await db.Stock(other));
        Assert.True(await returns.UpdateDueDateAsync(loan,DateTime.Today.AddDays(3),TestContext.Current.CancellationToken));
        Assert.Equal(DateTime.Today.AddDays(3),Convert.ToDateTime(await db.Scalar("SELECT DueDate FROM BorrowRecords WHERE BorrowID=@ID",("@ID",loan))));
        await returns.ReturnAsync(loan,book,TestContext.Current.CancellationToken);Assert.Equal(2,await db.Stock(book));
        await Assert.ThrowsAsync<BusinessRuleException>(()=>returns.ReturnAsync(loan,book,TestContext.Current.CancellationToken));Assert.Equal(2,await db.Stock(book));
        Assert.Equal(1,await db.Number("SELECT COUNT(*) FROM BorrowRecords WHERE BorrowID=@ID AND ReturnDate IS NOT NULL AND Status='Returned'",("@ID",loan)));
        Assert.Equal("Returned",(await receipts.GetReceiptAsync(loan,TestContext.Current.CancellationToken))!.Status);
    }

    [Fact]
    public async Task Concurrent_last_copy_and_duplicate_return_are_serialized_without_negative_inventory()
    {
        db.Require();var staff=await db.Login(db.Staff);string book=await db.NewBook(1);
        var service=new BorrowingService(new SqlBorrowingRepository(),staff);
        var result=await Task.WhenAll(service.BorrowAsync(db.Student.Id,book,DateTime.Today.AddDays(7),TestContext.Current.CancellationToken),service.BorrowAsync(db.OtherStudent.Id,book,DateTime.Today.AddDays(7),TestContext.Current.CancellationToken));
        Assert.Single(result,r=>r==BorrowingOutcome.Success);Assert.Single(result,r=>r==BorrowingOutcome.BookUnavailable);Assert.Equal(0,await db.Stock(book));
        int loan=await db.Loan(book);var returns=new ReturnBooksService(new SqlReturnBooksRepository(),staff);
        async Task<bool> TryReturn(){try{await returns.ReturnAsync(loan,book,TestContext.Current.CancellationToken);return true;}catch(BusinessRuleException){return false;}}
        var returned=await Task.WhenAll(TryReturn(),TryReturn());Assert.Single(returned,v=>v);Assert.Equal(1,await db.Stock(book));
    }

    [Fact]
    public async Task Inventory_updates_and_concurrent_borrowing_recalculate_available_copies_under_the_same_lock()
    {
        db.Require();var access=await db.Login(db.Staff);var archive=new ArchiveService(new SqlArchiveRepository(),access);
        var books=new BookManagementService(new SqlBookManagementRepository(),archive,access);var borrowing=new BorrowingService(new SqlBorrowingRepository(),access);
        string book=await db.NewBook(2);
        Assert.Equal(BorrowingOutcome.Success,await borrowing.BorrowAsync(db.Student.Id,book,DateTime.Today.AddDays(7),TestContext.Current.CancellationToken));
        Assert.Equal(BorrowingOutcome.Success,await borrowing.BorrowAsync(db.OtherStudent.Id,book,DateTime.Today.AddDays(7),TestContext.Current.CancellationToken));
        var refused=await books.UpdateAsync(SqlFixture.Details(book,1),TestContext.Current.CancellationToken);Assert.Equal(BookUpdateOutcome.QuantityBelowBorrowedCopies,refused.Outcome);Assert.Equal(2,refused.BorrowedCopies);Assert.Equal(0,await db.Stock(book));
        string concurrent=await db.NewBook(1);
        Task borrowed=borrowing.BorrowAsync(db.Student.Id,concurrent,DateTime.Today.AddDays(7),TestContext.Current.CancellationToken);Task edited=books.UpdateAsync(SqlFixture.Details(concurrent,4),TestContext.Current.CancellationToken);await Task.WhenAll(borrowed,edited);
        Assert.Equal(4,await db.Number("SELECT Quantity FROM Books WHERE BookID=@B",("@B",concurrent)));Assert.Equal(3,await db.Stock(concurrent));
    }

    [Fact]
    public async Task Injected_failures_roll_back_borrow_and_return_as_complete_operations()
    {
        db.Require();var access=await db.Login(db.Staff);var borrowing=new BorrowingService(new SqlBorrowingRepository(),access);var returns=new ReturnBooksService(new SqlReturnBooksRepository(),access);
        string book=await db.NewBook(1);string trigger=await db.RejectBookUpdates(book);
        try
        {
            await Assert.ThrowsAsync<SqlException>(()=>borrowing.BorrowAsync(db.Student.Id,book,DateTime.Today.AddDays(7),TestContext.Current.CancellationToken));
            Assert.Equal(0,await db.Number("SELECT COUNT(*) FROM BorrowRecords WHERE BookID=@B",("@B",book)));Assert.Equal(1,await db.Stock(book));
        }
        finally{await db.RemoveFailure(trigger);}
        Assert.Equal(BorrowingOutcome.Success,await borrowing.BorrowAsync(db.Student.Id,book,DateTime.Today.AddDays(7),TestContext.Current.CancellationToken));int loan=await db.Loan(book);trigger=await db.RejectBookUpdates(book);
        try
        {
            await Assert.ThrowsAsync<SqlException>(()=>returns.ReturnAsync(loan,book,TestContext.Current.CancellationToken));
            Assert.Equal(0,await db.Stock(book));Assert.Equal(1,await db.Number("SELECT COUNT(*) FROM BorrowRecords WHERE BorrowID=@ID AND ReturnDate IS NULL AND Status='Borrowed'",("@ID",loan)));
        }
        finally{await db.RemoveFailure(trigger);}
        await returns.ReturnAsync(loan,book,TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Likes_unlikes_and_view_counts_are_atomic_repeatable_and_safe_under_concurrency()
    {
        db.Require();var student=await db.Login(db.Student);var catalog=new StudentCatalogService(new SqlStudentCatalogRepository(),student);string book=await db.NewBook();
        var likes=await Task.WhenAll(Enumerable.Range(0,6).Select(_=>catalog.LikeAsync(db.Student.Id,book,TestContext.Current.CancellationToken)));Assert.Single(likes,v=>v);
        Assert.Equal(1,await db.Number("SELECT Likes FROM Books WHERE BookID=@B",("@B",book)));Assert.Equal(1,await db.Number("SELECT COUNT(*) FROM BookLikes WHERE BookID=@B",("@B",book)));
        Assert.True(await catalog.UnlikeAsync(db.Student.Id,book,TestContext.Current.CancellationToken));Assert.False(await catalog.UnlikeAsync(db.Student.Id,book,TestContext.Current.CancellationToken));
        await Task.WhenAll(Enumerable.Range(0,6).Select(_=>catalog.RecordViewAsync(db.Student.Id,book,TestContext.Current.CancellationToken)));
        Assert.Equal(6,await db.Number("SELECT Views FROM Books WHERE BookID=@B",("@B",book)));Assert.Equal(6,await db.Number("SELECT COUNT(*) FROM BookViews WHERE BookID=@B",("@B",book)));
        string fail=await db.NewBook();string trigger=await db.RejectBookUpdates(fail);
        try
        {
            await Assert.ThrowsAsync<SqlException>(()=>catalog.LikeAsync(db.Student.Id,fail,TestContext.Current.CancellationToken));
            await Assert.ThrowsAsync<SqlException>(()=>catalog.RecordViewAsync(db.Student.Id,fail,TestContext.Current.CancellationToken));
            Assert.Equal(0,await db.Number("SELECT COUNT(*) FROM BookLikes WHERE BookID=@B",("@B",fail)));Assert.Equal(0,await db.Number("SELECT COUNT(*) FROM BookViews WHERE BookID=@B",("@B",fail)));
        }
        finally{await db.RemoveFailure(trigger);}
    }

    [Fact]
    public async Task Admin_and_librarian_archive_restore_preserve_book_and_student_history()
    {
        db.Require();var staff=await db.Login(db.Staff);var admin=await db.Login(db.Admin);var user=await db.NewUser();
        var archive=new ArchiveService(new SqlArchiveRepository(),staff);string book=await db.NewBook(1);
        var borrowing=new BorrowingService(new SqlBorrowingRepository(),staff);await borrowing.BorrowAsync(user.Id,book,DateTime.Today.AddDays(7),TestContext.Current.CancellationToken);
        await Assert.ThrowsAsync<ArchiveOperationException>(()=>archive.SetActiveAsync(db.Staff.Id,ArchiveEntity.Book,book,false,TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<ArchiveOperationException>(()=>archive.SetActiveAsync(db.Staff.Id,ArchiveEntity.Student,user.Id,false,TestContext.Current.CancellationToken));
        await new ReturnBooksService(new SqlReturnBooksRepository(),staff).ReturnAsync(await db.Loan(book),book,TestContext.Current.CancellationToken);
        await archive.SetActiveAsync(db.Staff.Id,ArchiveEntity.Book,book,false,TestContext.Current.CancellationToken);
        Assert.Null(await new SqlStudentCatalogRepository().FindActiveBookByIdAsync(book,TestContext.Current.CancellationToken));
        Assert.Equal(1,await db.Number("SELECT COUNT(*) FROM BorrowRecords WHERE BookID=@B",("@B",book)));
        await new ArchiveService(new SqlArchiveRepository(),admin).SetActiveAsync(db.Admin.Id,ArchiveEntity.Book,book,true,TestContext.Current.CancellationToken);
        Assert.Equal(1,await db.Stock(book));Assert.Equal(1,await db.Number("SELECT COUNT(*) FROM Books WHERE BookID=@B",("@B",book)));
        await archive.SetActiveAsync(db.Staff.Id,ArchiveEntity.Student,user.Id,false,TestContext.Current.CancellationToken);Assert.False((await db.Attempt(user)).Succeeded);
        await archive.SetActiveAsync(db.Staff.Id,ArchiveEntity.Student,user.Id,true,TestContext.Current.CancellationToken);Assert.True((await db.Attempt(user)).Succeeded);
    }

    [Fact]
    public async Task Role_revocation_student_access_and_forged_archive_actor_are_rejected()
    {
        db.Require();var student=await db.Login(db.Student);string book=await db.NewBook();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(()=>new BorrowingService(new SqlBorrowingRepository(),student).BorrowAsync(db.Student.Id,book,DateTime.Today.AddDays(7),TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(()=>new ReceiptService(new SqlReceiptRepository(),student).GetBorrowingRecordsAsync(TestContext.Current.CancellationToken));
        var staff=await db.Login(db.Staff);await Assert.ThrowsAsync<UnauthorizedAccessException>(()=>new ArchiveService(new SqlArchiveRepository(),staff).SetActiveAsync(db.Admin.Id,ArchiveEntity.Book,book,false,TestContext.Current.CancellationToken));
        var revocable=await db.NewUser("Librarian");var access=await db.Login(revocable);await db.Execute("UPDATE Users SET IsActive=0 WHERE UserID=@ID",("@ID",revocable.Id));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(()=>new BookManagementService(new SqlBookManagementRepository(),new ArchiveService(new SqlArchiveRepository(),access),access).AddAsync(SqlFixture.Details("P21_"+Guid.NewGuid().ToString("N"),1),TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Signup_duplicate_races_and_parameterized_search_do_not_bypass_data_rules()
    {
        db.Require();var registration=new StudentRegistrationService(new SqlStudentRegistrationRepository());string username="P21_"+Guid.NewGuid().ToString("N");string input=Convert.ToBase64String(RandomNumberGenerator.GetBytes(24));
        var results=await Task.WhenAll(registration.RegisterAsync(new("QA new student",username,input),TestContext.Current.CancellationToken),registration.RegisterAsync(new("QA new student",username,input),TestContext.Current.CancellationToken));Assert.Single(results,v=>v);
        Assert.Equal(1,await db.Number("SELECT COUNT(*) FROM Users WHERE Username=@U AND Role='Student' AND Password=N'' AND PasswordHash LIKE 'PBKDF2-SHA256$%'",("@U",username)));
        var student=await db.Login(db.Student);var catalog=new StudentCatalogService(new SqlStudentCatalogRepository(),student);
        Assert.Empty(await catalog.SearchAsync(db.Student.Id,"' OR 1=1; --",null,TestContext.Current.CancellationToken));
        Assert.NotEmpty(await catalog.SearchAsync(db.Student.Id,"QA library",null,TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Statistics_follow_borrow_return_and_due_today_is_not_marked_overdue()
    {
        db.Require();var staff=await db.Login(db.Staff);string book=await db.NewBook(1);var dashboard=new LibrarianDashboardService(new SqlLibrarianDashboardRepository(),staff);
        var before=await dashboard.LoadAsync(TestContext.Current.CancellationToken);var borrowing=new BorrowingService(new SqlBorrowingRepository(),staff);await borrowing.BorrowAsync(db.Student.Id,book,DateTime.Today,TestContext.Current.CancellationToken);
        int loan=await db.Loan(book);var returns=new ReturnBooksService(new SqlReturnBooksRepository(),staff);await returns.UpdateOverdueStatusesAsync(TestContext.Current.CancellationToken);
        Assert.Equal("Borrowed",Convert.ToString(await db.Scalar("SELECT Status FROM BorrowRecords WHERE BorrowID=@ID",("@ID",loan))));
        var during=await dashboard.LoadAsync(TestContext.Current.CancellationToken);Assert.Equal(before.OutstandingLoans+1,during.OutstandingLoans);Assert.Equal(before.AvailableCopies-1,during.AvailableCopies);
        await returns.ReturnAsync(loan,book,TestContext.Current.CancellationToken);var after=await dashboard.LoadAsync(TestContext.Current.CancellationToken);Assert.Equal(before.OutstandingLoans,after.OutstandingLoans);Assert.Equal(before.AvailableCopies,after.AvailableCopies);
    }

    [Fact]
    public async Task Student_dashboard_is_scoped_to_the_student_and_rankings_match_the_staff_overview()
    {
        db.Require();var user=await db.NewUser();var staff=await db.Login(db.Staff);var student=await db.Login(user);
        string book=await db.NewBook(1);var catalog=new StudentCatalogService(new SqlStudentCatalogRepository(),student);
        await new BorrowingService(new SqlBorrowingRepository(),staff).BorrowAsync(user.Id,book,DateTime.Today.AddDays(2),TestContext.Current.CancellationToken);
        Assert.True(await catalog.LikeAsync(user.Id,book,TestContext.Current.CancellationToken));
        var home=await new StudentHomeDashboardService(new MyBorrowedBooksService(new SqlMyBorrowedBooksRepository(),student),new SqlStudentHomeLikesRepository(),student).LoadAsync(user.Id,DateTime.Today,TestContext.Current.CancellationToken);
        Assert.Equal(1,home.CurrentlyBorrowed);Assert.Equal(1,home.DueSoon);Assert.Equal(0,home.Overdue);Assert.Equal(1,home.LikedBooks);
        Assert.Equal(book,home.NextLoan!.BookID);Assert.All(home.RecentlyLiked,item=>Assert.Equal(book,item.BookID));
        var dashboard=await new SqlLibrarianDashboardRepository().GetSnapshotAsync(TestContext.Current.CancellationToken);
        var rankings=new SqlLeaderboardRepository();
        Assert.Equal(dashboard.MostLiked.Select(x=>(x.BookID,x.Value)),(await rankings.GetMostLikedAsync(TestContext.Current.CancellationToken)).Select(x=>(x.BookID,x.Value)));
        Assert.Equal(dashboard.MostBorrowed.Select(x=>(x.BookID,x.Value)),(await rankings.GetMostBorrowedAsync(TestContext.Current.CancellationToken)).Select(x=>(x.BookID,x.Value)));
        Assert.Equal(dashboard.MostViewed.Select(x=>(x.BookID,x.Value)),(await rankings.GetMostViewedAsync(TestContext.Current.CancellationToken)).Select(x=>(x.BookID,x.Value)));
    }

    [Fact]
    public async Task Connection_failure_is_recoverable_and_existing_schema_cannot_be_reapplied()
    {
        db.Require();using var stream=typeof(SqlIntegrationTests).Assembly.GetManifestResourceStream("DatabaseSchema.sql")!;using var reader=new StreamReader(stream);
        var error=await Assert.ThrowsAsync<SqlException>(()=>db.Execute(reader.ReadToEnd()));Assert.Equal(51020,error.Number);
        string? configured=Environment.GetEnvironmentVariable(DatabaseConnection.ConnectionEnvironmentVariable);
        try
        {
            Environment.SetEnvironmentVariable(DatabaseConnection.ConnectionEnvironmentVariable,"Server=127.0.0.1,1;Database=NotARealDatabase;Integrated Security=True;Connect Timeout=1;TrustServerCertificate=True");
            await Assert.ThrowsAsync<SqlException>(()=>new SqlReceiptRepository().GetBorrowingRecordsAsync(TestContext.Current.CancellationToken));
        }
        finally{Environment.SetEnvironmentVariable(DatabaseConnection.ConnectionEnvironmentVariable,configured);}
        Assert.True(await db.Number("SELECT COUNT(*) FROM Books")>0);
    }
}
