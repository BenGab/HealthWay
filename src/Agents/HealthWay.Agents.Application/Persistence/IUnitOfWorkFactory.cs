namespace HealthWay.Agents.Application.Persistence;

/// <summary>Starts units of work; safe to use from singletons.</summary>
public interface IUnitOfWorkFactory
{
    IUnitOfWork Create();
}
