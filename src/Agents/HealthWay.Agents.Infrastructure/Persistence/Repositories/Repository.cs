using HealthWay.Agents.Application.Persistence;

namespace HealthWay.Agents.Infrastructure.Persistence.Repositories;

/// <summary>Base repository over the context of a unit of work, which saves the changes.</summary>
internal abstract class Repository<TEntity, TKey>(PatientDbContext context)
    : IRepository<TEntity, TKey> where TEntity : class where TKey : notnull
{
    protected PatientDbContext Context { get; } = context;

    public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default) =>
        await Context.Set<TEntity>().FindAsync([id], cancellationToken);

    public void Add(TEntity entity) => Context.Set<TEntity>().Add(entity);
}
