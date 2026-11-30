namespace Library_Management_System_v0._1.Repositories;

public interface IArchiveRepository
{
    Task SetActiveAsync(int actorId, ArchiveEntity entity, object id, bool active, CancellationToken cancellationToken);
}
