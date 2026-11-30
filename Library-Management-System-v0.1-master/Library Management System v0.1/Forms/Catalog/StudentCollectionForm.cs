using System.ComponentModel;
using Library_Management_System_v0._1.ViewModels;
namespace Library_Management_System_v0._1.Forms.Catalog;

/// <summary>Navigation and view adapter only; permanent visuals live in the shared Designer-defined surface.</summary>
public class StudentCollectionForm : Form, IStudentDashboardView, IStudentContentPage
{
    private StudentCatalogSurface surface=null!;
    private int studentId;
    private Func<string,int,ViewBookForm>? bookFactory;
    internal event EventHandler<StudentCollectionNavigationEventArgs>? NavigationRequested;
    internal bool HasPendingWrite => surface.HasPendingWrite;
    protected void InitializeCollection(StudentCatalogSurface collection,int id,string fullName)
    {
        surface=collection;studentId=id;surface.ConfigureSession(this,id,fullName);
        surface.NavigationRequested+=(_,args)=>NavigationRequested?.Invoke(this,args);
        surface.BookViewRequested+=(_,args)=>
        {
            using var details=bookFactory?.Invoke(args.BookID,studentId)??new ViewBookForm(args.BookID,studentId);
            Form owner=TopLevelControl as Form ?? this;
            details.Owner=owner;
            if(surface.FindLoadedBook(args.BookID) is {} book)details.BindInitialBook(book);
            details.ShowDialog(owner);
        };
    }
    internal void AttachPresenter(StudentDashboardPresenter presenter)=>surface.AttachPresenter(presenter);
    internal void AttachViewBookFactory(Func<string,int,ViewBookForm> factory)=>bookFactory=factory;
    Task IStudentContentPage.RefreshContentAsync()=>surface.RefreshContentAsync();
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);if(!TopLevel||LicenseManager.UsageMode==LicenseUsageMode.Designtime||DesignMode)return;
        var area=Screen.FromControl(this).WorkingArea;MinimumSize=new Size(Math.Min(MinimumSize.Width,area.Width),Math.Min(MinimumSize.Height,area.Height));
        if(Width>area.Width||Height>area.Height)Bounds=new Rectangle(area.Location,new Size(Math.Min(Width,area.Width),Math.Min(Height,area.Height)));
    }
    int IStudentDashboardView.StudentId=>studentId;
    string IStudentDashboardView.SearchTerm=>surface.SearchTerm;
    string? IStudentDashboardView.SelectedCategory=>surface.SelectedCategory;
    void IStudentDashboardView.SetCategories(IReadOnlyList<string> categories)=>surface.SetCategories(categories);
    void IStudentDashboardView.ShowBooks(IReadOnlyList<BookCatalogItemViewModel> books)=>surface.ShowBooks(books);
    void IStudentDashboardView.ShowLikeResult(bool success,string message)=>surface.ShowLikeResult(success,message);
    void IStudentDashboardView.ShowBorrowResult(bool success,string message)=>MessageBox.Show(this,message,success?"Borrow successful":"Unable to borrow book",MessageBoxButtons.OK,success?MessageBoxIcon.Information:MessageBoxIcon.Warning);
}
