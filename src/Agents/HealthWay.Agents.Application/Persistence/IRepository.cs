namespace HealthWay.Agents.Application.Persistence;

/// <summary>Reading by id and adding, common to all repositories of a unit of work.</summary>
/// <remarks>Database errors propagate as Entity Framework Core exceptions.</remarks>
public interface IRepository<TEntity, in TKey> where TEntity : class
{
    /// <summary>Gets an entity without its navigations, or <c>null</c> if it does not exist.</summary>
    /// <remarks>The entity is tracked: changes to it are saved by <see cref="IUnitOfWork.CommitAsync"/>.</remarks>
    Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Schedules the entity, and the entities reachable through its navigations, for insertion by
    /// <see cref="IUnitOfWork.CommitAsync"/>.
    /// </summary>
    void Add(TEntity entity);
}
