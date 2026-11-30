using System.ComponentModel;
using Library_Management_System_v0._1.ViewModels;
namespace Library_Management_System_v0._1.Controls;

/// <summary>Designer-defined catalog record; no runtime cell painting.</summary>
public partial class CatalogBookRow : UserControl
{
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string BookID { get; private set; } = string.Empty;
    public event EventHandler? SelectionRequested;
    public CatalogBookRow()
    {
        InitializeComponent();
        WireSelection(this);
        Click += SelectRecord;
    }
    private void WireSelection(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            control.Click += SelectRecord;
            WireSelection(control);
        }
    }
    private void SelectRecord(object? sender, EventArgs e) { Focus(); SelectionRequested?.Invoke(this, EventArgs.Empty); }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
        {
            e.Handled = e.SuppressKeyPress = true;
            SelectionRequested?.Invoke(this, EventArgs.Empty);
        }
    }
    public void BindBook(BookManagementRowViewModel book)
    {
        BookID = book.BookID;
        lblTitle.Text = book.Title;
        lblAuthorId.Text = book.Author + " · " + book.BookID;
        lblCategory.Text = book.Category;
        lblStock.Text = $"{book.AvailableQuantity} of {book.Quantity}";
        bool archived = book.Status.Equals("Archived", StringComparison.OrdinalIgnoreCase) || book.Status.Equals("Removed", StringComparison.OrdinalIgnoreCase);
        lblStatus.Text = archived ? "Archived" : book.AvailableQuantity <= 0 ? "Unavailable" : book.AvailableQuantity == 1 ? "Low stock" : "Available";
        statusBadge.FillColor = archived ? Color.FromArgb(249, 227, 232) : book.AvailableQuantity <= 0 ? Color.FromArgb(251, 227, 225)
            : book.AvailableQuantity == 1 ? Color.FromArgb(255, 240, 214) : Color.FromArgb(227, 242, 232);
        lblStatus.ForeColor = archived ? Color.FromArgb(128, 0, 32) : book.AvailableQuantity <= 0 ? Color.FromArgb(179, 38, 30)
            : book.AvailableQuantity == 1 ? Color.FromArgb(138, 90, 0) : Color.FromArgb(46, 125, 79);
        AccessibleName = $"{book.Title}, {book.Author}, {book.BookID}, {book.Category}, {lblStock.Text}, {lblStatus.Text}";
    }
    public void SetSelected(bool selected)
    {
        BackColor = selected ? Color.FromArgb(249, 227, 232) : Color.White;
        selectionStripe.BackColor = selected ? Color.FromArgb(128, 0, 32) : Color.White;
    }
}
