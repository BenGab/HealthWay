using HealthWay.Agents.Application.Chat;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Spectre.Console;

var builder = Host.CreateApplicationBuilder(args)
    .AddServiceDefaults()
    .AddAgentsApplication()
    .AddAgentsInfrastructure();

using var host = builder.Build();

// Starts the Wolverine runtime, which delivers and retries the outbox messages.
await host.StartAsync();

// One scope for the console session: the agent and its tools are scoped services.
await using var scope = host.Services.CreateAsyncScope();

var handler = scope.ServiceProvider.GetRequiredService<AskAgentHandler>();
var sessions = scope.ServiceProvider.GetRequiredService<IAgentSessionProvider>();
var agentSession = await sessions.CreateAsync();

var health = await host.Services.GetRequiredService<HealthCheckService>().CheckHealthAsync();

foreach (var (name, entry) in health.Entries)
{
    var color = entry.Status == HealthStatus.Healthy ? "green" : "yellow";
    AnsiConsole.MarkupLineInterpolated($"[{color}]{entry.Status}[/] {name} {entry.Description ?? entry.Exception?.Message}");
}

AnsiConsole.MarkupLine("Ask the patient vitals assistant (type [bold]quit[/] to exit).");

while (true)
{
    var question = AnsiConsole.Prompt(
        new TextPrompt<string>("[bold]Question:[/]").AllowEmpty());

    if (string.Equals(question.Trim(), "quit", StringComparison.OrdinalIgnoreCase))
        break;

    if (string.IsNullOrWhiteSpace(question))
        continue;

    var response = await AnsiConsole.Status()
        .Spinner(Spinner.Known.Dots)
        .StartAsync("Thinking...", _ => handler.HandleAsync(new AskAgentRequest(question, agentSession)));

    AnsiConsole.MarkupLineInterpolated($"[green]Answer:[/] {response.Answer}");
    AnsiConsole.WriteLine();
}

await host.StopAsync();
