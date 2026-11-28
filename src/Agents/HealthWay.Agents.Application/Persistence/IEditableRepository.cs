namespace HealthWay.Agents.Application.Persistence;

/// <summary>A repository whose entities can also be listed and changed.</summary>
public interface IEditableRepository<TEntity> : IRepository<TEntity> where TEntity : class
{
    /// <summary>Gets all entities, without paging.</summary>
    Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>Updates the entity itself; its navigations are not saved. Fails if the entity does not exist.</summary>
    Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);
}
