using System.ComponentModel;
using System.ComponentModel.Design;
using System.Reflection;
using System.Runtime.InteropServices;
using Guna.UI2.WinForms;
using Library_Management_System_v0._1.Controls;
using Library_Management_System_v0._1.Forms.Catalog;

static class Program
{
    static readonly string Out = OutputDirectory();
 static string OutputDirectory() { string path=Path.Combine(AppContext.BaseDirectory,"evidence"); Directory.CreateDirectory(path); return path; }
    static int assertions;
    static T Field<T>(object o,string name)=>(T)o.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(o)!;
    static void Check(bool pass,string message){if(!pass)throw new Exception(message);assertions++;}
    static void Pump(){Application.DoEvents();Thread.Sleep(12);Application.DoEvents();}
    static void Settle(){for(int i=0;i<8;i++)Pump();}
    static object? Invoke(StudentDashboard shell,string method,string destination){var m=typeof(StudentDashboard).GetMethod(method,BindingFlags.Instance|BindingFlags.NonPublic)!;return m.Invoke(shell,new[]{Enum.Parse(m.GetParameters()[0].ParameterType,destination)});}
    static void Navigate(StudentDashboard shell,string destination){var task=(Task)Invoke(shell,"ShowDestinationAsync",destination)!;for(int i=0;i<200&&!task.IsCompleted;i++)Pump();Check(task.IsCompleted,"Navigation completes");task.GetAwaiter().GetResult();Settle();}
    static bool Composed(Control c)=>(GetWindowLong(c.Handle,-20)&0x02000000)!=0;
    static IEnumerable<Control> Children(Control parent){foreach(Control child in parent.Controls){yield return child;foreach(var next in Children(child))yield return next;}}
    [DllImport("user32.dll",EntryPoint="GetWindowLongW")]static extern int GetWindowLong(nint window,int index);
    [DllImport("user32.dll",CharSet=CharSet.Unicode,EntryPoint="GetPropW")]static extern nint GetProp(nint window,string name);
    sealed class RedrawSpy:NativeWindow,IDisposable
    {
        public int Messages;
        public RedrawSpy(Control c)=>AssignHandle(c.Handle);
        protected override void WndProc(ref Message m){if(m.Msg==0x000B)Messages++;base.WndProc(ref m);}
        public void Dispose()=>ReleaseHandle();
    }
    [STAThread]static int Main(string[] args)
    {
        bool native=args.Contains("--native"),baseline=args.Contains("--baseline");Application.SetHighDpiMode(native?HighDpiMode.SystemAware:HighDpiMode.DpiUnaware);Application.EnableVisualStyles();
        using var shell=new StudentDashboard(71,"Sidebar verification"){Opacity=0,ShowInTaskbar=false};int result=1;
        shell.Shown+=(_,_)=>shell.BeginInvoke(new Action(()=>{try{Run(shell,baseline);result=0;string log=$"PASS: {assertions} assertions at DeviceDpi={shell.DeviceDpi}; {(baseline?"baseline measured":"student sidebar composition; no full-sidebar redraw; unchanged styles; five destinations; cached instances; three window sizes; Designer construction")}. No SQL access or writes.\n";Console.WriteLine(log);File.WriteAllText(Path.Combine(Out,baseline?"baseline.txt":native?"results-125.txt":"results-100.txt"),log);}catch(Exception ex){Console.WriteLine(ex);File.WriteAllText(Path.Combine(Out,"failure.txt"),ex.ToString());}finally{shell.Close();}}));Application.Run(shell);return result;
    }
    static void Run(StudentDashboard shell,bool baseline)
    {
        var sidebar=Field<Control>(shell,"sidebarPanel");var catalog=Field<DashboardNavButton>(shell,"btnCatalog");var liked=Field<DashboardNavButton>(shell,"btnLiked");
        Invoke(shell,"UpdateNavigationState","Catalog");Settle();int unrelated=0;
        var unchanged=Children(sidebar).Where(c=>c!=catalog&&c!=liked).ToArray();foreach(var c in unchanged)c.Invalidated+=Count;
        using var spy=new RedrawSpy(sidebar);Invoke(shell,"UpdateNavigationState","LikedBooks");
        string measure=$"Full-sidebar redraw toggles: {spy.Messages}; unrelated invalidations: {unrelated}; composed: {Composed(sidebar)}\n";Console.WriteLine(measure);
        if(baseline){File.WriteAllText(Path.Combine(Out,"baseline-measurement.txt"),measure);return;}
        Check(spy.Messages==0,"Selection does not suspend/erase full sidebar");Check(unrelated==0,"Unchanged controls are not invalidated");Check(Composed(sidebar),"Native sidebar children are composed");
        Settle();unrelated=0;Invoke(shell,"UpdateNavigationState","LikedBooks");Check(unrelated==0&&spy.Messages==0,"Same selection does not redraw sidebar");
        foreach(var c in unchanged)c.Invalidated-=Count;
        Check(liked.FillColor==Color.FromArgb(255,249,242)&&catalog.FillColor==Color.Transparent,"Selected/unselected fill preserved");
        Check(liked.ForeColor==Color.FromArgb(128,0,32)&&catalog.ForeColor==Color.FromArgb(243,230,213),"Selection text readable");
        Check(liked.HoverState.FillColor==Color.FromArgb(243,230,213)&&catalog.HoverState.FillColor==Color.FromArgb(160,20,56),"Hover palette preserved");
        int visibleChanges=0,enabledChanges=0;sidebar.VisibleChanged+=(_,_)=>visibleChanges++;sidebar.EnabledChanged+=(_,_)=>enabledChanges++;nint handle=sidebar.Handle;
        var host=Field<Control>(shell,"mainContentHost");var cache=new Dictionary<string,Form>();
        foreach(Size size in new[]{new Size(1366,768),new Size(1600,900),new Size(1920,1080)})
        {
            shell.WindowState=FormWindowState.Normal;shell.Size=size;Settle();
            foreach(string destination in new[]{"Catalog","LikedBooks","Loans","Leaderboards","Dashboard"})
            {
                Navigate(shell,destination);
                Check(sidebar.Handle==handle&&sidebar.Visible&&sidebar.Enabled,"Sidebar stays intact: "+destination);
                Check(GetProp(handle,"SysSetRedraw")==0&&spy.Messages==0,"No sidebar redraw suspension across navigation");
                if(destination!="Dashboard")
                {
                    var page=Field<Form>(shell,"_currentContent");if(cache.TryGetValue(destination,out var previous))Check(ReferenceEquals(previous,page),"Cached destination reused");else cache[destination]=page;
                    Check(host.Controls.OfType<Form>().Count(f=>f.Visible)==1&&!page.TopLevel,"Exactly one embedded page visible");
                }
                else Check(host.Controls.OfType<Form>().All(f=>!f.Visible)&&Field<Control>(shell,"contentHost").Visible,"Original dashboard overview restored");
            }
            Check(!Field<ScrollableControl>(shell,"navigationPanel").HorizontalScroll.Visible,"No horizontal sidebar scroll at "+size);
        }
        Check(visibleChanges==0&&enabledChanges==0,"Sidebar never hides or disables");
        var gradient=(Guna2GradientPanel)sidebar;Check(gradient.FillColor==Color.FromArgb(128,0,32)&&gradient.FillColor2==Color.FromArgb(74,0,22),"Original gradient retained");
        Check(Field<Control>(shell,"lblAccountName").Text=="Sidebar verification","Account retained");
        var old=LicenseManager.CurrentContext;LicenseManager.CurrentContext=new DesigntimeLicenseContext();try
        {
            using var design=new StudentDashboard();var panel=Field<Control>(design,"sidebarPanel");
            var parameters=(CreateParams)panel.GetType().GetProperty("CreateParams",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(panel)!;
            Check((parameters.ExStyle&0x02000000)==0,"Native composition disabled in Designer");Check(Children(panel).OfType<DashboardNavButton>().Count()==6,"All static sidebar buttons retained");Check(Field<Control>(design,"lblBrand").Text.Contains("Library"),"Static brand retained");
        }finally{LicenseManager.CurrentContext=old;}
        void Count(object? sender,InvalidateEventArgs e)=>unrelated++;
    }
}
