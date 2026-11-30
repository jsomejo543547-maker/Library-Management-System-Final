using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Reflection;
using Library_Management_System_v0._1.Controls;
using Library_Management_System_v0._1.Forms.Reporting;
using Library_Management_System_v0._1.Presenters;
using Library_Management_System_v0._1.Services;
using Library_Management_System_v0._1.ViewModels;
using Library_Management_System_v0._1.Views;

static class Program
{
    static readonly string Out = OutputDirectory();
 static string OutputDirectory() { string path=Path.Combine(AppContext.BaseDirectory,"evidence"); Directory.CreateDirectory(path); return path; }
    static readonly string Pdf=Path.Combine(Out,"borrowing-receipt-print-check.pdf");
    static readonly Type Doc=typeof(ReceiptForm).Assembly.GetType("Library_Management_System_v0._1.Printing.ReceiptPrintDocument")!;
    static readonly Type Renderer=typeof(ReceiptForm).Assembly.GetType("Library_Management_System_v0._1.Printing.ReceiptPrintRenderer")!;
    static int checks;
    static object? Property(object o,string name)=>o.GetType().GetProperty(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)!.GetValue(o);
    static void Set(object o,string name,object? value)=>o.GetType().GetProperty(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)!.SetValue(o,value);
    static T Field<T>(object o,string name)=>(T)o.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(o)!;
    static object? Call(object o,string name,params object?[] args)=>o.GetType().GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(o,args);
    static object Static(string name,params object?[] args)=>Renderer.GetMethod(name,BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,args)!;
    static void Check(bool pass,string message){if(!pass)throw new Exception(message);checks++;}
    static void Wait(Task task){for(int i=0;i<300&&!task.IsCompleted;i++){Application.DoEvents();Thread.Sleep(10);}Check(task.IsCompleted,"Asynchronous operation completes");task.GetAwaiter().GetResult();}
    static PrintDocument Document(ReceiptRecordViewModel receipt){var doc=(PrintDocument)Activator.CreateInstance(Doc,true)!;Set(doc,"Receipt",receipt);return doc;}
    static readonly ReceiptRecordViewModel Normal=new(){BorrowID=5,BookID="PRINT-CHECK-3",Title="Print layout verification",StudentName="Sample reader - print check",BorrowDate=new(2026,10,22),DueDate=new(2026,10,29),Status="Borrowed"};
    static ReceiptRecordViewModel Long(string title)=>new(){BorrowID=7142,BookID="PRINT-CHECK-LONG",Title=title,StudentName="José Maria Alexandra del Rosario de la Cruz - a deliberately long verification name",BorrowDate=new(2026,10,22),DueDate=new(2026,10,29),Status="Borrowed"};
    [STAThread]static int Main(string[] args)
    {
        Application.SetHighDpiMode(HighDpiMode.SystemAware);Application.EnableVisualStyles();
        try
        {
            if(args.Contains("--pdf")){PrintPdf();return 0;}
            Geometry();FormBinding();
            Render("a4-color",210,297,300,true,Normal);
            Render("80mm-color",80,120,203,true,Normal);
            Render("58mm-mono",58,150,203,false,Normal);
            Render("long-80mm",80,140,300,true,Long("A study of library systems, information architecture, cataloging and circulation with a long title that must wrap without ellipses"));
            Render("long-58mm",58,120,203,false,Long(string.Join(" ",Enumerable.Repeat("Long title verification without lost words",30))));
            Render("unbroken-58mm",58,120,300,false,Long(new string('W',210)+" café José"));
            Preview("preview-a4",827,1169,true,Normal);
            Preview("preview-80mm",315,472,true,Normal);
            Preview("preview-58mm-mono",228,591,false,Normal);
            Preview("preview-repeat",827,1169,true,Normal);
            RepeatedJobs();
            string result=$"PASS: {checks} assertions. Real receipt form fresh-read binding, print snapshot/reset/disposal and Designer construction; physical point layout; A4/80mm/58mm; long/unbroken text and pagination; color/monochrome; printable bounds; real PreviewPrintController using Microsoft Print to PDF. No SQL access, no database writes, no physical printing.\n";
            Console.WriteLine(result);File.WriteAllText(Path.Combine(Out,"results.txt"),result);return 0;
        }
        catch(Exception ex){Console.WriteLine(ex);File.WriteAllText(Path.Combine(Out,"failure.txt"),ex.ToString());return 1;}
    }
    static void Geometry()
    {
        var bounds=(RectangleF)Static("GetPrintableBounds",new Rectangle(12,12,803,1145),new RectangleF(25,30,770,1100));
        Check(Math.Abs(bounds.X-18.5F)<0.01F&&Math.Abs(bounds.Y-22.1F)<0.01F,"Asymmetric hardware margins respected");
        Check(bounds.Right<795*.72F&&bounds.Bottom<1130*.72F,"Outline stays inside hardware print bounds");
        bool rejected=false;try{Static("GetPrintableBounds",new Rectangle(100,100,10,10),new RectangleF(0,0,200,200));}catch(TargetInvocationException ex)when(ex.InnerException is InvalidOperationException){rejected=true;}Check(rejected,"Unreadably small printable area rejected");
        using var bitmap=new Bitmap(100,100);using var g=Graphics.FromImage(bitmap);g.PageUnit=GraphicsUnit.Pixel;g.TranslateTransform(3,7);
        object layout=Static("CreateLayout",g,Normal,"Student library",210F);
        Check(g.PageUnit==GraphicsUnit.Pixel&&g.Transform.Elements[4]==3&&g.Transform.Elements[5]==7,"Measurement restores caller graphics state");
        rejected=false;try{Static("DrawPage",g,layout,new RectangleF(0,0,210,70),0,true);}catch(TargetInvocationException ex)when(ex.InnerException is InvalidOperationException){rejected=true;}Check(rejected,"Short paper fails rather than looping or clipping");
        Check(g.PageUnit==GraphicsUnit.Pixel&&g.Transform.Elements[4]==3,"Failed drawing restores graphics state");
        using var doc=Document(Normal);Call(doc,"OnBeginPrint",new PrintEventArgs());Set(doc,"Receipt",Long("A later selection"));Check(ReferenceEquals(Field<ReceiptRecordViewModel>(doc,"receipt"),Normal),"Job uses frozen selected-record snapshot");
        Call(doc,"OnEndPrint",new PrintEventArgs());Check(Field<object?>(doc,"receipt")==null&&Field<int>(doc,"nextItem")==0,"Job state released at end");
        Call(doc,"OnBeginPrint",new PrintEventArgs());Check(Field<int>(doc,"nextItem")==0,"Repeated preview/print starts on first item");Call(doc,"OnEndPrint",new PrintEventArgs());
    }
    static void FormBinding()
    {
        using var form=new ReceiptForm();var service=new FixtureService();Call(form,"AttachPresenter",new ReceiptPresenter(form,service));
        ((IReceiptView)form).BindBorrowRecords(new[]{Normal},null);var combo=Field<RoundedComboBox>(form,"cmbBorrowRecord");combo.SelectedValue=5;
        var card=Field<ReceiptPaper>(form,"receiptPaper");var doc=Field<PrintDocument>(form,"printDocument");Check(card.ReceiptNo=="BR-0005"&&card.BookTitle==Normal.Title,"On-screen selected receipt unchanged");
        Check(ReferenceEquals(Property(doc,"Receipt"),Normal),"Card and document initially bind the same record");
        Wait((Task<bool>)Call(form,"LoadSelectedReceipt")!);Check(service.LastId==5&&service.Reads==1,"Existing fresh receipt read keeps exact BorrowID");
        Check(card.BookTitle==service.Fresh.Title&&ReferenceEquals(Property(doc,"Receipt"),service.Fresh),"Fresh SQL-result adapter updates both card and print snapshot");
        combo.SelectedIndex=-1;Check(Property(doc,"Receipt")==null&&!Field<Control>(form,"btnPrint").Enabled,"Clearing selection cannot print stale data");
        bool rejected=false;try{Call(doc,"OnBeginPrint",new PrintEventArgs());}catch(TargetInvocationException ex)when(ex.InnerException is InvalidOperationException){rejected=true;}Check(rejected,"Missing selected record cannot start a print job");
        bool disposed=false;doc.Disposed+=(_,_)=>disposed=true;form.Dispose();Check(disposed,"Form disposes print resources");
        var old=LicenseManager.CurrentContext;LicenseManager.CurrentContext=new DesigntimeLicenseContext();try{using var design=new ReceiptForm();Check(Field<ReceiptPaper>(design,"receiptPaper")!=null&&Field<Control>(design,"btnPreview")!=null,"Permanent receipt design still constructs at design time");}finally{LicenseManager.CurrentContext=old;}
    }
    static void Render(string name,float mmWidth,float mmHeight,int dpi,bool color,ReceiptRecordViewModel record)
    {
        float pageWidth=mmWidth*72/25.4F,pageHeight=mmHeight*72/25.4F;
        var area=new RectangleF(9,9,pageWidth-18,pageHeight-18);float width=Math.Min(area.Width,80*72/25.4F);
        using var measure=new Bitmap(100,100);measure.SetResolution(dpi,dpi);using var mg=Graphics.FromImage(measure);
        object layout=Static("CreateLayout",mg,record,"Student library",width);
        var items=((IEnumerable)Property(layout,"Items")!).Cast<object>().ToArray();
        string values=string.Concat(items.Select(i=>(string)Property(i,"Text")!));string Compact(string text)=>string.Concat(text.Where(c=>!char.IsWhiteSpace(c)));
        Check(Compact(values).Contains(Compact(record.Title)),"Full title is retained without ellipsis: "+name);Check(Compact(values).Contains(Compact(record.StudentName)),"Full student name retained: "+name);
        Check((bool)Property(layout,"Stacked")== (width<180),"Narrow stock uses readable stacked facts");
        int next=0,page=0;do
        {
            using var bitmap=new Bitmap((int)Math.Ceiling(pageWidth/72*dpi),(int)Math.Ceiling(pageHeight/72*dpi));bitmap.SetResolution(dpi,dpi);using var graphics=Graphics.FromImage(bitmap);graphics.Clear(Color.White);
            object drawn=Static("DrawPage",graphics,layout,area,next,color);int end=(int)Property(drawn,"NextItem")!;var card=(RectangleF)Property(drawn,"CardBounds")!;
            Check(end>next&&end<=items.Length,"Pagination makes bounded progress: "+name);Check(area.Contains(card),"Receipt card stays within printable area: "+name);
            Check(graphics.PageUnit==GraphicsUnit.Display,"Drawing restores page units");
            if(!color){bool gray=true;for(int y=0;y<bitmap.Height&&gray;y+=3)for(int x=0;x<bitmap.Width;x+=3){var c=bitmap.GetPixel(x,y);if(c.R!=c.G||c.G!=c.B){gray=false;break;}}Check(gray,"Monochrome receipt contains no color accents");}
            bitmap.Save(Path.Combine(Out,$"{name}-{++page}.png"));next=end;Check(page<100,"No endless page loop");
        }while(next<items.Length);
        Console.WriteLine($"{name}: {page} page(s), width {width:F2}pt, {items.Length} layout items at {dpi} dpi");
    }
    static void Preview(string name,int width,int height,bool color,ReceiptRecordViewModel record)
    {
        using var doc=Document(record);doc.PrinterSettings.PrinterName="Microsoft Print to PDF";Check(doc.PrinterSettings.IsValid,"Virtual printer available");
        doc.DefaultPageSettings.PaperSize=new PaperSize(name,width,height);doc.DefaultPageSettings.Color=color;var controller=new PreviewPrintController{UseAntiAlias=true};doc.PrintController=controller;doc.Print();
        var pages=controller.GetPreviewPageInfo();Check(pages.Length==1,"Compact receipt fits selected preview page: "+name);
        foreach(var page in pages)
        {
            Check(page.PhysicalSize.Width==width&&page.PhysicalSize.Height==height,"Preview preserves selected paper dimensions");
            using var image=page.Image;Check(image is Metafile,"Preview remains vector-based");using var bitmap=new Bitmap(width*2,height*2);using var graphics=Graphics.FromImage(bitmap);graphics.Clear(Color.White);graphics.DrawImage(image,new Rectangle(0,0,bitmap.Width,bitmap.Height));bitmap.Save(Path.Combine(Out,name+".png"));
        }
    }
    static void PrintPdf()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Pdf)!);using var doc=Document(Normal);doc.PrinterSettings.PrinterName="Microsoft Print to PDF";
        doc.DefaultPageSettings.PaperSize=doc.PrinterSettings.PaperSizes.Cast<PaperSize>().First(p=>p.Kind==PaperKind.A4);doc.DefaultPageSettings.Color=true;doc.PrintController=new StandardPrintController();
        doc.PrinterSettings.PrintToFile=true;doc.PrinterSettings.PrintFileName=Pdf;doc.Print();for(int i=0;i<100&&(!File.Exists(Pdf)||new FileInfo(Pdf).Length<1000);i++)Thread.Sleep(100);
        Check(File.Exists(Pdf)&&new FileInfo(Pdf).Length>1000,"Virtual print produced PDF");Console.WriteLine("PASS: actual PrintDocument -> Microsoft Print to PDF. "+Pdf);
    }
    static void RepeatedJobs()
    {
        using var doc=Document(Long(string.Join(" ",Enumerable.Repeat("A long receipt title for real preview pagination",30))));doc.PrinterSettings.PrinterName="Microsoft Print to PDF";
        doc.DefaultPageSettings.PaperSize=new PaperSize("58mm",228,472);doc.DefaultPageSettings.Color=false;
        var first=new PreviewPrintController();doc.PrintController=first;doc.Print();var pages=first.GetPreviewPageInfo();Check(pages.Length>1&&pages.Length<100,"Real controller paginates a long narrow receipt");
        for(int i=0;i<pages.Length;i++){using var image=pages[i].Image;using var bitmap=new Bitmap(456,944);using var graphics=Graphics.FromImage(bitmap);graphics.Clear(Color.White);graphics.DrawImage(image,new Rectangle(0,0,456,944));bitmap.Save(Path.Combine(Out,$"preview-long-58mm-{i+1}.png"));}
        Set(doc,"Receipt",Normal);var second=new PreviewPrintController();doc.PrintController=second;doc.Print();pages=second.GetPreviewPageInfo();Check(pages.Length==1&&doc.DocumentName=="Borrowing receipt BR-0005","Same document resets pages and selected record for a new job");foreach(var page in pages)page.Image.Dispose();
    }
    sealed class FixtureService:IReceiptService
    {
        internal int Reads,LastId;
        internal ReceiptRecordViewModel Fresh=new(){BorrowID=5,BookID="PRINT-CHECK-3",Title="Fresh receipt verification",StudentName=Normal.StudentName,BorrowDate=Normal.BorrowDate,DueDate=Normal.DueDate,Status="Borrowed"};
        public Task<IReadOnlyList<ReceiptRecordViewModel>> GetBorrowingRecordsAsync(CancellationToken token)=>Task.FromResult<IReadOnlyList<ReceiptRecordViewModel>>(new[]{Normal});
        public async Task<ReceiptRecordViewModel?> GetReceiptAsync(int id,CancellationToken token){Reads++;LastId=id;await Task.Delay(20,token);return Fresh;}
    }
}
