using FluentValidation;
using HealthWay.Agents.Application.Persistence;
using HealthWay.Agents.Domain;
using Microsoft.Extensions.Logging;

namespace HealthWay.Agents.Application.Patients.Commands;

public sealed class RegisterPatientHandler(
    IUnitOfWorkFactory unitOfWorkFactory,
    IValidator<RegisterPatientCommand> validator,
    ILogger<RegisterPatientHandler> logger)
{
    /// <summary>
    /// Stores a new patient. Nothing is written if the data is invalid or the insurance number is already
    /// registered; the stored patient is returned only if one of the names matches.
    /// </summary>
    /// <remarks>A concurrent registration of the same number fails on commit with a database error.</remarks>
    public async Task<RegisterPatientResponse> HandleAsync(
        RegisterPatientCommand command,
        CancellationToken cancellationToken)
    {
        command = Normalize(command);

        var validation = await validator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
        {
            return Rejected([.. validation.Errors.Select(e => e.ErrorMessage)]);
        }

        await using var unitOfWork = unitOfWorkFactory.Create();

        if (await unitOfWork.Patients.GetByIdAsync(command.PatientId, cancellationToken) is { } existing)
        {
            // Probably a mistyped insurance number: the stored data of somebody else must not be returned.
            if (!SameName(existing.FullName, command.FullName) && !SameName(existing.BirthName, command.BirthName))
            {
                return Rejected(
                    ["The health insurance number belongs to a patient with different names. Check the entry."]);
            }

            return new RegisterPatientResponse(
                "The patient already exists, nothing was saved.",
                ToResult(existing, alreadyExists: true));
        }

        var patient = new Patient
        {
            PatientId = command.PatientId,
            FullName = command.FullName,
            BirthName = command.BirthName,
            Description = command.Description
        };

        unitOfWork.Patients.Add(patient);
        await unitOfWork.CommitAsync(cancellationToken);

        // The insurance number is personal data, so it is not logged.
        logger.LogInformation("Registered a new patient");

        return new RegisterPatientResponse(
            "The patient was registered.",
            ToResult(patient, alreadyExists: false));
    }

    private static RegisterPatientResponse Rejected(IReadOnlyList<string> errors) =>
        new("Nothing was saved, the data is invalid.", Errors: errors);

    private static bool SameName(string stored, string entered) =>
        string.Equals(stored, entered, StringComparison.OrdinalIgnoreCase);

    private static PatientRegistrationResult ToResult(Patient patient, bool alreadyExists) =>
        new(alreadyExists, patient.PatientId, patient.FullName, patient.BirthName, patient.Description);

    private static RegisterPatientCommand Normalize(RegisterPatientCommand command) =>
        command with
        {
            PatientId = command.PatientId?.Trim() ?? string.Empty,
            FullName = command.FullName?.Trim() ?? string.Empty,
            BirthName = command.BirthName?.Trim() ?? string.Empty
        };
}
