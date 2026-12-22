using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.Abstractions.Exceptions;
using Bfs.Iop.DataAccess.Authorization;
using Bfs.Iop.DataAccess.TripleStore.Contracts;
using Bfs.Iop.DataAccess.TripleStore.Extensions;
using Bfs.Iop.DataAccess.TripleStore.Helpers;
using Bfs.Iop.DataAccess.TripleStore.Mappings;
using Bfs.Iop.DataAccess.TripleStore.Rdf;
using Bfs.Iop.Infrastructure.Security;
using Bfs.Iop.Infrastructure.Security.Services;
using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Services;

internal sealed class AgentsService : RdfService<Agent>, IRdfAgentsService
{
    protected override IEnumerable<BusinessRole> AllowedBusinessRolesToCreateUpdateDeleteResource =>
    [
        BusinessRole.InteroperabilityService
    ];

    private readonly IStore _store;

    public AgentsService(
        IStore store,
        IResourceAuthorizationService resourceAuthorizationService,
        IUserContextService userContextService) : base(resourceAuthorizationService, userContextService)
    {
        _store = store;
    }

    public Task<Guid> AddAgent(AgentInputModel inputModel, CancellationToken cancellationToken = default)
    {
        EnsureUserCanCreateResources();

        var agent = _store.CreateResource<Agent>();
        agent.MapFromAgentInputModel(inputModel);

        CommitResource(agent);

        return Task.FromResult(agent.Id);
    }

    public Task DeleteAgent(Guid id, CancellationToken cancellationToken = default)
    {
        EnsureUserCanDeleteResources();

        var uri = UriHelper.CreateUriForMainResource(Agent.RdfNamespace, Agent.RdfResourceName, id);

        _store.RemoveModel(uri);

        return Task.CompletedTask;
    }

    public Task<AgentModel> GetAgent(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<Guid> GetAgentId(string identifier, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<PagedResult<AgentModel>> GetAgents(string? identifier, string? uid, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<AgentModel>> GetAgents(IEnumerable<string> identifiers, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<AgentModel>> GetAgents(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAgent(Guid id, AgentInputModel updateModel, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    protected override Task<Agent> GetEnsuredResourceForAuthorization(Guid id, CancellationToken cancellationToken = default)
    {
        var uri = UriHelper.CreateUriForMainResource(Agent.RdfNamespace, Agent.RdfResourceName, id);
        var model = _store.GetModel(uri);

        if (!model.ContainsResource(uri))
        {
            throw new NotFoundException("No resource has been found.");
        }

        return Task.FromResult(model.GetResource<Agent>(uri));
    }
}
