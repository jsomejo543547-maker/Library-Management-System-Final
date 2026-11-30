using Library_Management_System_v0._1.ViewModels;
namespace Library_Management_System_v0._1.Controls;

public partial class BookCatalogRow : UserControl
{
    public BookCatalogRow(){InitializeComponent();}
    public event EventHandler? LikeRequested;
    public event EventHandler? ViewRequested;
    public string BookID { get;private set; }=string.Empty;
    public void BindBook(BookCatalogItemViewModel book,bool enabled)
    {
        BookID=book.BookID;lblTitle.Text=book.Title;lblAuthor.Text=$"{book.Author} · {book.AvailableQuantity:N0} of {book.Quantity:N0} copies";
        lblCategory.Text=book.Category;lblStats.Text=$"{book.Likes:N0} likes · {book.Views:N0} views";
        lblAvailability.Text=BookCoverPalette.Availability(book.AvailableQuantity);lblAvailability.ForeColor=BookCoverPalette.StatusColor(book.AvailableQuantity);
        cover.FillColor=BookCoverPalette.ForCategory(book.Category);heartButton.IsLiked=book.IsLiked;heartButton.Enabled=enabled;
        rowTip.SetToolTip(lblTitle,"Open details for "+book.Title);rowTip.SetToolTip(lblAuthor,book.Author);rowTip.SetToolTip(lblCategory,book.Category);
        AccessibleName=$"{book.Title}, {book.Author}, {lblAvailability.Text}";
    }
    internal void SetLikeEnabled(bool enabled)=>heartButton.Enabled=enabled;
    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);if(rowLayout is null)return;float scale=DeviceDpi/96F;bool compact=Width<650F*scale;
        rowLayout.ColumnStyles[2].Width=compact?0:92F*scale;lblCategory.Visible=!compact;lblStats.Visible=!compact;
    }
    private void View_Click(object? sender,EventArgs e)
    {
        foreach(Control control in new Control[]{lblTitle,lblAuthor,lblCategory}) rowTip.Hide(control);
        ViewRequested?.Invoke(this,EventArgs.Empty);
    }
    private void Heart_Click(object? sender,EventArgs e)=>LikeRequested?.Invoke(this,EventArgs.Empty);
    private void Title_KeyDown(object? sender,KeyEventArgs e)
    {
        if(e.KeyCode!=Keys.Space)return;
        e.Handled=true;e.SuppressKeyPress=true;
        View_Click(sender,EventArgs.Empty);
    }
}
