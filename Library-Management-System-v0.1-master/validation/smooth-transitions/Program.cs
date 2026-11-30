using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using Guna.UI2.WinForms;
using Library_Management_System_v0._1.Controls;
using Library_Management_System_v0._1.Domain;
using Library_Management_System_v0._1.Forms.Administration;
using Library_Management_System_v0._1.Forms.Books;
using Library_Management_System_v0._1.Forms.Catalog;
using Library_Management_System_v0._1.Forms.Loans;
using Library_Management_System_v0._1.Forms.Reporting;
using Library_Management_System_v0._1.Presenters;
using Library_Management_System_v0._1.Services;
using Library_Management_System_v0._1.ViewModels;
using Library_Management_System_v0._1.Views;

static class Program
{
 static readonly string Out = OutputDirectory();
 static string OutputDirectory() { string path=Path.Combine(AppContext.BaseDirectory,"evidence"); Directory.CreateDirectory(path); return path; }
 static readonly Type Scope=typeof(StudentDashboard).Assembly.GetType("Library_Management_System_v0._1.Helpers.ControlRedrawScope")!;
 static int checks;
 static T Field<T>(object o,string name){for(Type? t=o.GetType();t!=null;t=t.BaseType){var f=t.GetField(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.DeclaredOnly);if(f!=null)return(T)f.GetValue(o)!;}throw new Exception(name);}
 static object? Call(object o,string name,params object?[] args){for(Type? t=o.GetType();t!=null;t=t.BaseType){var m=t.GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.DeclaredOnly);if(m!=null)return m.Invoke(o,args);}throw new Exception(name);}
 static IDisposable Batch(Control c)=>(IDisposable)Activator.CreateInstance(Scope,BindingFlags.Instance|BindingFlags.NonPublic,null,new object[]{c},null)!;
 static void Check(bool condition,string message){if(!condition)throw new Exception(message);checks++;}
 static void Pump(){Application.DoEvents();Thread.Sleep(12);Application.DoEvents();}
 static void Until(Func<bool> ready){for(int i=0;i<350&&!ready();i++)Pump();Check(ready(),"UI operation completes");}
 static void Wait(Task task){Until(()=>task.IsCompleted);task.GetAwaiter().GetResult();Pump();}
 static void Navigate(Form shell,string destination){var method=shell.GetType().GetMethod("ShowDestinationAsync",BindingFlags.Instance|BindingFlags.NonPublic)!;Wait((Task)method.Invoke(shell,new[]{Enum.Parse(method.GetParameters()[0].ParameterType,destination)})!);}
 static bool Suspended(Control c)=>GetProp(c.Handle,"SysSetRedraw")!=0;
 static bool Composed(Control c)=>(GetWindowLong(c.Handle,-20)&0x02000000)!=0;
 static T Design<T>(Func<T> factory){var old=LicenseManager.CurrentContext;LicenseManager.CurrentContext=new DesigntimeLicenseContext();try{return factory();}finally{LicenseManager.CurrentContext=old;}}
 [DllImport("user32.dll",CharSet=CharSet.Unicode,EntryPoint="GetPropW")]static extern nint GetProp(nint hwnd,string name);
 [DllImport("user32.dll",EntryPoint="GetWindowLongW")]static extern int GetWindowLong(nint hwnd,int index);
 [STAThread] static int Main(string[] args)
 {
  bool native=args.Contains("--native"),interactive=args.Contains("--interactive");Application.SetHighDpiMode(native?HighDpiMode.SystemAware:HighDpiMode.DpiUnaware);Application.EnableVisualStyles();
  if(interactive){var service=new CatalogService{Delay=250};using var home=CreateStudent(service,false);home.Text="Transition verification — no database writes";Application.Run(home);return 0;}
  int result=1;using var driver=new Form{Opacity=0,ShowInTaskbar=false};driver.Shown+=(_,_)=>driver.BeginInvoke(new Action(()=>{try{Run(native);result=0;string log=$"PASS: {checks} assertions at DeviceDpi={driver.DeviceDpi}. Native composed hosts; redraw nesting/exception/hidden/disposed/handle recreation; first-visible page geometry; cached/rapid navigation; prefilled details before Shown; responsive controls during delayed reads; one view per window; same-summary selection; close during read; Designer construction. No SQL access or writes.\n";Console.WriteLine(log);File.WriteAllText(Path.Combine(Out,native?"results-125.txt":"results-100.txt"),log);}catch(Exception ex){Console.WriteLine(ex);File.WriteAllText(Path.Combine(Out,"failure.txt"),ex.ToString());}finally{driver.Close();}}));Application.Run(driver);return result;
 }
 static StudentDashboard CreateStudent(CatalogService service,bool invisible)
 {
  var home=new StudentDashboard(71,"Verification reader"){ShowInTaskbar=!invisible,Opacity=invisible?0:1};
  Call(home,"AttachPresenter",new StudentHomeDashboardPresenter(home,new HomeService(service)));
  BookCatalogForm Catalog(){var page=new BookCatalogForm(71,"Verification reader");Configure(page);return page;}
  LikedBooksForm Liked(){var page=new LikedBooksForm(71,"Verification reader");Configure(page);return page;}
  void Configure(StudentCollectionForm page){Call(page,"AttachPresenter",new StudentDashboardPresenter(page,service));Call(page,"AttachViewBookFactory",(Func<string,int,ViewBookForm>)((id,student)=>{var details=new ViewBookForm(id,student);Call(details,"AttachPresenter",new ViewBookPresenter(details,service));return details;}));page.VisibleChanged+=(_,_)=>{if(page.Visible)service.RevealBatches.Add(Suspended(Field<Control>(home,"mainContentHost")));};page.Shown+=(_,_)=>{var host=Field<Control>(home,"mainContentHost");service.FirstFrames.Add(page.Bounds==host.ClientRectangle&&!Suspended(host));};}
  Call(home,"AttachCatalogFactory",(Func<BookCatalogForm>)Catalog);Call(home,"AttachLikedBooksFactory",(Func<LikedBooksForm>)Liked);return home;
 }
 static BookCatalogCard[] Cards(Form page)=>Field<FlowLayoutPanel>(Field<StudentCatalogSurface>(page,"collection"),"flowBooks").Controls.OfType<BookCatalogCard>().Where(c=>c.Visible).ToArray();
 static bool Busy(object updates)=>(bool)updates.GetType().GetProperty("IsBusy",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(updates)!;
 static void Run(bool native)
 {
  using(var host=new Form{Opacity=0,ShowInTaskbar=false})
  {
   var panel=new DashboardScrollPanel{Dock=DockStyle.Fill,CompositeChildren=true};host.Controls.Add(panel);host.Show();Pump();Check(Composed(panel),"Page host composes native descendants");
   using(var outer=Batch(panel)){Check(Suspended(panel),"Native redraw suspended");using(Batch(panel))Check(Suspended(panel),"Nested redraw stays suspended");Check(Suspended(panel),"Inner disposal cannot resume outer update");}Check(!Suspended(panel),"Outermost disposal resumes redraw");
   try{using var batch=Batch(panel);throw new InvalidOperationException("controlled");}catch(InvalidOperationException){}Check(!Suspended(panel),"Exception cannot leave page frozen");
   using(var batch=Batch(panel)){Call(panel,"RecreateHandle");}Check(!Suspended(panel)&&panel.Visible,"Handle recreation remains drawable");
   var disposable=new Panel();panel.Controls.Add(disposable);_=disposable.Handle;using(var batch=Batch(disposable)){disposable.Dispose();}Check(disposable.IsDisposed,"Disposal during batch is safe");
   using var hidden=new Panel{Visible=false};using(Batch(hidden)){}Check(!hidden.IsHandleCreated&&!hidden.Visible,"Hidden controls are not exposed or created");host.Close();
  }
  var old=LicenseManager.CurrentContext;LicenseManager.CurrentContext=new DesigntimeLicenseContext();try
  {
   using var home=new StudentDashboard();using var staff=new LibrarianDashboard();using var details=new ViewBookForm();
   Check(Field<DashboardScrollPanel>(home,"mainContentHost").CompositeChildren&&Field<DashboardScrollPanel>(staff,"mainContentHost").CompositeChildren,"Designer-defined host options retained");
   var hostParameters=(CreateParams)typeof(DashboardScrollPanel).GetProperty("CreateParams",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(Field<DashboardScrollPanel>(home,"mainContentHost"))!;
   var detailParameters=(CreateParams)typeof(ViewBookForm).GetProperty("CreateParams",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(details)!;
   Check((hostParameters.ExStyle&0x02000000)==0&&(detailParameters.ExStyle&0x02000000)==0,"Native composition is disabled inside Designer");
  }catch(NullReferenceException){throw;}finally{LicenseManager.CurrentContext=old;}
  var service=new CatalogService{Delay=70};using(var shell=CreateStudent(service,true))
  {
   shell.Show();Pump();var host=Field<Control>(shell,"mainContentHost");Check(Composed(host),"Student host native composition enabled");
   Navigate(shell,"Catalog");var catalog=Field<Form>(shell,"_currentContent");Until(()=>Cards(catalog).Length==service.Records.Count);nint handle=catalog.Handle;
   for(int i=0;i<3;i++)
   {
    Navigate(shell,"Dashboard");Navigate(shell,"Catalog");Check(ReferenceEquals(catalog,Field<Form>(shell,"_currentContent"))&&catalog.Handle==handle,"Cached page and native handle reused");Check(!Suspended(host)&&Field<Control>(shell,"sidebarPanel").Enabled,"No paint freeze across database await");
    Until(()=>!Busy(Field<object>(Field<StudentCatalogSurface>(catalog,"collection"),"updates")));
   }
   foreach(var size in new[]{new Size(1366,768),new Size(1600,900),new Size(1920,1080)})
   {
    shell.WindowState=FormWindowState.Normal;shell.Size=size;Pump();Navigate(shell,"LikedBooks");var liked=Field<Form>(shell,"_currentContent");Until(()=>Cards(liked).Length>0);Check(!liked.TopLevel&&liked.Bounds==host.ClientRectangle,"New/cached child fills final host at "+size);Navigate(shell,"Catalog");Until(()=>Cards(catalog).Length>0);Check(catalog.Bounds==host.ClientRectangle,"Returning page fits final host");
   }
   Navigate(shell,"Dashboard");var first=typeof(StudentDashboard).GetMethod("ShowDestinationAsync",BindingFlags.Instance|BindingFlags.NonPublic)!;Task a=(Task)first.Invoke(shell,new object[]{Enum.Parse(first.GetParameters()[0].ParameterType,"Catalog")})!;Task b=(Task)first.Invoke(shell,new object[]{Enum.Parse(first.GetParameters()[0].ParameterType,"LikedBooks")})!;Wait(Task.WhenAll(a,b));Check(Field<Form>(shell,"_currentContent") is LikedBooksForm,"Rapid navigation leaves latest destination active");Navigate(shell,"Catalog");Until(()=>Cards(catalog).Length>0);
   Check(service.FirstFrames.Count==2&&service.FirstFrames.All(frame=>frame),"Posted Shown callbacks see final geometry and resumed painting");
   Check(service.RevealBatches.Count>0&&service.RevealBatches.All(frame=>frame),"Page visibility changes are batched before repainting");
   DetailsCheck(shell,(StudentCollectionForm)catalog,service);shell.Close();
  }
  using(var shell=new LibrarianDashboard(37,"Library staff"){Opacity=0,ShowInTaskbar=false})
  {
   shell.Show();Pump();var host=Field<Control>(shell,"mainContentHost");Check(Composed(host),"Librarian host native composition enabled");
   foreach(string destination in new[]{"Books","Borrowing","Returns","Students","Receipts","Archives","Rankings","Dashboard"})
   {
    Navigate(shell,destination);Check(!Suspended(host),"Staff transition restores redraw: "+destination);
    if(destination!="Dashboard")Check(Field<Form>(shell,"_currentContent").Parent==host,"Staff page stays embedded");
   }
   shell.Close();
  }
  ClosedReadCheck();
 }
 static void DetailsCheck(StudentDashboard shell,StudentCollectionForm catalog,CatalogService service)
 {
  var card=Cards(catalog)[0];var book=service.Records.Single(b=>b.BookID==card.BookID);int before=service.Views;Exception? failure=null;
  Call(catalog,"AttachViewBookFactory",(Func<string,int,ViewBookForm>)((id,student)=>
  {
   var details=new ViewBookForm(id,student);Call(details,"AttachPresenter",new ViewBookPresenter(details,service));
   details.Shown+=(_,_)=>
   {
    try{Check(id==book.BookID&&student==71,"Exact details/session IDs preserved");Check(Field<Label>(details,"lblTitle").Text==book.Title,"Selected record is bound before Shown");Check(Field<BookCoverControl>(details,"bookCover").CoverColor==card.CoverColor,"Cover color ready before first frame");Check(Composed(details),"Details compose native children");}
    catch(Exception e){failure=e;details.BeginInvoke(new Action(details.Close));return;}
    details.BeginInvoke(new Action(async()=>{try
    {
     Check(details.Controls.Cast<Control>().All(c=>c.Enabled)&&Field<Guna2Button>(details,"btnClose").Enabled,"Read-only details stay enabled while loading");
     var summary=Field<RichTextBox>(details,"rtbSummary");summary.SelectionStart=30;summary.SelectionLength=5;int reads=service.DetailReads;
     while(Busy(Field<object>(details,"_updates")))await Task.Delay(15);
     Check(service.Views==before+1,"Exactly one view recorded after opening");Check(summary.SelectionStart==30&&summary.SelectionLength==5,"Same-summary background read preserves selection");
     await (Task)Call(Field<object>(details,"_updates"),"RefreshAsync")!;Check(service.DetailReads>reads&&service.Views==before+1,"Refresh revalidates without another view");Check(!Suspended(Field<Control>(details,"designRoot")),"Details binding releases redraw");
    }catch(Exception e){failure=e;}finally{details.Close();}}));
   };return details;
  }));
  Call(card,"Cover_Click",null,EventArgs.Empty);if(failure!=null)throw failure;Check(!shell.IsDisposed&&catalog.Visible,"Closing details returns to current catalog");
 }
 static void ClosedReadCheck()
 {
  var service=new CatalogService{HoldDetails=new TaskCompletionSource<BookCatalogItemViewModel?>()};using var details=new ViewBookForm("CHECK-0",71){Opacity=0,ShowInTaskbar=false};Call(details,"AttachPresenter",new ViewBookPresenter(details,service));details.Show();Until(()=>service.DetailReads>0);details.Close();service.HoldDetails.SetResult(service.Records[0]);for(int i=0;i<12;i++)Pump();Check(details.IsDisposed&&service.Views==0,"Closed pending read cannot bind or record a view");
 }
 sealed class HomeService(CatalogService catalog):IStudentHomeDashboardService
 {
  public async Task<StudentHomeDashboardViewModel> LoadAsync(int id,DateTime today,CancellationToken token){await Task.Delay(35,token);return new StudentHomeDashboardViewModel{Today=today,LikedBooks=3,RecentlyLiked=catalog.Records.Take(2).ToArray()};}
 }
 sealed class CatalogService:IStudentCatalogService
 {
  public int Delay=70,Views,DetailReads;public TaskCompletionSource<BookCatalogItemViewModel?>? HoldDetails;public List<bool> FirstFrames=new(),RevealBatches=new();
  public List<BookCatalogItemViewModel> Records=Enumerable.Range(0,12).Select(i=>new BookCatalogItemViewModel{BookID="CHECK-"+i,Title="Verification title "+i,Author="Verification author",Category=i%2==0?"Technology":"History",Summary=string.Join("\r\n\r\n",Enumerable.Repeat("A long verification summary to check stable scrolling and selection during automatic reads.",12)),Quantity=3,AvailableQuantity=2,IsLiked=i%2==0}).ToList();
  public Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken token)=>Task.FromResult<IReadOnlyList<string>>(new[]{"Technology","History"});
  public async Task<IReadOnlyList<BookCatalogItemViewModel>> SearchAsync(int student,string term,string? category,CancellationToken token){await Task.Delay(Delay,token);return Records.Where(b=>b.Title.Contains(term,StringComparison.OrdinalIgnoreCase)&&(category==null||b.Category==category)).ToArray();}
  public async Task<BookCatalogItemViewModel?> GetBookDetailsAsync(string id,CancellationToken token){DetailReads++;if(HoldDetails!=null)return await HoldDetails.Task;await Task.Delay(Delay,token);return Records.FirstOrDefault(b=>b.BookID==id);}
  public Task RecordViewAsync(int student,string id,CancellationToken token){Views++;return Task.CompletedTask;}
  public Task<bool> LikeAsync(int student,string id,CancellationToken token)=>Task.FromResult(true);
  public Task<bool> UnlikeAsync(int student,string id,CancellationToken token)=>Task.FromResult(true);
  public Task<BorrowOutcome> BorrowAsync(int student,string id,CancellationToken token)=>throw new NotSupportedException();
 }
}
