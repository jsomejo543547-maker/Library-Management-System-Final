using System.ComponentModel;
using Library_Management_System_v0._1.ViewModels;
namespace Library_Management_System_v0._1.Controls;

/// <summary>Shared Designer-defined visual surface; records reuse their existing cards and native handles.</summary>
public partial class StudentCatalogSurface : UserControl
{
    private bool likedScreen, loading, savingLike, categoriesLoaded;
    private int studentId;
    private string searchTerm="",mode="grid",feedback="";
    private string? category;
    private (string Search,string? Category)? loadingFilter;
    private StudentDashboardPresenter? presenter;
    private FormDataRefresh? updates;
    private IReadOnlyList<BookCatalogItemViewModel> books=Array.Empty<BookCatalogItemViewModel>();
    private readonly Dictionary<string,BookCatalogCard> cards=new(StringComparer.Ordinal);
    private readonly Dictionary<string,BookCatalogRow> rows=new(StringComparer.Ordinal);
    private System.Windows.Forms.Timer? searchDelay;
    public event EventHandler<StudentCollectionNavigationEventArgs>? NavigationRequested;
    public event EventHandler<BookIdEventArgs>? BookViewRequested;
    public StudentCatalogSurface(){InitializeComponent();}
    [DefaultValue(false),Category("Appearance")]
    public bool IsLikedScreen
    {
        get=>likedScreen;set
        {
            likedScreen=value;float scale=designBook1.Width/188F;
            lblHeading.Text=likedScreen?"Liked books":"Book catalog";lblEyebrow.Text=likedScreen?"YOUR SHELF":"BROWSE AND BORROW";
            lblSubtitle.Text=likedScreen?"Books you saved for later. Click a cover or title for details.":"Find your next read. Click a cover or title for details.";
            searchSurface.Visible=modeLayout.Visible=flowCategories.Visible=!likedScreen;
            mainLayout.RowStyles[2].Height=likedScreen?0:62F*scale;
            toolbar.ColumnStyles[0].Width=likedScreen?0:100F;toolbar.ColumnStyles[2].Width=likedScreen?0:94F*scale;
            foreach(var card in DesignCards){card.ShelfStyle=likedScreen;card.IsLiked=likedScreen||card==designBook2;card.Height=(int)((likedScreen?326:374)*scale);}
        }
    }
    private BookCatalogCard[] DesignCards=>new[]{designBook1,designBook2,designBook3,designBook4};
    internal int StudentId=>studentId;
    internal string SearchTerm=>searchTerm;
    internal string? SelectedCategory=>likedScreen?null:category;
    internal BookCatalogItemViewModel? FindLoadedBook(string id)=>books.FirstOrDefault(book=>book.BookID==id);
    internal void AttachPresenter(StudentDashboardPresenter value)=>presenter=value;
    internal void ConfigureSession(Form owner,int id,string name)
    {
        studentId=id;
        lblToday.Text=DateTime.Today.ToString("MMM d, yyyy");
        if(LicenseManager.UsageMode==LicenseUsageMode.Designtime||DesignMode)return;
        foreach(var card in DesignCards)card.Visible=false;chipCategoryTemplate.Visible=false;
        emptyState.Visible=true;emptyState.BringToFront();lblEmptyTitle.Text="Loading books…";lblEmptyText.Text="Your library will appear here.";btnBrowse.Visible=false;
        searchDelay=new System.Windows.Forms.Timer{Interval=280};searchDelay.Tick+=async(_,_)=>{searchDelay.Stop();await RequestSearchAsync();};
        Disposed+=(_,_)=>searchDelay.Dispose();
        updates=new FormDataRefresh(owner,LibraryData.Books|LibraryData.Loans|LibraryData.Activity,LoadAsync,
            changes=>{if((changes&LibraryData.Books)!=0)categoriesLoaded=false;},disableContent:false);
    }
    internal bool HasPendingWrite => savingLike;
    internal Task RefreshContentAsync() => updates?.RefreshAsync() ?? Task.CompletedTask;
    internal async Task LoadAsync()
    {
        if(presenter is null||updates is null)return;
        loading=true;SetLikeEnabled();lblStatus.Text="Loading your library…";lblToday.Text=DateTime.Today.ToString("MMM d, yyyy");
        try
        {
            if(!likedScreen&&!categoriesLoaded){await presenter.LoadCategoriesAsync(updates.Token);categoriesLoaded=true;}
            loadingFilter=(searchTerm,SelectedCategory);await presenter.LoadBooksAsync(updates.Token);
            lblStatus.Text=feedback.Length>0?feedback:"Click a cover or title for details. Likes are saved to your account.";
        }
        catch
        {
            lblStatus.Text="Unable to refresh. Previously loaded books are retained.";
            if(books.Count==0){lblEmptyTitle.Text="Books are currently unavailable";lblEmptyText.Text="Return to this window to try again.";}
            throw;
        }
        finally{loading=false;loadingFilter=null;SetLikeEnabled();}
    }
    internal void SetCategories(IReadOnlyList<string> categories)
    {
        using var redraw=new ControlRedrawScope(this);
        var values=categories.Where(c=>!string.IsNullOrWhiteSpace(c)).Distinct(StringComparer.Ordinal).ToArray();
        if(category is not null&&!values.Contains(category,StringComparer.Ordinal))category=null;
        var existing=flowCategories.Controls.OfType<Chip>().Where(c=>c!=chipAll&&c!=chipCategoryTemplate).ToArray();
        flowCategories.SuspendLayout();
        try
        {
            foreach(var chip in existing.Where(c=>!values.Contains((string)c.Tag!,StringComparer.Ordinal))){flowCategories.Controls.Remove(chip);chip.Dispose();}
            chipCategoryTemplate.Visible=false;
            for(int i=0;i<values.Length;i++)
            {
                string value=values[i];var chip=existing.FirstOrDefault(c=>string.Equals(c.Tag as string,value,StringComparison.Ordinal));
                if(chip is null){chip=new Chip{Text=value,Tag=value,Font=chipAll.Font,Margin=chipAll.Margin,Height=chipAll.Height};chip.Click+=Category_Click;screenTip.SetToolTip(chip,value);flowCategories.Controls.Add(chip);}
                if(flowCategories.Controls.GetChildIndex(chip)!=i+2)flowCategories.Controls.SetChildIndex(chip,i+2);
            }
            UpdateChips();
        }
        finally{flowCategories.ResumeLayout(true);}
    }
    private void UpdateChips()
    {
        foreach(var chip in flowCategories.Controls.OfType<Chip>())
        {
            if(chip==chipCategoryTemplate)continue;chip.Active=chip==chipAll?category is null:Equals(chip.Tag,category);
            chip.Width=Math.Min(Math.Max(chipAll.Width,TextRenderer.MeasureText(chip.Text,chip.Font).Width+(int)(28F*DeviceDpi/96F)),Math.Max(chipAll.Width,flowCategories.ClientSize.Width-24));
        }
    }
    internal void ShowBooks(IReadOnlyList<BookCatalogItemViewModel> records)
    {
        if(loadingFilter is {} filter&&(filter.Search!=searchTerm||filter.Category!=SelectedCategory))return;
        books=records;RenderBooks();
    }
    private IEnumerable<BookCatalogItemViewModel> VisibleBooks()
    {
        IEnumerable<BookCatalogItemViewModel> values=likedScreen?books.Where(b=>b.IsLiked):books;
        return sortBox.SelectedIndex switch{1=>values.OrderByDescending(b=>b.Likes).ThenBy(b=>b.Title).ThenBy(b=>b.BookID),2=>values.OrderByDescending(b=>b.Views).ThenBy(b=>b.Title).ThenBy(b=>b.BookID),3=>values.OrderByDescending(b=>b.AvailableQuantity>0).ThenBy(b=>b.Title).ThenBy(b=>b.BookID),_=>values.OrderBy(b=>b.Title,StringComparer.CurrentCultureIgnoreCase).ThenBy(b=>b.BookID)};
    }
    private void RenderBooks()
    {
        using var redraw=new ControlRedrawScope(this);
        foreach(var template in DesignCards)template.Visible=false;
        var visible=VisibleBooks().ToArray();var ids=books.Select(b=>b.BookID).ToHashSet(StringComparer.Ordinal);
        Point scroll=flowBooks.AutoScrollPosition;bool hadFocus=flowBooks.ContainsFocus;
        string focusId=cards.Values.FirstOrDefault(c=>c.ContainsFocus)?.BookID??rows.Values.FirstOrDefault(c=>c.ContainsFocus)?.BookID??"";
        flowBooks.SuspendLayout();
        try
        {
            foreach(var id in cards.Keys.Where(id=>!ids.Contains(id)).ToArray()){var card=cards[id];flowBooks.Controls.Remove(card);card.Dispose();cards.Remove(id);}
            foreach(var id in rows.Keys.Where(id=>!ids.Contains(id)).ToArray()){var row=rows[id];flowBooks.Controls.Remove(row);row.Dispose();rows.Remove(id);}
            var visibleIds=visible.Select(b=>b.BookID).ToHashSet(StringComparer.Ordinal);
            foreach(var c in cards.Values){bool show=(likedScreen||mode!="list")&&visibleIds.Contains(c.BookID);if(c.Visible!=show)c.Visible=show;}
            foreach(var r in rows.Values){bool show=!likedScreen&&mode=="list"&&visibleIds.Contains(r.BookID);if(r.Visible!=show)r.Visible=show;}
            int index=4;
            foreach(var book in visible)
            {
                Control item;
                if(!likedScreen&&mode=="list")
                {
                    if(!rows.TryGetValue(book.BookID,out var row))
                    {
                        row=new BookCatalogRow{Visible=false};ScaleLikeTemplate(row);row.LikeRequested+=Item_Like;row.ViewRequested+=Item_View;rows.Add(book.BookID,row);flowBooks.Controls.Add(row);
                    }
                    row.BindBook(book,!loading&&!savingLike);item=row;
                }
                else
                {
                    if(!cards.TryGetValue(book.BookID,out var card))
                    {
                        card=new BookCatalogCard{Visible=false};ScaleLikeTemplate(card);card.ShelfStyle=likedScreen;card.Size=designBook1.Size;card.LikeRequested+=Item_Like;card.ViewRequested+=Item_View;cards.Add(book.BookID,card);flowBooks.Controls.Add(card);
                    }
                    card.CoverColor=BookCoverPalette.ForCategory(book.Category);card.BindBook(book);card.SetLikeEnabled(!loading&&!savingLike);item=card;
                }
                if(flowBooks.Controls.GetChildIndex(item)!=index)flowBooks.Controls.SetChildIndex(item,index);index++;item.Visible=true;
            }
            ResizeRecords();
        }
        finally{flowBooks.ResumeLayout(true);}
        flowBooks.AutoScrollPosition=new Point(-scroll.X,-scroll.Y);
        if(hadFocus&&!flowBooks.ContainsFocus){if(cards.TryGetValue(focusId,out var focused)&&focused.Visible)focused.SelectNextControl(null,true,true,false,false);else if(rows.TryGetValue(focusId,out var focusedRow)&&focusedRow.Visible)focusedRow.SelectNextControl(null,true,true,false,false);}
        lblCount.Text=$"{visible.Length:N0} {(visible.Length==1?"book":"books")}";emptyState.Visible=visible.Length==0;flowBooks.Visible=visible.Length>0;
        lblEmptyTitle.Text=likedScreen?"No liked books yet":"No books found";lblEmptyText.Text=likedScreen?"Books you like will appear here.":"Try a different title, author, category, or keyword.";btnBrowse.Visible=likedScreen;
        if(emptyState.Visible)emptyState.BringToFront();
        btnGrid.FillColor=mode=="grid"?Color.FromArgb(128,0,32):Color.White;btnGrid.ForeColor=mode=="grid"?Color.White:Color.FromArgb(128,0,32);
        btnList.FillColor=mode=="list"?Color.FromArgb(128,0,32):Color.White;btnList.ForeColor=mode=="list"?Color.White:Color.FromArgb(128,0,32);
    }
    private void ScaleLikeTemplate(Control control)
    {
        float scale=DeviceDpi/96F;if(Math.Abs(scale-1F)>.01F)control.Scale(new SizeF(scale,scale));
        control.Margin=new Padding(0,0,(int)(18*scale),(int)(20*scale));
    }
    private void ResizeRecords()
    {
        if(flowBooks is null)return;int width=Math.Max(1,flowBooks.ClientSize.Width-SystemInformation.VerticalScrollBarWidth);
        foreach(var row in rows.Values)row.Width=width;
    }
    private string ItemId(object? sender)=>sender switch{BookCatalogCard c=>c.BookID,BookCatalogRow r=>r.BookID,_=>string.Empty};
    private async void Item_Like(object? sender,EventArgs e)=>await ToggleLikeAsync(ItemId(sender));
    private void Item_View(object? sender,EventArgs e)=>OpenBook(ItemId(sender));
    private void OpenBook(string id){if(books.Any(b=>b.BookID==id))BookViewRequested?.Invoke(this,new BookIdEventArgs(id));}
    private async Task ToggleLikeAsync(string id)
    {
        var book=books.FirstOrDefault(b=>b.BookID==id);if(book is null||presenter is null||updates is null||updates.IsBusy)return;
        savingLike=true;SetLikeEnabled();
        try{await updates.RunAsync(()=>book.IsLiked?presenter.UnlikeAsync(id,updates.Token):presenter.LikeAsync(id,updates.Token),writes:true);}
        finally{savingLike=false;SetLikeEnabled();}
    }
    private void SetLikeEnabled(){foreach(var card in cards.Values)card.SetLikeEnabled(!loading&&!savingLike);foreach(var row in rows.Values)row.SetLikeEnabled(!loading&&!savingLike);}
    internal void ShowLikeResult(bool success,string message){feedback=message;lblStatus.Text=message;lblStatus.ForeColor=success?Color.FromArgb(125,85,96):Color.FromArgb(179,38,30);}
    private async Task RequestSearchAsync(){searchTerm=txtSearch.Text.Trim();feedback="";if(updates is not null)await updates.RefreshAsync();}
    private void Search_TextChanged(object? sender,EventArgs e){if(likedScreen||updates is null)return;searchDelay?.Stop();searchDelay?.Start();}
    private async void Search_KeyDown(object? sender,KeyEventArgs e){if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;searchDelay?.Stop();await RequestSearchAsync();}}
    private async void Category_Click(object? sender,EventArgs e){if(sender is not Chip chip)return;category=chip==chipAll?null:chip.Tag as string;feedback="";UpdateChips();if(updates is not null)await updates.RefreshAsync();}
    private void Sort_Changed(object? sender,EventArgs e){if(flowBooks is not null&&books.Count>0)RenderBooks();}
    private void Mode_Click(object? sender,EventArgs e){if(sender is Control{Tag:string value}){mode=value;RenderBooks();}}
    private void Surface_SizeChanged(object? sender,EventArgs e){if(flowCategories is not null)UpdateChips();ResizeRecords();}
    private void Books_SizeChanged(object? sender,EventArgs e)=>ResizeRecords();
    private void Browse_Click(object? sender,EventArgs e)=>NavigationRequested?.Invoke(this,new(StudentCollectionDestination.Catalog));
}

public sealed class BookIdEventArgs(string bookId) : EventArgs { public string BookID { get; }=bookId; }

public enum StudentCollectionDestination { Dashboard, Catalog, Loans, LikedBooks, Leaderboards, Logout }
public sealed class StudentCollectionNavigationEventArgs(StudentCollectionDestination destination) : EventArgs
{ public StudentCollectionDestination Destination { get; }=destination; }


