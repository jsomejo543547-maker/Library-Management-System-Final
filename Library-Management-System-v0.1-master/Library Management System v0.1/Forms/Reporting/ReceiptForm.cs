using System.ComponentModel;

using Library_Management_System_v0._1.ViewModels;
using Library_Management_System_v0._1.Printing;

namespace Library_Management_System_v0._1.Forms.Reporting
{
    public partial class ReceiptForm : Form, IReceiptView
    {
        private readonly FormDataRefresh _updates;
        private ReceiptPresenter? _presenter;


        private int selectedBorrowID = 0;

        private readonly ReceiptPrintDocument printDocument = new ReceiptPrintDocument();

        public ReceiptForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
            {
                _updates = null!;
                return;
            }
            components ??= new System.ComponentModel.Container();
            components.Add(printDocument);
            receiptPaper.ClearReceipt();
            receiptPaper.Visible = false;
            receiptPlaceholder.Visible = true;
            btnPrint.Enabled = false;
            btnPreview.Enabled = false;
            _updates = new FormDataRefresh(this, LibraryData.Loans | LibraryData.Books | LibraryData.Students, async () => { await LoadBorrowRecords(); });
        }

        internal void AttachPresenter(ReceiptPresenter presenter) => _presenter = presenter;

        int? IReceiptView.SelectedBorrowId =>
            int.TryParse(Convert.ToString(cmbBorrowRecord.SelectedValue), out int borrowId) ? borrowId : null;

        void IReceiptView.BindBorrowRecords(IReadOnlyList<ReceiptRecordViewModel> records, int? previousSelection)
        {
            List<ReceiptRecordViewModel> recordList = records.ToList();
            cmbBorrowRecord.DataSource = null;
            cmbBorrowRecord.DisplayMember = nameof(ReceiptRecordViewModel.DisplayText);
            cmbBorrowRecord.ValueMember = nameof(ReceiptRecordViewModel.BorrowID);
            cmbBorrowRecord.DataSource = recordList;
            cmbBorrowRecord.SelectedIndex = -1;
            if (previousSelection.HasValue && recordList.Any(record => record.BorrowID == previousSelection.Value))
                cmbBorrowRecord.SelectedValue = previousSelection.Value;
        }

        private async Task LoadBorrowRecords()
        {
            if (_presenter is not null)
                await _presenter.LoadAsync(_updates.Token);
        }

        // Update the selected receipt preview without performing database work.
        private void cmbBorrowRecord_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbBorrowRecord.SelectedItem is not ReceiptRecordViewModel selectedRow)
            {
                selectedBorrowID = 0;
                printDocument.Receipt = null;
                receiptPaper.ClearReceipt();
                receiptPaper.Visible = false;
                receiptPlaceholder.Visible = true;
                btnPrint.Enabled = false;
                btnPreview.Enabled = false;
                previewCanvas.Invalidate();
                return;
            }

            BindReceipt(selectedRow);
        }

        private void BindReceipt(ReceiptRecordViewModel selectedRow)
        {
            selectedBorrowID = selectedRow.BorrowID;
            printDocument.Receipt = selectedRow;
            receiptPaper.ClearReceipt();
            receiptPaper.LibraryName = "Student library";
            receiptPaper.ReceiptNo = $"BR-{selectedBorrowID:D4}";
            receiptPaper.StudentName = selectedRow.StudentName;
            receiptPaper.BookTitle = selectedRow.Title;
            receiptPaper.BorrowedDate = selectedRow.BorrowDate;
            receiptPaper.DueDate = selectedRow.DueDate;
            printDocument.LibraryName = receiptPaper.LibraryName;
            receiptPaper.Visible = true;
            receiptPlaceholder.Visible = false;
            btnPrint.Enabled = true;
            btnPreview.Enabled = true;
            previewCanvas.Invalidate();
        }

        private async Task<bool> LoadSelectedReceipt()
        {
            if ((this as IReceiptView).SelectedBorrowId is not int borrowId)
            {
                MessageBox.Show(
                    "Please select a borrowing record.",
                    "No Record Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            selectedBorrowID = borrowId;
            ReceiptRecordViewModel? receipt = _presenter is null
                ? null
                : await _presenter.GetReceiptAsync(borrowId, _updates.Token);
            if (receipt is null)
            {
                MessageBox.Show(
                    "Borrowing record not found.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }

            // Print and the on-screen card use the same freshly loaded loan record.
            BindReceipt(receipt);
            return true;
        }

        private async void btnPreview_Click(object sender, EventArgs e)
        {
            await _updates.RunAsync(async () =>
            {

                if (!await LoadSelectedReceipt())
                    return;

                using (PrintPreviewDialog preview =
                       new PrintPreviewDialog())
                {
                    preview.Document =
                        printDocument;

                    preview.StartPosition =
                        FormStartPosition.CenterScreen;

                    preview.WindowState =
                        FormWindowState.Maximized;

                    preview.UseAntiAlias = true;
                    preview.ShowDialog(TopLevelControl as Form ?? this);
                }

            }, writes: false);
        }



        private async void btnPrint_Click(object sender, EventArgs e)
        {
            await _updates.RunAsync(async () =>
            {

                if (!await LoadSelectedReceipt())
                    return;

                using (PrintDialog dialog =
                       new PrintDialog())
                {
                    dialog.Document =
                        printDocument;

                    dialog.UseEXDialog = true;
                    if (dialog.ShowDialog(TopLevelControl as Form ?? this) ==
                        DialogResult.OK)
                    {
                        try
                        {
                            printDocument.Print();

                            MessageBox.Show(
                                "Receipt sent to the printer.",
                                "Print Successful",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(
                                "Unable to print receipt.\n\n" +
                                ApplicationDiagnostics.FailureMessage(ex, "ReceiptForm operation"),
                                "Print Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                }

            }, writes: false);
        }

    }
}
