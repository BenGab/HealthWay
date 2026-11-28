using HealthWay.Agents.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HealthWay.Agents.Infrastructure.Persistence.Repositories;

internal abstract class EditableRepository<TEntity>(IDbContextFactory<PatientDbContext> contextFactory)
    : Repository<TEntity>(contextFactory), IEditableRepository<TEntity> where TEntity : class
{
    protected abstract IQueryable<TEntity> Order(IQueryable<TEntity> query);

    public async Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await CreateContextAsync(cancellationToken);
        return await Order(context.Set<TEntity>().AsNoTracking()).ToListAsync(cancellationToken);
    }

    public async Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await using var context = await CreateContextAsync(cancellationToken);
        // Marks only this row as modified; context.Update would also write the navigation graph.
        context.Entry(entity).State = EntityState.Modified;
        await context.SaveChangesAsync(cancellationToken);
    }
}
