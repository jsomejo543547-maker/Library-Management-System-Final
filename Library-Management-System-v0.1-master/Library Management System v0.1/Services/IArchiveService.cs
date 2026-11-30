namespace Library_Management_System_v0._1.Services;

public interface IArchiveService
{
    Task SetActiveAsync(int actorId, ArchiveEntity entity, object id, bool active, CancellationToken cancellationToken);
}
