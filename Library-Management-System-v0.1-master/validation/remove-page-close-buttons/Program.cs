using System.ComponentModel;
using System.ComponentModel.Design;
using System.Reflection;
using Library_Management_System_v0._1.Domain;
using Library_Management_System_v0._1.Forms.Authentication;
using Library_Management_System_v0._1.Forms.Administration;
using Library_Management_System_v0._1.Forms.Catalog;
using Library_Management_System_v0._1.Views;

static class Program
{
    static readonly string Out = OutputDirectory();
 static string OutputDirectory() { string path=Path.Combine(AppContext.BaseDirectory,"evidence"); Directory.CreateDirectory(path); return path; }
    static int checks;
    static readonly Assembly App = typeof(StudentDashboard).Assembly;
    static void Check(bool condition, string message) { if (!condition) throw new Exception(message); checks++; }
    static object? Field(object instance, string name) => instance.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(instance);
    static object? Call(object instance, string name, params object?[] args) => instance.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(instance, args);
    static IEnumerable<Control> Desc(Control parent) { foreach (Control child in parent.Controls) { yield return child; foreach (var nested in Desc(child)) yield return nested; } }
    static void Pump() { Application.DoEvents(); Thread.Sleep(15); Application.DoEvents(); }
    static void Wait(Task task) { for (int i = 0; i < 100 && !task.IsCompleted; i++) Pump(); Check(task.IsCompleted, "Navigation completes"); task.GetAwaiter().GetResult(); Pump(); }
    static void Navigate(Form shell, string destination)
    {
        var method = shell.GetType().GetMethod("ShowDestinationAsync", BindingFlags.Instance | BindingFlags.NonPublic)!;
        Wait((Task)method.Invoke(shell, new[] { Enum.Parse(method.GetParameters()[0].ParameterType, destination) })!);
    }
    [STAThread] static int Main(string[] args)
    {
        bool native = args.Contains("--native"); Application.SetHighDpiMode(native ? HighDpiMode.SystemAware : HighDpiMode.DpiUnaware); Application.EnableVisualStyles();
        int code = 1; using var driver = new Form { Opacity = 0, ShowInTaskbar = false };
        driver.Shown += (_, _) => driver.BeginInvoke(new Action(() =>
        {
            try
            {
                DesignChecks(); LoginChecks();
                string result = $"PASS: {checks} assertions at DeviceDpi={driver.DeviceDpi}. Eight page designs have no Close controls, handlers or CancelButton; Close-only footer rows removed; Student/Librarian/Admin post-login routing opens maximized dashboards; embedded navigation, session IDs, Escape and return-to-login lifecycle checked. No SQL access or writes.\n";
                File.WriteAllText(Path.Combine(Out, native ? "results-125.txt" : "results-100.txt"), result); Console.WriteLine(result); code = 0;
            }
            catch (Exception ex) { Console.WriteLine(ex); File.WriteAllText(Path.Combine(Out, "failure.txt"), ex.ToString()); }
            finally { driver.Close(); }
        }));
        Application.Run(driver); return code;
    }
    static void DesignChecks()
    {
        var context = LicenseManager.CurrentContext; LicenseManager.CurrentContext = new DesigntimeLicenseContext();
        try
        {
            foreach (string name in new[] { "MyBorrowedBooksForm", "LeaderboardsForm", "BookManagement", "BorrowingForm", "ReturnBooks", "StudentManagementForm", "ReceiptForm", "UnavailableBooksForm" })
            {
                var type = App.GetTypes().Single(t => t.Name == name); using var page = (Form)Activator.CreateInstance(type)!;
                Check(!Desc(page).Any(c => c.Name is "btnClose" or "buttonClose" || c.Text == "Close"), name + " has no Close action");
                Check(page.CancelButton == null, name + " has no Escape-close binding");
                Check(type.GetMethod("btnClose_Click", BindingFlags.Instance | BindingFlags.NonPublic) == null && type.GetMethod("buttonClose_Click", BindingFlags.Instance | BindingFlags.NonPublic) == null, name + " Close handlers removed");
                string? root = name is "MyBorrowedBooksForm" or "LeaderboardsForm" ? "designRoot" : name is "ReturnBooks" or "ReceiptForm" ? "rootLayout" : null;
                if (root != null) Check(((TableLayoutPanel)Field(page, root)!).RowCount == (name == "MyBorrowedBooksForm" ? 4 : 2), name + " does not reserve a Close-only footer row");
                string[] actions = name switch
                {
                    "BookManagement" => new[] { "btnAdd", "btnUpdate", "btnDelete", "btnClear" },
                    "BorrowingForm" => new[] { "btnBorrow", "btnClear" },
                    "StudentManagementForm" => new[] { "btnAdd", "btnUpdate", "btnDelete" },
                    "UnavailableBooksForm" => new[] { "btnRestore" },
                    _ => Array.Empty<string>()
                };
                foreach (string action in actions) Check(Desc(page).Any(c => c.Name == action), name + " preserves " + action);
            }
            using var student = new StudentDashboard(); using var staff = new LibrarianDashboard();
            Check(student.WindowState == FormWindowState.Maximized && staff.WindowState == FormWindowState.Maximized, "Both Designer defaults specify maximized startup");
            Check(Desc(student).Any(c => c.Name == "mainContentHost") && Desc(staff).Any(c => c.Name == "mainContentHost"), "Both permanent Designer hosts remain");
        }
        finally { LicenseManager.CurrentContext = context; }
    }
    static void LoginChecks()
    {
        foreach (string role in new[] { "Student", "Librarian", "Admin" })
        {
            using var login = new Form1 { Opacity = 0, ShowInTaskbar = false }; Form? dashboard = null;
            Call(login, "AttachStudentDashboardFactory", (Func<AuthenticatedAccount, StudentDashboard>)(account => (StudentDashboard)(dashboard = new StudentDashboard(account.UserID, account.FullName) { Opacity = 0, ShowInTaskbar = false })));
            Call(login, "AttachLibrarianDashboardFactory", (Func<AuthenticatedAccount, LibrarianDashboard>)(account => (LibrarianDashboard)(dashboard = new LibrarianDashboard(account.UserID, account.FullName) { Opacity = 0, ShowInTaskbar = false })));
            login.Show(); Pump(); ((ILoginView)login).OpenDashboard(new AuthenticatedAccount(37, "Library Member", role)); Pump();
            Check(dashboard != null && dashboard.Visible && !login.Visible, role + " opens the dashboard and hides login");
            Check(dashboard!.WindowState == FormWindowState.Maximized, role + " remains maximized after Load/Shown");
            Check(dashboard.GetType().Name == (role == "Student" ? "StudentDashboard" : "LibrarianDashboard"), role + " routing preserved");
            Check((int)Field(dashboard, "userID")! == 37, role + " identity preserved");
            Rectangle area = Screen.FromControl(dashboard).WorkingArea;
            Check(dashboard.Width >= area.Width && dashboard.Height >= area.Height, role + " fills monitor work area");
            foreach (string destination in role == "Student" ? new[] { "Loans", "Leaderboards" } : new[] { "Books", "Borrowing", "Returns", "Students", "Receipts", "Archives", "Rankings" })
            {
                Navigate(dashboard, destination); var page = (Form)Field(dashboard, "_currentContent")!;
                Check(!page.TopLevel && page.Visible && page.CancelButton == null, destination + " remains an embedded page without a Close shortcut");
                Check(!Desc(page).Any(c => c.Name is "btnClose" or "buttonClose"), destination + " runtime has no Close control");
                typeof(Form).GetMethod("ProcessDialogKey", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(page, new object[] { Keys.Escape }); Pump();
                Check(!page.IsDisposed && page.Visible && dashboard.WindowState == FormWindowState.Maximized, destination + " Escape leaves the dashboard/page open and maximized");
            }
            dashboard.Close(); Pump(); Check(login.Visible, role + " dashboard window close returns to login"); login.Close();
        }
    }
}
