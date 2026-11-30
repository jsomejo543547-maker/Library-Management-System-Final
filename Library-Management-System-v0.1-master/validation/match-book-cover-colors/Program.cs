using System.ComponentModel;
using System.ComponentModel.Design;
using System.Reflection;
using Guna.UI2.WinForms;
using Library_Management_System_v0._1.Controls;
using Library_Management_System_v0._1.Forms.Catalog;
using Library_Management_System_v0._1.ViewModels;
using Library_Management_System_v0._1.Views;

static class Program
{
 static readonly string Out = OutputDirectory();
 static string OutputDirectory() { string path=Path.Combine(AppContext.BaseDirectory,"evidence"); Directory.CreateDirectory(path); return path; }
 static int checks;
 static T Field<T>(object o,string n){for(Type? t=o.GetType();t!=null;t=t.BaseType){var f=t.GetField(n,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.DeclaredOnly);if(f!=null)return(T)f.GetValue(o)!;}throw new Exception(n);}
 static object? Call(object o,string n,params object?[] args){for(Type? t=o.GetType();t!=null;t=t.BaseType){var m=t.GetMethod(n,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.DeclaredOnly);if(m!=null)return m.Invoke(o,args);}throw new Exception(n);}
 static void Check(bool good,string message){if(!good)throw new Exception(message);checks++;}
 static T Design<T>(Func<T> factory){var old=LicenseManager.CurrentContext;LicenseManager.CurrentContext=new DesigntimeLicenseContext();try{return factory();}finally{LicenseManager.CurrentContext=old;}}
 static void Pump(){Application.DoEvents();Thread.Sleep(10);Application.DoEvents();}
 [STAThread] static int Main(string[] args)
 {
  bool native=args.Contains("--native");Application.SetHighDpiMode(native?HighDpiMode.SystemAware:HighDpiMode.DpiUnaware);Application.EnableVisualStyles();int code=1;
  using var driver=new Form{Opacity=0,ShowInTaskbar=false};driver.Shown+=(_,_)=>driver.BeginInvoke(new Action(()=>{try{Run(native);code=0;string log=$"PASS: {checks} assertions at DeviceDpi={driver.DeviceDpi}. Catalog and liked-book detail covers/spines match across eight category cases; exact selection IDs, data/availability, rebinding, Designer property and heart backgrounds preserved. No SQL access or writes.\n";Console.WriteLine(log);File.WriteAllText(Path.Combine(Out,native?"results-125.txt":"results-100.txt"),log);}catch(Exception e){Console.WriteLine(e);File.WriteAllText(Path.Combine(Out,"failure.txt"),e.ToString());}finally{driver.Close();}}));Application.Run(driver);return code;
 }
 static void Run(bool native)
 {
  var categories=new[]{"Technology","Fiction","Science","History","Mathematics","Computer Science","","Unlisted category"};
  var expectedColors=new[]{Color.FromArgb(47,72,88),Color.FromArgb(128,0,32),Color.FromArgb(59,42,92),Color.FromArgb(138,90,28),Color.FromArgb(92,42,42),Color.FromArgb(47,72,88),Color.FromArgb(31,92,74),Color.FromArgb(31,92,74)};
  var books=categories.Select((category,i)=>new BookCatalogItemViewModel{BookID="CHECK-"+i,Title="Verification title "+i,Author="Verification author",Category=category,Summary="Verification summary",Quantity=3,AvailableQuantity=i%4,IsLiked=true}).ToArray();
  using(var design=Design(()=>new BookCoverControl()))
  {
   var property=TypeDescriptor.GetProperties(design)["CoverColor"]!;
   Check(property.IsBrowsable&&property.Category=="Appearance","Cover color is editable in Designer");
   Check(design.CoverColor==Color.FromArgb(128,0,32),"Static Designer fallback remains Burgundy");
  }
  foreach(bool liked in new[]{false,true})
  {
   using StudentCollectionForm form=liked?new LikedBooksForm(71,"Reader"):new BookCatalogForm(71,"Reader");form.StartPosition=FormStartPosition.Manual;form.Location=new(-18000,0);form.ShowInTaskbar=false;form.Show();Pump();
   ((IStudentDashboardView)form).ShowBooks(books);Pump();var surface=Field<StudentCatalogSurface>(form,"collection");var flow=Field<FlowLayoutPanel>(surface,"flowBooks");var cards=flow.Controls.OfType<BookCatalogCard>().Where(c=>c.Visible).ToArray();Check(cards.Length==books.Length,"Eight actual rendered records");
   string selected="";int opened=0;
   Call(form,"AttachViewBookFactory",(Func<string,int,ViewBookForm>)((id,student)=>
   {
    Check(id==selected&&student==71,"Opening preserves exact book/student IDs");opened++;
    int index=Array.FindIndex(books,b=>b.BookID==id);var book=books[index];var card=cards.Single(c=>c.BookID==id);var details=Design(()=>new ViewBookForm(id,student));
    ((IViewBookView)details).ShowBookDetails(book.BookID,book.Title,book.Author,book.Category,book.Summary,book.AvailableQuantity,book.Quantity);
    var cover=Field<BookCoverControl>(details,"bookCover");
    Check(card.CoverColor==expectedColors[index],"Existing category color retained");Check(cover.CoverColor==card.CoverColor,"Detail cover matches selected "+(liked?"liked":"catalog")+" cover: "+book.Category);
    Check(Field<Panel>(cover,"spine").BackColor==Field<Panel>(card,"spinePanel").BackColor,"Detail spine matches selected book");
    Check(Field<CatalogHeartButton>(card,"heartButton").BackColor==card.CoverColor,"Heart background still matches cover");
    Check(Field<Label>(cover,"lblCoverTitle").Text==book.Title&&Field<Label>(details,"lblBookID").Text==book.BookID,"Actual book text retained");
    Check(Field<Label>(details,"lblAvailable").Text==$"{book.AvailableQuantity} of 3","Copy counts retained");
    Check(Field<Label>(details,"lblAvailability").Text==(book.AvailableQuantity==0?"Unavailable":book.AvailableQuantity==1?"Last copy":"Available"),"Availability rules unchanged");
    details.Shown+=(_,_)=>details.BeginInvoke(new Action(()=>{if(index==0&&!liked){using var image=new Bitmap(details.Width,details.Height);details.DrawToBitmap(image,new(Point.Empty,image.Size));image.Save(Path.Combine(Out,native?"technology-details-125.png":"technology-details-100.png"));}details.Close();}));return details;
   }));
   foreach(var card in cards){selected=card.BookID;Call(card,"Cover_Click",null,EventArgs.Empty);}
   Check(opened==books.Length,"Each selected cover opens once");form.Close();
  }
  using(var details=Design(()=>new ViewBookForm("CHECK-REBIND",71)))
  {
   var view=(IViewBookView)details;view.ShowBookDetails("CHECK-REBIND","Title","Author","Science","Summary",2,3);view.ShowBookDetails("CHECK-REBIND","Title","Author","History","Summary",1,3);
   Check(Field<BookCoverControl>(details,"bookCover").CoverColor==Color.FromArgb(138,90,28),"Refreshed category replaces previous cover color");
   view.ShowBookUnavailable();Check(Field<Label>(details,"lblAvailability").Text=="Unavailable","Archived/missing details remain unavailable");
  }
 }
}
