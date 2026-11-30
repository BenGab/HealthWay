using HealthWay.Common;
using HealthWay.Common.Aspire;

var builder = DistributedApplication.CreateBuilder(args);

var ollama = builder.AddOllama(ServiceNames.Ollama)
    .WithGPUSupport()
    .WithDataVolume();

var llama = ollama.AddModel(ServiceNames.Llama, ModelNames.Llama32);
var embedding = ollama.AddModel(ServiceNames.Embedding, ModelNames.NomicEmbedText);

var postgres = builder.AddPostgres(ServiceNames.Postgres)
    .WithDataVolume()
    .WithPgWeb();

// Patient store: PostgreSQL is the system of record, Qdrant holds the vectors.
var patientDb = postgres.AddDatabase(ServiceNames.PatientDb, DatabaseNames.Patient);

var patientVector = builder.AddQdrant(ServiceNames.PatientVector)
    .WithDataVolume();

var console = builder.AddSolutionProject(ServiceNames.Console, ProjectNames.Console)
    .WithReference(llama)
    .WaitFor(llama)
    .WithReference(embedding)
    .WaitFor(embedding)
    .WithReference(patientDb)
    .WaitFor(patientDb)
    .WithReference(patientVector)
    .WaitFor(patientVector)
    .WithTerminal();

// The schema changes only on request: "Update Database" on this resource in the dashboard.
console
    .AddEFMigrations(
        ServiceNames.PatientMigrations,
        "HealthWay.Agents.Infrastructure.Persistence.PatientDbContext",
        tool => tool.WithToolVersion("10.0.15")) // same version as dotnet-tools.json
    .WithMigrationsProject(SolutionProjectCatalog.GetPath(ProjectNames.Infrastructure))
    .WithMigrationOutputDirectory("Persistence/Migrations")
    .WithMigrationNamespace("HealthWay.Agents.Infrastructure.Persistence.Migrations");

builder.Build().Run();
