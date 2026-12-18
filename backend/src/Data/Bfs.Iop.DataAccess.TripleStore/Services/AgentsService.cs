using Bfs.Iop.DataAccess.Abstractions;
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
    private static readonly IEnumerable<BusinessRole> AllowedBusinessRolesToCreateUpdateDeleteEntity =
    [
        BusinessRole.InteroperabilityService
    ];

    private readonly IStore _store;
    private readonly IEntityAuthorizationService _entityAuthorizationService;

    public AgentsService(
        IStore store,
        IEntityAuthorizationService entityAuthorizationService,
        IUserContextService userContextService) : base(userContextService)
    {
        _store = store;
        _entityAuthorizationService = entityAuthorizationService ??
            throw new ArgumentNullException(nameof(entityAuthorizationService));
    }

    public Task<Guid> AddAgent(AgentInputModel inputModel, CancellationToken cancellationToken = default)
    {
        _entityAuthorizationService.EnsureUserHasRoleToCreateEntities(AllowedBusinessRolesToCreateUpdateDeleteEntity);

        var agent = _store.CreateResource<Agent>();
        agent.MapFromAgentInputModel(inputModel);

        CommitResource(agent);

        return Task.FromResult(agent.Id);
    }

    public Task DeleteAgent(Guid id, CancellationToken cancellationToken = default)
    {
        _entityAuthorizationService.EnsureUserHasRoleToDeleteEntities(AllowedBusinessRolesToCreateUpdateDeleteEntity);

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

    public Task<IEnumerable<AllowActionResult>> GetUserAllowActionInfo(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<AllowActionResult> GetUserAllowCreateInfo(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAgent(Guid id, AgentInputModel updateModel, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
