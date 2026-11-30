namespace Library_Management_System_v0._1.Domain;

public sealed class ArchiveOperationException(string message) : Exception(message);

public enum ArchiveEntity
{
    Student,
    Book
}
