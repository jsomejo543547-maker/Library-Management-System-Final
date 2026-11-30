using System.ComponentModel;
using System.ComponentModel.Design;
using System.Reflection;
using Library_Management_System_v0._1.Controls;
using Library_Management_System_v0._1.Forms.Administration;
using Library_Management_System_v0._1.Forms.Catalog;
using Library_Management_System_v0._1.Presenters;
using Library_Management_System_v0._1.Services;
using Library_Management_System_v0._1.ViewModels;

internal static class Program
{
 static readonly string Out = OutputDirectory();
 static string OutputDirectory() { string path=Path.Combine(AppContext.BaseDirectory,"evidence"); Directory.CreateDirectory(path); return path; }
 static readonly Assembly App=typeof(LibrarianDashboard).Assembly;
 static readonly Type Refresh=App.GetType("Library_Management_System_v0._1.Helpers.FormDataRefresh")!;
 static readonly Type Data=App.GetType("Library_Management_System_v0._1.Helpers.LibraryData")!;
 static readonly Type Changes=App.GetType("Library_Management_System_v0._1.Helpers.LibraryChanges")!;
 static int checks;
 static object? Field(object o,string n){for(Type? t=o.GetType();t!=null;t=t.BaseType){var f=t.GetField(n,BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.DeclaredOnly);if(f!=null)return f.GetValue(o);}throw new Exception(n);}
 static object? Call(object o,string n,params object?[] args){for(Type? t=o.GetType();t!=null;t=t.BaseType){var m=t.GetMethod(n,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.DeclaredOnly);if(m!=null)return m.Invoke(o,args);}throw new Exception(n);}
 static IEnumerable<Control> Desc(Control c){foreach(Control x in c.Controls){yield return x;foreach(var n in Desc(x))yield return n;}}
 static void Check(bool good,string name){if(!good)throw new Exception(name);checks++;}
 static void Pump(){Application.DoEvents();Thread.Sleep(12);Application.DoEvents();}
 static void Until(Func<bool> ready){for(int i=0;i<400&&!ready();i++)Pump();Check(ready(),"Awaited UI operation completes");}
 static void Publish(int flags)=>Changes.GetMethod("Publish",BindingFlags.NonPublic|BindingFlags.Static)!.Invoke(null,new[]{Enum.ToObject(Data,flags),null});
 static void Show(Form f){f.StartPosition=FormStartPosition.Manual;f.Location=new(-16000,0);f.ShowInTaskbar=false;f.Show();Pump();}
 static T Design<T>(Func<T> factory){var old=LicenseManager.CurrentContext;LicenseManager.CurrentContext=new DesigntimeLicenseContext();try{return factory();}finally{LicenseManager.CurrentContext=old;}}
 [STAThread] static int Main(string[] args)
 {
  bool native=args.Contains("--native");Application.SetHighDpiMode(native?HighDpiMode.SystemAware:HighDpiMode.DpiUnaware);Application.EnableVisualStyles();
  int code=1;using var driver=new Form{Size=new(20,20),Location=new(-20000,0),StartPosition=FormStartPosition.Manual,ShowInTaskbar=false};
  driver.Shown+=(_,_)=>driver.BeginInvoke(new Action(()=>{try{Run(native);code=0;}catch(Exception e){File.WriteAllText(Path.Combine(Out,"failure.txt"),e.ToString());Console.WriteLine(e);}finally{driver.Close();}}));Application.Run(driver);return code;
 }
 static void Run(bool native)
 {
  foreach(var type in App.GetTypes().Where(t=>typeof(Form).IsAssignableFrom(t)&&!t.IsAbstract&&t.GetConstructor(Type.EmptyTypes)!=null))
  {
   using var form=Design(()=>(Form)Activator.CreateInstance(type)!);
   Check(!Desc(form).Any(c=>c.Name.Contains("Refresh",StringComparison.OrdinalIgnoreCase)||c.Text.Trim().Equals("Refresh",StringComparison.OrdinalIgnoreCase)),"No manual Refresh control on "+type.Name);
  }
  var expected=new Dictionary<string,int>{{"LibrarianDashboard",15},{"StudentDashboard",13},{"BookManagement",5},{"UnavailableBooksForm",1},{"StudentManagementForm",6},{"BorrowingForm",7},{"ReturnBooks",7},{"MyBorrowedBooksForm",5},{"ReceiptForm",7},{"LeaderboardsForm",13},{"ViewBookForm",5},{"BookCatalogForm",13},{"LikedBooksForm",13}};
  foreach(var pair in expected)
  {
   var type=App.GetTypes().Single(t=>t.Name==pair.Key);using var form=(Form)Activator.CreateInstance(type)!;
   object owner=pair.Key is "BookCatalogForm" or "LikedBooksForm"?Field(form,"collection")!:form;
   object update=Field(owner,pair.Key is "BookCatalogForm" or "LikedBooksForm"?"updates":"_updates")!;
   Check(update!=null,"Automatic loader created for "+pair.Key);
   Check(Convert.ToInt32(Field(update!,"interests"))==pair.Value,"Correct automatic data interests for "+pair.Key);
   Check(ReferenceEquals(Field(update!,"form"),form),"Loader owns correct form "+pair.Key);
  }
  Check(typeof(LibrarianDashboard).GetMethod("btnRefresh_Click",BindingFlags.Instance|BindingFlags.NonPublic)==null,"Manual refresh handler removed");
  HeartPixels(native);
  AutoLoadSignals();
  using(var staff=new LibrarianDashboard())
  {
   var service=new StaffService();Call(staff,"AttachPresenter",new LibrarianDashboardPresenter(staff,service));Show(staff);Until(()=>service.Reads>0);
   int before=service.Reads;Call(staff,"btnDashboard_Click",null,EventArgs.Empty);Until(()=>service.Reads>before);Check(!Desc(staff).Any(c=>c.Name=="btnRefresh"),"Librarian navigation loads data without a Refresh button");
  }
  string result=$"PASS: {checks} assertions at DPI={(native?120:96)}. Liked-heart accent pixels; no Refresh controls on any Form; loader wiring for all 13 data screens; initial, activation, change, hidden-view, queued-read and post-write auto-load checks; librarian Dashboard navigation. No SQL writes.\n";
  File.WriteAllText(Path.Combine(Out,native?"results-125.txt":"results-100.txt"),result);Console.WriteLine(result);
 }
 static void HeartPixels(bool native)
 {
  using var host=new Form{ClientSize=new(680,120),BackColor=Color.FromArgb(255,249,242)};
  var colors=new[]{Color.FromArgb(128,0,32),Color.FromArgb(47,72,88),Color.FromArgb(138,90,28)};
  int x=20;
  foreach(var background in colors)
  {
   foreach(bool liked in new[]{false,true})
   {
    var heart=new CatalogHeartButton{BackColor=background,ForeColor=Color.FromArgb(255,249,242),Location=new(x,20),Size=new(48,48),IsLiked=liked,TabStop=false};x+=70;host.Controls.Add(heart);
    using var image=new Bitmap(48,48);heart.DrawToBitmap(image,new(Point.Empty,image.Size));
    Check(image.GetPixel(24,24).ToArgb()==(liked?Color.FromArgb(212,80,96):background).ToArgb(),liked?"Liked heart fills with Dusty Rose":"Unliked heart remains an outline");
    Check(image.GetPixel(1,1).ToArgb()==background.ToArgb(),"Heart background matches its cover");
    Check(heart.AccessibleName==(liked?"Unlike this book":"Like this book"),"Like accessibility state remains correct");
   }
  }
  using var sheet=new Bitmap(host.ClientSize.Width,host.ClientSize.Height);host.DrawToBitmap(sheet,new(Point.Empty,host.ClientSize));sheet.Save(Path.Combine(Out,native?"heart-states-125.png":"heart-states-100.png"));
 }
 static void AutoLoadSignals()
 {
  using var form=new Form();int reads=0,active=0,maxActive=0;TaskCompletionSource<bool>? hold=null;
  Func<Task> load=async()=>{reads++;active++;maxActive=Math.Max(maxActive,active);try{if(hold!=null)await hold.Task;}finally{active--;}};
  object coordinator=Activator.CreateInstance(Refresh,BindingFlags.NonPublic|BindingFlags.Instance,null,new object?[]{form,Enum.ToObject(Data,1),load,null,false},null)!;
  try
  {
   Show(form);Until(()=>reads>0&&!(bool)Refresh.GetProperty("IsBusy",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(coordinator)!);
   int start=reads;Call(form,"OnActivated",EventArgs.Empty);Until(()=>reads>start);
   start=reads;Publish(2);for(int i=0;i<5;i++)Pump();Check(reads==start,"Unrelated changes do not reload");
   Publish(1);Until(()=>reads>start);
   form.Hide();Pump();start=reads;Publish(1);for(int i=0;i<5;i++)Pump();Check(reads==start,"Hidden view retains pending changes");form.Show();Until(()=>reads>start);
   hold=new TaskCompletionSource<bool>();start=reads;Publish(1);Until(()=>reads==start+1);Publish(1);Publish(1);for(int i=0;i<5;i++)Pump();Check(reads==start+1&&maxActive==1,"Overlapping automatic loads are prevented");hold.SetResult(true);Until(()=>reads>=start+2);Check(maxActive==1,"Change during load is reloaded sequentially");hold=null;
   start=reads;Func<Task> save=()=>{Publish(1);return Task.CompletedTask;};((Task)Call(coordinator,"RunAsync",save,true)!).GetAwaiter().GetResult();Until(()=>reads>start);Check(maxActive==1,"Successful write notification reloads automatically");
   form.Close();Pump();start=reads;Publish(1);for(int i=0;i<5;i++)Pump();Check(reads==start,"Closed view unsubscribes cleanly");
  }
  finally{((IDisposable)coordinator).Dispose();}
 }
 sealed class StaffService:ILibrarianDashboardService
 {
  public int Reads;
  public Task<LibrarianDashboardViewModel> LoadAsync(CancellationToken token){Reads++;return Task.FromResult(new LibrarianDashboardViewModel());}
 }
}
