using Library_Management_System_v0._1.Domain;
using Library_Management_System_v0._1.Repositories;
using Library_Management_System_v0._1.Services;
using Xunit;

namespace Library_Management_System_v0._1.Tests;

public sealed class BusinessBoundaryTests
{
    [Fact]
    public async Task Every_sensitive_service_entry_point_fails_closed_without_an_authorized_session()
    {
        var archive = RepositoryDouble<IArchiveService>.Create();
        var books = new BookManagementService(RepositoryDouble<IBookManagementRepository>.Create(),archive);
        var students = new StudentManagementService(RepositoryDouble<IStudentManagementRepository>.Create(),archive);
        var borrowing = new BorrowingService(RepositoryDouble<IBorrowingRepository>.Create());
        var returns = new ReturnBooksService(RepositoryDouble<IReturnBooksRepository>.Create());
        var receipts = new ReceiptService(RepositoryDouble<IReceiptRepository>.Create());
        var catalog = new StudentCatalogService(RepositoryDouble<IStudentCatalogRepository>.Create());
        var leaders = new LeaderboardService(RepositoryDouble<ILeaderboardRepository>.Create());
        CancellationToken t=TestContext.Current.CancellationToken;
        Func<Task>[] operations = [
            () => books.GetSummaryAsync(t), () => books.GetActiveBooksAsync("",t), () => books.GetArchivedBooksAsync(t),
            () => books.GenerateBookIdAsync(t), () => books.AddAsync(Book(),t), () => books.UpdateAsync(Book(),t), () => books.SetActiveAsync(37,"QATEST",false,t),
            () => students.FindStudentsAsync(true,"",t), () => students.AddAsync("user","Test","input",t),
            () => students.UpdateAsync(71,"user","Test",null,t), () => students.SetActiveAsync(37,71,false,t),
            () => borrowing.GetStudentsAsync(t), () => borrowing.GetBooksAsync(t), () => borrowing.BorrowAsync(71,"QATEST",DateTime.Today,t),
            () => returns.GetActiveLoansAsync(t), () => returns.UpdateOverdueStatusesAsync(t), () => returns.UpdateDueDateAsync(1,DateTime.Today,t), () => returns.ReturnAsync(1,"QATEST",t),
            () => receipts.GetBorrowingRecordsAsync(t), () => receipts.GetReceiptAsync(1,t),
            () => catalog.GetCategoriesAsync(t), () => catalog.SearchAsync(71,"",null,t), () => catalog.GetBookDetailsAsync("QATEST",t),
            () => catalog.LikeAsync(71,"QATEST",t), () => catalog.UnlikeAsync(71,"QATEST",t), () => catalog.RecordViewAsync(71,"QATEST",t), () => catalog.BorrowAsync(71,"QATEST",t),
            () => leaders.GetMostLikedAsync(t), () => leaders.GetMostViewedAsync(t), () => leaders.GetMostBorrowedAsync(t),
            () => new LibrarianDashboardService(RepositoryDouble<ILibrarianDashboardRepository>.Create()).LoadAsync(t),
            () => new MyBorrowedBooksService(RepositoryDouble<IMyBorrowedBooksRepository>.Create()).GetActiveBorrowingsAsync(71,t),
            () => new StudentHomeDashboardService(RepositoryDouble<IMyBorrowedBooksService>.Create(),RepositoryDouble<IStudentHomeLikesRepository>.Create()).LoadAsync(71,DateTime.Today,t),
            () => new ArchiveService(RepositoryDouble<IArchiveRepository>.Create()).SetActiveAsync(37,ArchiveEntity.Book,"QATEST",false,t)
        ];
        foreach (var operation in operations) await Assert.ThrowsAsync<UnauthorizedAccessException>(operation);
    }

