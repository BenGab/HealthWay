using FluentValidation;
using HealthWay.Agents.Domain;

namespace HealthWay.Agents.Application.Patients.Commands;

/// <summary>Validates a <see cref="RegisterComplaintCommand"/>.</summary>
public sealed class RegisterComplaintValidator : AbstractValidator<RegisterComplaintCommand>
{
    private const int ComplaintMaxLength = 4000;
    private const int SeverityMaxLength = 20;

    public RegisterComplaintValidator(IValidator<PatientVitals> vitalsValidator)
    {
        RuleFor(x => x.PatientId).NotEmpty().Length(Patient.PatientIdLength);

        RuleFor(x => x.Complaint).NotEmpty().MaximumLength(ComplaintMaxLength);
        RuleFor(x => x.Severity).NotEmpty().MaximumLength(SeverityMaxLength);

        RuleFor(x => x).CustomAsync(async (command, context, cancellationToken) =>
        {
            var vitals = new PatientVitals(
                command.PatientId,
                command.MeasuredAt.GetValueOrDefault(),
                new BloodPressure(command.SystolicMmHg, command.DiastolicMmHg),
                command.HeartRateBpm,
                command.BloodGlucoseMmolPerL);

            var result = await vitalsValidator.ValidateAsync(vitals, cancellationToken);
            // The patient id is already validated above.
            foreach (var failure in result.Errors.Where(e => e.PropertyName != nameof(PatientVitals.PatientId)))
            {
                context.AddFailure(failure);
            }
        });
    }
}
