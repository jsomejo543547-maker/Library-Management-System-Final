namespace Library_Management_System_v0._1.Forms.Catalog;

public partial class LikedBooksForm : StudentCollectionForm
{
    public LikedBooksForm() : this(0, "Student") { }
    public LikedBooksForm(int studentId, string fullName) { InitializeComponent(); InitializeCollection(collection, studentId, fullName); }

}
