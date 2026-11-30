using FluentValidation;
using HealthWay.Agents.Domain;

namespace HealthWay.Agents.Application.Patients;

/// <summary>Validates a <see cref="PatientRegistration"/>.</summary>
public sealed class PatientRegistrationValidator : AbstractValidator<PatientRegistration>
{
    private const int NameMaxLength = 200;
    private const int ComplaintMaxLength = 4000;
    private const int SeverityMaxLength = 20;

    public PatientRegistrationValidator(IValidator<PatientVitals> vitalsValidator)
    {
        RuleFor(x => x.PatientId).NotEmpty().Length(Patient.PatientIdLength);

        RuleFor(x => x.FullName).NotEmpty().MaximumLength(NameMaxLength);
        RuleFor(x => x.BirthName).NotEmpty().MaximumLength(NameMaxLength);
        RuleFor(x => x.Complaint).NotEmpty().MaximumLength(ComplaintMaxLength);
        RuleFor(x => x.Severity).NotEmpty().MaximumLength(SeverityMaxLength);

        RuleFor(x => x).CustomAsync(async (registration, context, cancellationToken) =>
        {
            var vitals = new PatientVitals(
                registration.PatientId,
                registration.MeasuredAt,
                registration.BloodPressure,
                registration.HeartRateBpm,
                registration.BloodGlucoseMmolPerL);

            var result = await vitalsValidator.ValidateAsync(vitals, cancellationToken);
            // The patient id is already validated above.
            foreach (var failure in result.Errors.Where(e => e.PropertyName != nameof(PatientVitals.PatientId)))
            {
                context.AddFailure(failure);
            }
        });
    }
}
