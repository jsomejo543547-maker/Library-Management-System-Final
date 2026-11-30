using Library_Management_System_v0._1.ViewModels;
namespace Library_Management_System_v0._1.Repositories;
public sealed record StudentHomeLikes(long Count, IReadOnlyList<BookCatalogItemViewModel> Recent);
public interface IStudentHomeLikesRepository
{
    Task<StudentHomeLikes> ReadAsync(int studentId, CancellationToken token);
}
