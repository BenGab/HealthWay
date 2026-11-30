using HealthWay.Agents.Application.Persistence;

namespace HealthWay.Agents.Application.Patients.Queries;

public sealed class FindPatientHandler(IUnitOfWorkFactory unitOfWorkFactory)
{
    public async Task<FindPatientResult> HandleAsync(FindPatientQuery query, CancellationToken cancellationToken)
    {
        var value = query.NameOrUuid?.Trim();
        if (string.IsNullOrEmpty(value))
        {
            return new FindPatientResult([]);
        }

        var criteria = value.All(char.IsAsciiDigit)
            ? new PatientSearchCriteria(PatientId: value)
            : new PatientSearchCriteria(Name: value);

        await using var unitOfWork = unitOfWorkFactory.Create();
        var patients = await unitOfWork.Patients.SearchAsync(criteria, cancellationToken);

        return new FindPatientResult([.. patients.Select(p => new PatientSummary(p.FullName, p.PatientId))]);
    }
}
