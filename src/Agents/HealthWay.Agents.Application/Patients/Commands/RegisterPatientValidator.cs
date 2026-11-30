using FluentValidation;
using HealthWay.Agents.Domain;

namespace HealthWay.Agents.Application.Patients.Commands;

/// <summary>Validates a <see cref="RegisterPatientCommand"/>.</summary>
public sealed class RegisterPatientValidator : AbstractValidator<RegisterPatientCommand>
{
    private const int NameMaxLength = 200;

    public RegisterPatientValidator()
    {
        RuleFor(x => x.PatientId).NotEmpty().Length(Patient.PatientIdLength);

        RuleFor(x => x.FullName).NotEmpty().MaximumLength(NameMaxLength);
        RuleFor(x => x.BirthName).NotEmpty().MaximumLength(NameMaxLength);
    }
}
