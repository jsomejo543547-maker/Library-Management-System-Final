namespace Library_Management_System_v0._1.Services;

internal static class InputValidation
{
    // Lengths come from the inspected existing SQL schema, in Unicode characters.
    internal static string Text(string? value, int maximum, string label)
    {
        string text = value?.Trim() ?? string.Empty;
        if (text.Length == 0) throw new ArgumentException($"{label} is required.");
        if (text.Length > maximum) throw new ArgumentException($"{label} must be {maximum} characters or fewer.");
        return text;
    }

    internal static void Password(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("A password cannot be empty or contain only spaces.");
        if (value.Length > 32767) throw new ArgumentException("The password is too long.");
    }

    internal static void Book(Domain.Book book)
    {
        ArgumentNullException.ThrowIfNull(book);
        Text(book.BookID, 50, "Book ID"); Text(book.Title, 500, "Title");
        Text(book.Author, 250, "Author"); Text(book.Category, 100, "Category");
        if (book.Quantity <= 0) throw new ArgumentException("Quantity must be a whole number greater than 0.");
    }

    internal static void DueDate(DateTime dueDate)
    {
        if (dueDate.Date < DateTime.Today) throw new ArgumentException("The due date cannot be before today.");
    }
}
