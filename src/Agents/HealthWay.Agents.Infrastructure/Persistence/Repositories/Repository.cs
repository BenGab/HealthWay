using HealthWay.Agents.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HealthWay.Agents.Infrastructure.Persistence.Repositories;

/// <summary>Base repository that uses a new context for every operation.</summary>
internal abstract class Repository<TEntity>(IDbContextFactory<PatientDbContext> contextFactory)
    : IRepository<TEntity> where TEntity : class
{
    protected Task<PatientDbContext> CreateContextAsync(CancellationToken cancellationToken) =>
        contextFactory.CreateDbContextAsync(cancellationToken);

    public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var context = await CreateContextAsync(cancellationToken);
        return await context.Set<TEntity>().FindAsync([id], cancellationToken);
    }

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await using var context = await CreateContextAsync(cancellationToken);
        context.Set<TEntity>().Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }
}
