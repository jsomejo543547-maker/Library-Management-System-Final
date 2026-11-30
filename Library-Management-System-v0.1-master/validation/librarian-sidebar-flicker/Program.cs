using System.ComponentModel;
using System.ComponentModel.Design;
using System.Reflection;
using System.Runtime.InteropServices;
using Guna.UI2.WinForms;
using Library_Management_System_v0._1.Controls;
using Library_Management_System_v0._1.Forms.Administration;
using Library_Management_System_v0._1.Forms.Books;
using Library_Management_System_v0._1.Forms.Reporting;

static class Program
{
    static readonly string Out = OutputDirectory();
 static string OutputDirectory() { string path=Path.Combine(AppContext.BaseDirectory,"evidence"); Directory.CreateDirectory(path); return path; }
    static int assertions;
    static readonly Dictionary<Form,int> reads=new();
    static readonly Dictionary<Form,TaskCompletionSource> holds=new();
    static T Field<T>(object o,string name){for(Type? t=o.GetType();t!=null;t=t.BaseType){var f=t.GetField(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.DeclaredOnly);if(f!=null)return(T)f.GetValue(o)!;}throw new Exception(name);}
    static object? Call(object o,string name,params object?[] args){for(Type? t=o.GetType();t!=null;t=t.BaseType){var m=t.GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.DeclaredOnly);if(m!=null)return m.Invoke(o,args);}throw new Exception(name);}
    static void Check(bool pass,string message){if(!pass)throw new Exception(message);assertions++;}
    static void Pump(){Application.DoEvents();Thread.Sleep(15);Application.DoEvents();}
    static void Settle(){for(int i=0;i<12;i++)Pump();}
    static void Wait(Task task){for(int i=0;i<200&&!task.IsCompleted;i++)Pump();Check(task.IsCompleted,"Navigation completes");task.GetAwaiter().GetResult();Settle();}
    static Task Navigate(LibrarianDashboard shell,string destination){var m=typeof(LibrarianDashboard).GetMethod("ShowDestinationAsync",BindingFlags.Instance|BindingFlags.NonPublic)!;return(Task)m.Invoke(shell,new[]{Enum.Parse(m.GetParameters()[0].ParameterType,destination)})!;}
    static void Select(LibrarianDashboard shell,string destination){var m=typeof(LibrarianDashboard).GetMethod("UpdateNavigationState",BindingFlags.Instance|BindingFlags.NonPublic)!;m.Invoke(shell,new[]{Enum.Parse(m.GetParameters()[0].ParameterType,destination)});}
    static Form Page(LibrarianDashboard shell)=>Field<Form>(shell,"_currentContent");
    static bool Composed(Control c)=>(GetWindowLong(c.Handle,-20)&0x02000000)!=0;
    [DllImport("user32.dll",EntryPoint="GetWindowLongW")]static extern int GetWindowLong(nint window,int index);
    [DllImport("user32.dll",CharSet=CharSet.Unicode,EntryPoint="GetPropW")]static extern nint GetProp(nint window,string name);
    sealed class RedrawSpy:NativeWindow,IDisposable
    {
        public int Messages;
        public RedrawSpy(Control c)=>AssignHandle(c.Handle);
        protected override void WndProc(ref Message m){if(m.Msg==0x000B)Messages++;base.WndProc(ref m);}
        public void Dispose()=>ReleaseHandle();
    }
    static IEnumerable<Control> Children(Control parent){foreach(Control child in parent.Controls){yield return child;foreach(var next in Children(child))yield return next;}}
    static T Configure<T>(T page) where T:Form
    {
        reads[page]=0;object updates=Field<object>(page,"_updates");
        updates.GetType().GetField("reload",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(updates,(Func<Task>)(async()=>{reads[page]++;if(holds.TryGetValue(page,out var hold))await hold.Task;else await Task.Delay(45);}));
        return page;
    }
    static LibrarianDashboard CreateShell()
    {
        var shell=new LibrarianDashboard(37,"Sidebar verification");
        Call(shell,"AttachReceiptFormFactory",(Func<ReceiptForm>)(()=>Configure(new ReceiptForm())));
        Call(shell,"AttachUnavailableBooksFactory",(Func<int,UnavailableBooksForm>)(id=>Configure(new UnavailableBooksForm(id))));
        return shell;
    }
    [STAThread]static int Main(string[] args)
    {
        bool native=args.Contains("--native"),baseline=args.Contains("--baseline"),interactive=args.Contains("--interactive");
        Application.SetHighDpiMode(native?HighDpiMode.SystemAware:HighDpiMode.DpiUnaware);Application.EnableVisualStyles();
        using var shell=CreateShell();
        if(interactive){shell.WindowState=FormWindowState.Maximized;Application.Run(shell);return 0;}
        shell.Opacity=0;shell.ShowInTaskbar=false;int result=1;
        shell.Shown+=(_,_)=>shell.BeginInvoke(new Action(()=>{try{Run(shell,baseline);result=0;string log=$"PASS: {assertions} assertions at DeviceDpi={shell.DeviceDpi}; {(baseline?"baseline measured":"sidebar composed; unchanged styles do not invalidate; no full-sidebar redraw lock; cached Receipts/Archives; pending-read navigation; three window sizes; Designer construction")}. No SQL access or writes.\n";Console.WriteLine(log);File.WriteAllText(Path.Combine(Out,baseline?"baseline.txt":native?"results-125.txt":"results-100.txt"),log);}catch(Exception ex){Console.WriteLine(ex);File.WriteAllText(Path.Combine(Out,"failure.txt"),ex.ToString());}finally{shell.Close();}}));
        Application.Run(shell);return result;
    }
    static void Run(LibrarianDashboard shell,bool baseline)
    {
        Wait(Navigate(shell,"Receipts"));var receipt=Page(shell);Wait(Navigate(shell,"Archives"));var archive=Page(shell);
        Control sidebar=Field<Control>(shell,"sidebarPanel");nint handle=sidebar.Handle;
        var receipts=Field<DashboardNavButton>(shell,"btnReciepts");var archives=Field<DashboardNavButton>(shell,"btnUnavailableBooks");
        var unaffected=Children(sidebar).Where(c=>c!=receipts&&c!=archives).ToArray();
        Select(shell,"Receipts");Settle();int invalidations=0;
        foreach(var c in unaffected)c.Invalidated+=Count;
        using(var spy=new RedrawSpy(sidebar))
        {
            Select(shell,"Archives");int immediate=invalidations;
            Console.WriteLine($"Selection switch: full-sidebar redraw toggles={spy.Messages}, unrelated control invalidations={immediate}, composed={Composed(sidebar)}");
            if(baseline){File.WriteAllText(Path.Combine(Out,"baseline-measurement.txt"),$"Full-sidebar redraw toggles: {spy.Messages}; unrelated invalidations: {immediate}; composed: {Composed(sidebar)}\n");return;}
            Check(spy.Messages==0,"Selection cannot toggle full-sidebar native visibility/redraw");
            Check(immediate==0,"Unchanged sidebar controls are not invalidated by selection styling");
            Check(Composed(sidebar),"Gradient and transparent native children compose together");
            Settle();invalidations=0;Select(shell,"Archives");Check(invalidations==0&&spy.Messages==0,"Repeated selection does not invalidate sidebar");
        }
        foreach(var c in unaffected)c.Invalidated-=Count;
        Check(receipts.FillColor==Color.Transparent&&archives.FillColor==Color.FromArgb(255,249,242),"Correct selected/unselected fills");
        Check(archives.ForeColor==Color.FromArgb(128,0,32)&&receipts.ForeColor==Color.FromArgb(243,230,213),"Correct readable selection colors");
        Check(archives.HoverState.FillColor==Color.FromArgb(243,230,213)&&receipts.HoverState.FillColor==Color.FromArgb(160,20,56),"Hover palette preserved");
        int enabledChanges=0,visibilityChanges=0;sidebar.EnabledChanged+=(_,_)=>enabledChanges++;sidebar.VisibleChanged+=(_,_)=>visibilityChanges++;
        foreach(string destination in Enumerable.Range(0,8).Select(i=>i%2==0?"Receipts":"Archives"))
        {
            Form expected=destination=="Receipts"?receipt:archive;int before=reads[expected];Wait(Navigate(shell,destination));
            Check(ReferenceEquals(Page(shell),expected)&&reads[expected]>before,"Cached page reloads on navigation");
            Check(sidebar.Handle==handle&&sidebar.Visible&&sidebar.Enabled,"Sidebar handle/visibility/enabled preserved");
            Check(Field<Control>(shell,"mainContentHost").Controls.OfType<Form>().Count(f=>f.Visible)==1,"One embedded page visible");
        }
        holds[receipt]=new TaskCompletionSource();Task pending=Navigate(shell,"Receipts");Pump();
        Check(!pending.IsCompleted&&sidebar.Enabled,"Sidebar stays responsive during pending read");
        Check(GetProp(sidebar.Handle,"SysSetRedraw")==0,"No sidebar redraw suspension across await");
        Wait(Navigate(shell,"Archives"));Check(ReferenceEquals(Page(shell),archive),"Can navigate away while receipt read is pending");
        holds[receipt].SetResult();Wait(pending);holds.Remove(receipt);
        Check(ReferenceEquals(Page(shell),archive)&&archives.FillColor==Color.FromArgb(255,249,242),"Late read cannot change destination/highlight");
        foreach(Size size in new[]{new Size(1366,768),new Size(1600,900),new Size(1920,1080)})
        {
            shell.WindowState=FormWindowState.Normal;shell.Size=size;Settle();Wait(Navigate(shell,"Receipts"));Wait(Navigate(shell,"Archives"));
            Check(sidebar.Handle==handle&&sidebar.Width>0&&sidebar.Height>0,"Stable sidebar at "+size);
            Check(!Field<ScrollableControl>(shell,"navigationPanel").HorizontalScroll.Visible,"No horizontal sidebar scroll at "+size);
        }
        Check(enabledChanges==0&&visibilityChanges==0,"Sidebar never disables or hides across all tested switches");
        var gradient=(Guna2GradientPanel)sidebar;
        Check(gradient.FillColor==Color.FromArgb(128,0,32)&&gradient.FillColor2==Color.FromArgb(74,0,22),"Original gradient preserved");
        Check(Field<Control>(shell,"lblAccountName").Text=="Sidebar verification","Account remains intact");
        var old=LicenseManager.CurrentContext;LicenseManager.CurrentContext=new DesigntimeLicenseContext();
        try
        {
            using var design=new LibrarianDashboard();Control panel=Field<Control>(design,"sidebarPanel");
            var parameters=(CreateParams)panel.GetType().GetProperty("CreateParams",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(panel)!;
            Check((parameters.ExStyle&0x02000000)==0,"Composition disabled in Designer");
            Check(Children(panel).OfType<DashboardNavButton>().Count()==8,"All static sidebar buttons remain in Designer");
            Check(Field<Control>(design,"lblBrand").Text.Contains("Library"),"Static brand remains in Designer");
        }
        finally{LicenseManager.CurrentContext=old;}
        void Count(object? sender,InvalidateEventArgs e)=>invalidations++;
    }
}
