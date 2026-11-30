using System.ComponentModel;
using Library_Management_System_v0._1.ViewModels;
namespace Library_Management_System_v0._1.Controls;

public partial class BookCatalogCard : UserControl
{
    private bool shelf;
    public BookCatalogCard(){InitializeComponent();}
    public event EventHandler? LikeRequested;
    public event EventHandler? ViewRequested;
    [Browsable(false),DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public string BookID{get;private set;}=string.Empty;
    [DefaultValue("Book title"),Category("Data")] public string Title{get=>lblCoverTitle.Text;set{lblCoverTitle.Text=value;lblTitle.Text=value;bookTip.SetToolTip(lblCoverTitle,value);bookTip.SetToolTip(lblTitle,"Open details for "+value);bookTip.SetToolTip(coverPanel,"Open details for "+value);}}
    [DefaultValue("Author name"),Category("Data")]public string Author{get=>lblCoverAuthor.Text;set{lblCoverAuthor.Text=value;lblAuthor.Text=value;bookTip.SetToolTip(lblAuthor,value);}}
    [DefaultValue("Category"),Category("Data")]public string Category{get=>lblCategory.Text;set{lblCategory.Text=value;bookTip.SetToolTip(lblCategory,value);}}
    [DefaultValue(typeof(Color),"128, 0, 32"),Category("Appearance")]public Color CoverColor{get=>coverPanel.FillColor;set{coverPanel.FillColor=value;heartButton.BackColor=value;spinePanel.BackColor=BookCoverPalette.SpineColor(value);}}
    [DefaultValue(false),Category("Appearance")]public bool IsLiked{get=>heartButton.IsLiked;set=>heartButton.IsLiked=value;}
    [DefaultValue(false),Category("Appearance")]public bool ShelfStyle
    {
        get=>shelf;set
        {
            shelf=value;float scale=Width/188F;
            cardLayout.RowStyles[0].Height=(shelf?200:248)*scale;
            coverHost.Padding=shelf?new Padding((int)(19*scale),0,(int)(19*scale),0):new Padding(0);
            plank.FillColor=shelf?Color.FromArgb(74,0,22):Color.FromArgb(255,249,242);
            lblTitle.TextAlign=lblAuthor.TextAlign=shelf?ContentAlignment.MiddleCenter:ContentAlignment.MiddleLeft;
        }
    }
    public void BindBook(BookCatalogItemViewModel book)
    {
        BookID=book.BookID;Title=string.IsNullOrWhiteSpace(book.Title)?"Untitled book":book.Title;
        Author=string.IsNullOrWhiteSpace(book.Author)?"Author unavailable":book.Author;Category=string.IsNullOrWhiteSpace(book.Category)?"Uncategorized":book.Category;
        IsLiked=book.IsLiked;lblAvailability.Text=BookCoverPalette.Availability(book.AvailableQuantity);lblAvailability.ForeColor=BookCoverPalette.CoverStatusColor(book.AvailableQuantity);
        lblLikes.Text=book.Likes.ToString("N0");lblViews.Text=book.Views.ToString("N0");
        bookTip.SetToolTip(lblAvailability,$"{book.AvailableQuantity:N0} of {book.Quantity:N0} copies available");
        bookTip.SetToolTip(heartButton,(book.IsLiked?"Unlike ":"Like ")+Title);
        AccessibleName=$"{Title}, {Author}, {lblAvailability.Text}";
    }
    internal void SetLikeEnabled(bool enabled)=>heartButton.Enabled=enabled;
    private void Cover_Click(object? sender,EventArgs e)
    {
        // A catalog tooltip must not linger over the details dialog that is opening.
        foreach(Control control in new Control[]{lblCoverTitle,lblTitle,coverPanel,lblAuthor,lblCategory,lblAvailability,heartButton})
            bookTip.Hide(control);
        ViewRequested?.Invoke(this,EventArgs.Empty);
    }
    private void Heart_Click(object? sender,EventArgs e)=>LikeRequested?.Invoke(this,EventArgs.Empty);
    private void Title_KeyDown(object? sender,KeyEventArgs e)
    {
        if(e.KeyCode!=Keys.Space)return;
        e.Handled=true;e.SuppressKeyPress=true;
        Cover_Click(sender,EventArgs.Empty);
    }
}

internal static class BookCoverPalette
{
    internal static Color SpineColor(Color cover)=>Color.FromArgb((int)(cover.R*.7),(int)(cover.G*.7),(int)(cover.B*.7));
    internal static string Availability(int available)=>available<=0?"Unavailable":available==1?"Last copy":"Available";
    internal static Color StatusColor(int available)=>available<=0?Color.FromArgb(179,38,30):available==1?Color.FromArgb(138,90,0):Color.FromArgb(46,125,79);
    // Light semantic text stays readable directly on the existing dark book covers.
    internal static Color CoverStatusColor(int available)=>available<=0?Color.FromArgb(255,212,218):available==1?Color.FromArgb(255,240,214):Color.FromArgb(215,242,220);
    internal static Color ForCategory(string category)
    {
        string value=(category??string.Empty).ToLowerInvariant();
        if(value.Contains("fiction"))return Color.FromArgb(128,0,32);
        if(value.Contains("technology")||value.Contains("computer"))return Color.FromArgb(47,72,88);
        if(value.Contains("science"))return Color.FromArgb(59,42,92);
        if(value.Contains("history"))return Color.FromArgb(138,90,28);
        if(value.Contains("math"))return Color.FromArgb(92,42,42);
        return Color.FromArgb(31,92,74);
    }
}
