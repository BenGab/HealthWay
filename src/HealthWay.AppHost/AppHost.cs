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

builder.AddSolutionProject(ServiceNames.Console, ProjectNames.Console)
    .WithReference(llama)
    .WaitFor(llama)
    .WithReference(embedding)
    .WaitFor(embedding)
    .WithReference(patientDb)
    .WaitFor(patientDb)
    .WithReference(patientVector)
    .WaitFor(patientVector)
    .WithTerminal();

builder.Build().Run();
