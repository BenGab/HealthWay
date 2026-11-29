using HealthWay.Agents.Application.Persistence;
using HealthWay.Agents.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Wolverine.EntityFrameworkCore;

namespace HealthWay.Agents.Infrastructure.Persistence;

/// <summary>
/// A unit of work over one context and the Wolverine outbox bound to it, both living in their own scope.
/// </summary>
internal sealed class UnitOfWork : IUnitOfWork
{
    private readonly AsyncServiceScope _scope;
    private readonly IDbContextOutbox<PatientDbContext> _outbox;
    private bool _committed;

    public UnitOfWork(AsyncServiceScope scope)
    {
        _scope = scope;
        _outbox = scope.ServiceProvider.GetRequiredService<IDbContextOutbox<PatientDbContext>>();

        Patients = new PatientRepository(_outbox.DbContext);
        HealthData = new HealthDataRepository(_outbox.DbContext);
        Complaints = new ComplaintRepository(_outbox.DbContext);
    }

    public IPatientRepository Patients { get; }

    public IHealthDataRepository HealthData { get; }

    public IComplaintRepository Complaints { get; }

    public ValueTask PublishAsync<TMessage>(TMessage message) where TMessage : class
    {
        ThrowIfCommitted();
        return _outbox.PublishAsync(message);
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        ThrowIfCommitted();
        _committed = true;

        // Saves the entities and the outgoing envelopes in one transaction, then delivers the messages.
        await _outbox.SaveChangesAndFlushMessagesAsync(cancellationToken);
    }

    // Disposing the context rolls back a transaction that was not committed.
    public ValueTask DisposeAsync() => _scope.DisposeAsync();

    private void ThrowIfCommitted()
    {
        if (_committed)
        {
            throw new InvalidOperationException("The unit of work has already been committed.");
        }
    }
}

internal sealed class UnitOfWorkFactory(IServiceScopeFactory scopeFactory) : IUnitOfWorkFactory
{
    public IUnitOfWork Create() => new UnitOfWork(scopeFactory.CreateAsyncScope());
}
