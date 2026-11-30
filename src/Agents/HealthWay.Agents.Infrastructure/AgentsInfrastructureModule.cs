using System.Data.Common;
using HealthWay.Agents.Application.Chat;
using HealthWay.Agents.Application.Patients;
using HealthWay.Agents.Infrastructure.Persistence;
using HealthWay.Common;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using OllamaSharp;

namespace Microsoft.Extensions.DependencyInjection;

public static class AgentsInfrastructureModule
{
    public static TBuilder AddAgentsInfrastructure<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        var chat = GetOllamaModel(builder.Configuration, ServiceNames.Llama, ModelNames.Llama32);
        builder.Services.AddSingleton<IChatClient>(_ => new OllamaApiClient(chat.Endpoint, chat.Model));

        var embedding = GetOllamaModel(builder.Configuration, ServiceNames.Embedding, ModelNames.NomicEmbedText);
        builder.Services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(
            _ => new OllamaApiClient(embedding.Endpoint, embedding.Model));

        builder.Services.AddAIAgent(PatientVitalsAgent.Name, (sp, key) =>
            sp.GetRequiredService<IChatClient>().AsAIAgent(
                instructions: PatientVitalsAgent.Instructions,
                name: key, // must equal the registration key
                tools: PatientVitalsAgent.CreateTools(sp.GetRequiredService<PatientTools>())),
            // Scoped, because the tools use the scoped IMessageBus.
            ServiceLifetime.Scoped);

        builder.AddPatientPersistence();

        return builder;
    }

    // Aspire injects "Endpoint=http://host:port;Model=llama3.2" for the referenced model resource.
    private static (Uri Endpoint, string Model) GetOllamaModel(
        IConfiguration configuration,
        string connectionName,
        string defaultModel)
    {
        var connection = new DbConnectionStringBuilder
        {
            ConnectionString = configuration.GetConnectionString(connectionName)
                ?? throw new InvalidOperationException($"Connection string '{connectionName}' is missing.")
        };
        var model = connection.TryGetValue("Model", out var m) ? (string)m : defaultModel;

        return (new Uri((string)connection["Endpoint"]), model);
    }
}
