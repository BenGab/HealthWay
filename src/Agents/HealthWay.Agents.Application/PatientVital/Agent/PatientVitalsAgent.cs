using HealthWay.Agents.Application.Patients;
using Microsoft.Extensions.AI;

namespace HealthWay.Agents.Application.Chat;

public static class PatientVitalsAgent
{
    public const string Name = "patient-vitals";

    public const string Instructions =
        "You are a clinical assistant. Always use the tools and never invent patients or values. " +
        "To work with an existing patient, call FindPatient first to get the uuid. " +
        "If several patients match, ask which one is meant. " +
        "Call RegisterPatient only when asked to register a new patient. " +
        "Call RegisterComplaint only when asked to record a complaint of a registered patient. " +
        "If asked for both, register the patient first. Ask for any missing value. " +
        "For history or comparisons call SearchPatientInMemory; leave query empty to get all records " +
        "and set lastDays for a time period, for example 365 for the last year. " +
        "Report blood pressure in mmHg, heart rate in bpm and glucose in mmol/L, concisely.";

    public static IList<AITool> CreateTools(PatientTools tools) =>
    [
        AIFunctionFactory.Create(tools.FindPatientAsync, name: "FindPatient"),
        AIFunctionFactory.Create(tools.RegisterPatientAsync, name: "RegisterPatient"),
        AIFunctionFactory.Create(tools.RegisterComplaintAsync, name: "RegisterComplaint"),
        AIFunctionFactory.Create(tools.SearchPatientInMemoryAsync, name: "SearchPatientInMemory")
    ];
}
