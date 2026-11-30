namespace Library_Management_System_v0._1.Views;

public interface IViewBookView
{
    void ShowBookDetails(string bookId, string title, string author, string category, string summary, int availableCopies, int totalCopies);
    void ShowBookUnavailable();
}
