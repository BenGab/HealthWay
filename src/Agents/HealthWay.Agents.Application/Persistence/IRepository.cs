namespace HealthWay.Agents.Application.Persistence;

/// <summary>Reading by id and adding, common to all repositories.</summary>
/// <remarks>Database errors propagate as Entity Framework Core exceptions.</remarks>
public interface IRepository<TEntity> where TEntity : class
{
    /// <summary>Gets an entity without its navigations, or <c>null</c> if it does not exist.</summary>
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Inserts the entity together with the entities reachable through its navigations.</summary>
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
}
