using System.ComponentModel;
namespace Library_Management_System_v0._1.Controls;

/// <summary>Editable, label-based fallback cover. No database access or runtime painting.</summary>
public partial class BookCoverControl : UserControl
{
    public BookCoverControl() => InitializeComponent();
    [Category("Appearance"), DefaultValue(typeof(Color), "128, 0, 32")]
    public Color CoverColor
    {
        get => cover.FillColor;
        set
        {
            cover.FillColor = value;
            spine.BackColor = BookCoverPalette.SpineColor(value);
        }
    }

    public void BindBook(string title, string author)
    {
        lblCoverTitle.Text = title;
        lblCoverAuthor.Text = author;
        AccessibleName = $"Cover for {title}, {author}";
    }
}
