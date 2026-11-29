namespace HealthWay.Agents.Application.Persistence;

/// <summary>The semantic search index of complaints. It lags shortly behind the system of record.</summary>
public interface IComplaintVectorRepository
{
    /// <summary>Indexes a complaint, replacing an earlier version with the same id.</summary>
    Task UpsertAsync(ComplaintDocument document, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds complaints matching all filters. With a query they are ordered by similarity;
    /// without one the order is unspecified and the score is <c>null</c>.
    /// </summary>
    Task<IReadOnlyList<ComplaintMatch>> SearchAsync(
        ComplaintSearchCriteria criteria,
        CancellationToken cancellationToken = default);
}
