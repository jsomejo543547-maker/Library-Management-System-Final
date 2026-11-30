namespace Library_Management_System_v0._1.Forms.Catalog;

public partial class BookCatalogForm : StudentCollectionForm
{
    public BookCatalogForm() : this(0,"Student") { }
    public BookCatalogForm(int studentId,string fullName){InitializeComponent();InitializeCollection(collection,studentId,fullName);}
}
