using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Presenters;

public sealed class ReceiptPresenter(IReceiptView view, IReceiptService receipts)
{
    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        try
        {
            var previousSelection = view.SelectedBorrowId;
            var records = await receipts.GetBorrowingRecordsAsync(cancellationToken);
            view.BindBorrowRecords(records, previousSelection);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            throw new InvalidOperationException("Load Borrow Records failed.", exception);
        }
    }

    public async Task<ReceiptRecordViewModel?> GetReceiptAsync(int borrowId, CancellationToken cancellationToken)
    {
        try { return await receipts.GetReceiptAsync(borrowId, cancellationToken); }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            throw new InvalidOperationException("Load Selected Receipt failed.", exception);
        }
    }
}
