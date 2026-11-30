using Library_Management_System_v0._1.ViewModels;
namespace Library_Management_System_v0._1.Controls;
public partial class HomeLikedBookRow : UserControl
{
    public HomeLikedBookRow() => InitializeComponent();
    public void Bind(BookCatalogItemViewModel book)
    {
        lblTitle.Text=string.IsNullOrWhiteSpace(book.Title)?"Untitled book":book.Title;
        lblAuthor.Text=string.IsNullOrWhiteSpace(book.Author)?"Author unavailable":book.Author;
        rowTip.SetToolTip(lblTitle,book.Title);rowTip.SetToolTip(lblAuthor,book.Author);
        AccessibleName=lblTitle.Text+", "+lblAuthor.Text;
    }
}