    [Fact]
    public async Task Archive_actor_cannot_be_substituted_with_another_account()
    {
        var service = new ArchiveService(RepositoryDouble<IArchiveRepository>.Create(),new TestAccess());
        await Assert.ThrowsAsync<UnauthorizedAccessException>(()=>service.SetActiveAsync(99,ArchiveEntity.Book,"QATEST",false,TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<ArgumentException>(()=>service.SetActiveAsync(37,(ArchiveEntity)99,"QATEST",false,TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Missing_selections_and_past_due_dates_are_rejected_before_database_mutation()
    {
        var borrowing = new BorrowingService(RepositoryDouble<IBorrowingRepository>.Create(),new TestAccess());
        await Assert.ThrowsAsync<ArgumentException>(()=>borrowing.BorrowAsync(0,"QATEST",DateTime.Today,TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<ArgumentException>(()=>borrowing.BorrowAsync(71,"",DateTime.Today,TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<ArgumentException>(()=>borrowing.BorrowAsync(71,"QATEST",DateTime.Today.AddDays(-1),TestContext.Current.CancellationToken));
        var returns = new ReturnBooksService(RepositoryDouble<IReturnBooksRepository>.Create(),new TestAccess());
        await Assert.ThrowsAsync<ArgumentException>(()=>returns.ReturnAsync(0,"QATEST",TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<ArgumentException>(()=>returns.UpdateDueDateAsync(1,DateTime.Today.AddDays(-1),TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData(0)] [InlineData(-1)]
    public async Task Invalid_inventory_quantity_cannot_reach_the_repository(int quantity)
    {
        var service = new BookManagementService(RepositoryDouble<IBookManagementRepository>.Create(),RepositoryDouble<IArchiveService>.Create(),new TestAccess());
        await Assert.ThrowsAsync<ArgumentException>(()=>service.AddAsync(Book(quantity:quantity),TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Inventory_edit_uses_the_repository_atomic_operation()
    {
        var repository = RepositoryDouble<IBookManagementRepository>.Create((name,_)=> name==nameof(IBookManagementRepository.UpdateInventoryAsync)
            ? Task.FromResult((BookUpdateOutcome.Updated,2)) : throw new InvalidOperationException("A stale inventory read was attempted."));
        var result = await new BookManagementService(repository,RepositoryDouble<IArchiveService>.Create(),new TestAccess()).UpdateAsync(Book(),TestContext.Current.CancellationToken);
        Assert.Equal(BookUpdateOutcome.Updated,result.Outcome); Assert.Equal(2,result.BorrowedCopies);
    }

    [Fact]
    public async Task Book_ID_generation_uses_the_entire_numeric_suffix_and_checks_overflow()
    {
        string? latest="MFI1000";
        var repository=RepositoryDouble<IBookManagementRepository>.Create((_,_)=>Task.FromResult(latest));
        var service=new BookManagementService(repository,RepositoryDouble<IArchiveService>.Create(),new TestAccess());
        Assert.Equal("MFI1001",await service.GenerateBookIdAsync(TestContext.Current.CancellationToken));latest=null;Assert.Equal("MFI001",await service.GenerateBookIdAsync(TestContext.Current.CancellationToken));
        latest="MFI2147483647";await Assert.ThrowsAsync<BusinessRuleException>(()=>service.GenerateBookIdAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Required_fields_and_actual_schema_length_limits_are_enforced_in_services()
    {
        var registration=new StudentRegistrationService(RepositoryDouble<IStudentRegistrationRepository>.Create());
        await Assert.ThrowsAsync<ArgumentException>(()=>registration.RegisterAsync(new("Test",new string('u',101),"input"),TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<ArgumentException>(()=>registration.RegisterAsync(new(new string('N',201),"user","input"),TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<ArgumentException>(()=>registration.RegisterAsync(new("Test","user","   "),TestContext.Current.CancellationToken));
        var books=new BookManagementService(RepositoryDouble<IBookManagementRepository>.Create(),RepositoryDouble<IArchiveService>.Create(),new TestAccess());
        await Assert.ThrowsAsync<ArgumentException>(()=>books.AddAsync(Book(title:new string('T',501)),TestContext.Current.CancellationToken));
    }

    private static Book Book(int quantity=3,string title="Test title")=>new(){BookID="QATEST",Title=title,Author="Test author",Category="Test category",Quantity=quantity};
}
