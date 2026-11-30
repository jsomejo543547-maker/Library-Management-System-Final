using Library_Management_System_v0._1.Domain;
using Library_Management_System_v0._1.Repositories;
using Library_Management_System_v0._1.Services;
using Xunit;

namespace Library_Management_System_v0._1.Tests;

public sealed class ReceiptServiceTests
{
    [Fact]
    public async Task GetBorrowingRecordsAsync_maps_receipt_fields_and_display_text()
    {
        var source = CreateReceipt();
        var service = new ReceiptService(new FakeReceiptRepository([source]),new TestAccess());

        var result = await service.GetBorrowingRecordsAsync(TestContext.Current.CancellationToken);

        var receipt = Assert.Single(result);
        Assert.Equal(source.BorrowID, receipt.BorrowID);
        Assert.Equal(source.BookID, receipt.BookID);
        Assert.Equal(source.StudentName, receipt.StudentName);
        Assert.Equal("BR-0042  ·  Clean Code — George Rosal", receipt.DisplayText);
    }

    [Fact]
    public async Task GetReceiptAsync_returns_null_when_record_does_not_exist()
    {
        var service = new ReceiptService(new FakeReceiptRepository([]),new TestAccess());

        var result = await service.GetReceiptAsync(999, TestContext.Current.CancellationToken);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetReceiptAsync_maps_details_for_the_requested_record()
    {
        var source = CreateReceipt();
        var repository = new FakeReceiptRepository([source]);
        var service = new ReceiptService(repository,new TestAccess());

        var result = await service.GetReceiptAsync(source.BorrowID, TestContext.Current.CancellationToken);

        Assert.NotNull(result);
        Assert.Equal(source.Title, result.Title);
        Assert.Equal(source.Status, result.Status);
        Assert.Equal(source.BorrowDate, result.BorrowDate);
        Assert.Equal(source.DueDate, result.DueDate);
        Assert.Equal(source.BorrowID, repository.LastRequestedId);
    }

    private static BorrowingReceipt CreateReceipt() => new()
    {
        BorrowID = 42,
        BookID = "MFI042",
        Title = "Clean Code",
        StudentName = "George Rosal",
        BorrowDate = new DateTime(2026, 10, 1),
        DueDate = new DateTime(2026, 10, 15),
        Status = "Borrowed"
    };

    private sealed class FakeReceiptRepository(IReadOnlyList<BorrowingReceipt> records) : IReceiptRepository
    {
        public int? LastRequestedId { get; private set; }

        public Task<IReadOnlyList<BorrowingReceipt>> GetBorrowingRecordsAsync(CancellationToken cancellationToken) =>
            Task.FromResult(records);

        public Task<BorrowingReceipt?> GetByBorrowIdAsync(int borrowId, CancellationToken cancellationToken)
        {
            LastRequestedId = borrowId;
            return Task.FromResult(records.FirstOrDefault(record => record.BorrowID == borrowId));
        }
    }
}
