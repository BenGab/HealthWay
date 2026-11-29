using HealthWay.Agents.Application.Persistence;
using HealthWay.Agents.Domain;
using Microsoft.EntityFrameworkCore;

namespace HealthWay.Agents.Infrastructure.Persistence.Repositories;

internal sealed class ComplaintRepository(PatientDbContext context)
    : Repository<Complaint, Guid>(context), IComplaintRepository
{
    public async Task<IReadOnlyList<Complaint>> ListByPatientAsync(
        string patientId,
        CancellationToken cancellationToken = default) =>
        await Context.Complaints
            .AsNoTracking()
            .Where(c => c.PatientId == patientId)
            .OrderByDescending(c => c.RecordedAt)
            .ToListAsync(cancellationToken);
}
