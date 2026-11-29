namespace HealthWay.Agents.Application.Persistence;

/// <summary>
/// One transaction over the patient store. Changes made through the repositories and published messages
/// take effect together on <see cref="CommitAsync"/>, or not at all.
/// </summary>
/// <remarks>Not thread-safe. Commit at most once; disposing without committing discards everything.</remarks>
public interface IUnitOfWork : IAsyncDisposable
{
    IPatientRepository Patients { get; }

    IHealthDataRepository HealthData { get; }

    IComplaintRepository Complaints { get; }

    /// <summary>Adds a message to the outbox; it is delivered only after a successful commit.</summary>
    ValueTask PublishAsync<TMessage>(TMessage message) where TMessage : class;

    Task CommitAsync(CancellationToken cancellationToken = default);
}
