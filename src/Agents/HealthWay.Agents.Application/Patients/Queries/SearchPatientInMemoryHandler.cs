using HealthWay.Agents.Application.Persistence;

namespace HealthWay.Agents.Application.Patients.Queries;

public sealed class SearchPatientInMemoryHandler(
    IComplaintVectorRepository vectorRepository,
    TimeProvider timeProvider)
{
    private const int Limit = 100;

    /// <summary>Returns the matching records, oldest first.</summary>
    public async Task<SearchPatientInMemoryResult> HandleAsync(
        SearchPatientInMemoryQuery query,
        CancellationToken cancellationToken)
    {
        // A blank id would remove the patient filter and return the records of everyone.
        ArgumentException.ThrowIfNullOrWhiteSpace(query.PatientUuid, nameof(query));

        var criteria = new ComplaintSearchCriteria(
            query.Query,
            PatientId: query.PatientUuid.Trim(),
            Limit: Limit,
            RecordedFrom: query.LastDays is > 0 and var days ? timeProvider.GetUtcNow().AddDays(-days) : null);

        var matches = await vectorRepository.SearchAsync(criteria, cancellationToken);

        return new SearchPatientInMemoryResult(
        [
            .. matches
                .Select(m => m.Complaint)
                .OrderBy(c => c.RecordedAt)
                .Select(c => new PatientMemoryRecord(
                    c.RecordedAt,
                    c.Text,
                    c.Severity,
                    c.BloodPressure,
                    c.HeartRateBpm,
                    c.BloodGlucoseMmolPerL))
        ]);
    }
}
