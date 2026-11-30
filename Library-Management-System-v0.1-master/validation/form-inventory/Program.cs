using System.ComponentModel;
using System.ComponentModel.Design;
using System.Reflection;
using System.Text.Json;
using Library_Management_System_v0._1.Forms.Catalog;

static class Program
{
    static IEnumerable<Control> Desc(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            yield return child;
            foreach (var nested in Desc(child)) yield return nested;
        }
    }

    [STAThread]
    static int Main(string[] args)
    {
        Application.SetHighDpiMode(args.Contains("--native") ? HighDpiMode.SystemAware : HighDpiMode.DpiUnaware);
        Application.EnableVisualStyles();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Exception? callbackFailure = null;
        Application.ThreadException += (_, e) => callbackFailure ??= e.Exception;
        var results = new List<object>();
        var assembly = typeof(StudentDashboard).Assembly;
        int checks = 0;
        var originalContext = LicenseManager.CurrentContext;
        int outcome = 1;
        using var driver = new Form { Opacity = 0, ShowInTaskbar = false };
        driver.Shown += (_, _) => driver.BeginInvoke(new Action(() =>
        {
        try
        {
            LicenseManager.CurrentContext = new DesigntimeLicenseContext();
            var types = assembly.GetTypes().Where(t => !t.IsAbstract &&
                (t.IsSubclassOf(typeof(Form)) || t.IsSubclassOf(typeof(UserControl))) &&
                t.GetConstructor(Type.EmptyTypes) != null).OrderBy(t => t.FullName);
            foreach (var type in types)
            {
                using var control = (Control)Activator.CreateInstance(type)!;
                var descendants = Desc(control).ToArray();
                bool logicBase = type.Name == "StudentCollectionForm";
                if (descendants.Length == 0 && !logicBase)
                    throw new InvalidOperationException($"No static design in {type.FullName}.");
                checks++;
                var fonts = descendants.Where(c => c.Font is null).ToArray();
                if (fonts.Length != 0) throw new InvalidOperationException("Missing font: " + type.Name);
                checks++;
                if (control is Form form && !logicBase)
                {
                    foreach (var size in new[] { new Size(1366, 768), new Size(1600, 900), new Size(1920, 1080) })
                    {
                        form.WindowState = FormWindowState.Normal;
                        form.Size = size;
                        form.PerformLayout();
                        foreach (var child in descendants)
                            if (child.Width < 0 || child.Height < 0)
                                throw new InvalidOperationException("Invalid geometry: " + type.Name + "/" + child.Name);
                        using var bitmap = new Bitmap(form.ClientSize.Width, form.ClientSize.Height);
                        form.DrawToBitmap(bitmap, form.ClientRectangle);
                        checks++;
                    }
                }
                results.Add(new { Type = type.FullName, Descendants = descendants.Length, LogicalBase = logicBase, control.DeviceDpi });
                control.Dispose();
                Application.DoEvents();
                if (callbackFailure is not null) throw callbackFailure;
            }
            outcome = 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); outcome = 1; }
        finally { driver.Close(); }
        }));
        Application.Run(driver);
        driver.Dispose();
        LicenseManager.CurrentContext = originalContext;
        if (callbackFailure is not null) { Console.Error.WriteLine(callbackFailure); return 1; }
        if (outcome == 0)
            Console.WriteLine(JsonSerializer.Serialize(new { Status = "PASS", Checks = checks, Results = results }, new JsonSerializerOptions { WriteIndented = true }));
        return outcome;
    }
}
