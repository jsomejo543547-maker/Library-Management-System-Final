namespace Library_Management_System_v0._1.Services;

public sealed class ArchiveService(IArchiveRepository archive, IAuthorizationService? authorization = null) : IArchiveService
{
    private readonly IAuthorizationService access = authorization ?? DeniedAuthorization.Instance;
    public async Task SetActiveAsync(int actorId, ArchiveEntity entity, object id, bool active, CancellationToken cancellationToken)
    {
        var actor = await access.RequireStaffAsync(cancellationToken);
        if (actorId != actor.UserID) throw new UnauthorizedAccessException("The archive operation does not match the signed-in account.");
        if (!Enum.IsDefined(entity)) throw new ArgumentException("Select a valid archive record type.");
        if (entity == ArchiveEntity.Book) InputValidation.Text(id as string, 50, "Book ID");
        else if (id is not int studentId || studentId <= 0) throw new ArgumentException("Select a valid student.");
        await archive.SetActiveAsync(actorId, entity, id, active, cancellationToken);
    }
}
