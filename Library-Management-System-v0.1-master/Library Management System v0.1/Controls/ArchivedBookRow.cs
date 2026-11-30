using System.ComponentModel;
using Library_Management_System_v0._1.ViewModels;
namespace Library_Management_System_v0._1.Controls;

/// <summary>Reusable archive record template, fully editable in the Windows Forms Designer.</summary>
public partial class ArchivedBookRow : UserControl
{
    private bool bindingSelection;
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string BookID { get; private set; } = string.Empty;
    public event EventHandler? SelectionRequested;
    public ArchivedBookRow()
    {
        InitializeComponent();
        WireSelection(this);
    }
    private void WireSelection(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            if (control != chkSelected) control.Click += (_, _) => chkSelected.Checked = !chkSelected.Checked;
            WireSelection(control);
        }
    }
    public void BindBook(BookManagementRowViewModel book)
    {
        BookID = book.BookID;
        lblTitle.Text = string.IsNullOrWhiteSpace(book.Title) ? "Untitled book" : book.Title;
        lblAuthor.Text = string.IsNullOrWhiteSpace(book.Author) ? "Author unavailable" : book.Author;
        lblCategory.Text = string.IsNullOrWhiteSpace(book.Category) ? "Uncategorized" : book.Category;
        lblRemovedOn.Text = book.ArchivedAt.HasValue
            ? DateTime.SpecifyKind(book.ArchivedAt.Value, DateTimeKind.Utc).ToLocalTime().ToString("MMM d, yyyy")
            : "Date unavailable";
        chkSelected.AccessibleName = $"Select {lblTitle.Text} to restore";
        AccessibleName = $"{lblTitle.Text}, {lblAuthor.Text}, {lblCategory.Text}, {lblRemovedOn.Text}";
    }
    public void SetSelected(bool selected)
    {
        bindingSelection = true;
        try
        {
            chkSelected.Checked = selected;
            BackColor = selected ? Color.FromArgb(249, 227, 232) : Color.White;
            selectionStripe.BackColor = selected ? Color.FromArgb(128, 0, 32) : Color.White;
        }
        finally { bindingSelection = false; }
    }
    private void chkSelected_CheckedChanged(object? sender, EventArgs e)
    {
        if (!bindingSelection) SelectionRequested?.Invoke(this, EventArgs.Empty);
    }
}
