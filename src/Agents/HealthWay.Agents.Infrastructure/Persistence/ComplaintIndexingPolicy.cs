using HealthWay.Agents.Application.Patients.Events;
using JasperFx;
using JasperFx.CodeGeneration;
using Wolverine.Configuration;
using Wolverine.ErrorHandling;
using Wolverine.Runtime.Handlers;

namespace HealthWay.Agents.Infrastructure.Persistence;

/// <summary>
/// Retries complaint indexing, which needs Ollama and Qdrant. After the last attempt the message moves to the
/// dead letter table.
/// </summary>
internal sealed class ComplaintIndexingPolicy : IHandlerPolicy
{
    public void Apply(IReadOnlyList<HandlerChain> chains, GenerationRules rules, IServiceContainer container)
    {
        foreach (var chain in chains.Where(c => c.MessageType == typeof(ComplaintRecorded)))
        {
            chain.OnAnyException()
                .RetryWithCooldown(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(5))
                .Then.ScheduleRetry(
                    TimeSpan.FromSeconds(30),
                    TimeSpan.FromMinutes(2),
                    TimeSpan.FromMinutes(10),
                    TimeSpan.FromHours(1));
        }
    }
}
