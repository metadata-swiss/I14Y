using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.Abstractions.Exceptions;
using Bfs.Iop.DataAccess.Contracts;
using Bfs.Iop.DataAccess.Authorization;
using Bfs.Iop.DataAccess.Relational.Entities;
using Bfs.Iop.DataAccess.Relational.Extensions;
using Bfs.Iop.DataAccess.Relational.Mappings;
using Bfs.Iop.Infrastructure.Security;
using Bfs.Iop.Infrastructure.Security.Services;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Bfs.Iop.DataAccess.Relational.Services;

internal sealed class AgentsService : AuthorizedResourceServiceBase<Agent>, IAgentsService
{
    private readonly IopDbContext _iopDbContext;
    private readonly IValidator<AgentInputModel> _agentValidator;
    private readonly IVocabulariesService _vocabulariesService;

    protected override IEnumerable<BusinessRole> AllowedBusinessRolesToCreateUpdateDeleteResource =>
    [
        BusinessRole.InteroperabilityService
    ];

    public AgentsService(
        IopDbContext iopDbContext,
        IVocabulariesService vocabulariesService,
        IResourceAuthorizationService resourceAuthorizationService,
        IUserContextService userContextService,
        IValidator<AgentInputModel> agentValidator)
            : base(resourceAuthorizationService, userContextService)
    {
        _iopDbContext = iopDbContext ?? throw new ArgumentNullException(nameof(iopDbContext));
        _agentValidator = agentValidator ?? throw new ArgumentNullException(nameof(agentValidator));
        _vocabulariesService = vocabulariesService ?? throw new ArgumentNullException(nameof(vocabulariesService));
    }

    public async Task<AgentModel> GetAgent(Guid id, CancellationToken cancellationToken)
    {
        var entity = await GetEnsuredEntity(id, asNoTracking: true, entityIncludeLevel: EntityIncludeLevel.All, cancellationToken);

        var subAgents = await GetSubAgents([entity.Id], cancellationToken);

        var model = entity.MapToAgentModel(_vocabulariesService);

        return model with
        {
            HasSubOrganizations = subAgents.GetValueOrDefault(id)?.Select(x => x.MapToIdNameModel()).ToList() ?? []
        };
    }

    public async Task<PagedResult<AgentModel>> GetAgents(
        string? identifier,
        string? uid, 
        int page, 
        int pageSize,
        CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page, nameof(page));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize, nameof(pageSize));

        Expression<Func<Agent, bool>> filter = x =>
            (string.IsNullOrWhiteSpace(identifier) || x.Identifier  == identifier) &&
            (string.IsNullOrWhiteSpace(uid) || x.Uid == uid);

        var query = _iopDbContext.CreateGetAgentsQuery(asNoTracking: true, EntityIncludeLevel.All, filter);

        var totalCount = await query.CountAsync(cancellationToken);

        var entities = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var subAgents = await GetSubAgents(entities.Select(x => x.Id), cancellationToken);

        var models = entities.Select(x => x.MapToAgentModel(_vocabulariesService)).ToList();

        models = [.. models.Select(model =>
        {
            return model with
            {
                HasSubOrganizations = subAgents.GetValueOrDefault(model.Id)?.Select(x => x.MapToIdNameModel()).ToList() ?? []
            };
        })];

        return new PagedResult<AgentModel>()
        {
            Page = page,
            PageSize = pageSize is int.MaxValue ? totalCount : pageSize,
            Results = models.AsReadOnly(),
            TotalCount = totalCount
        };
    }

    public async Task<IEnumerable<AgentModel>> GetAgents(IEnumerable<string> identifiers, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(identifiers, nameof(identifiers));

        var query = _iopDbContext.CreateGetAgentsQuery(asNoTracking: true, EntityIncludeLevel.All, filter: x => identifiers.Contains(x.Identifier));

        var entities = await query.ToListAsync(cancellationToken);

        var subAgents = await GetSubAgents(entities.Select(x => x.Id), cancellationToken);

        var models = entities.Select(x => x.MapToAgentModel(_vocabulariesService)).ToList();

        models = [.. models.Select(model =>
        {
            return model with
            {
                HasSubOrganizations = subAgents.GetValueOrDefault(model.Id)?.Select(x => x.MapToIdNameModel()).ToList() ?? []
            };
        })];

        return models;
    }

    public async Task<IEnumerable<AgentModel>> GetAgents(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(ids, nameof(ids));

        var query = _iopDbContext.CreateGetAgentsQuery(asNoTracking: true, EntityIncludeLevel.All, filter: x => ids.Contains(x.Id));

        var entities = await query.ToListAsync(cancellationToken);

        var subAgents = await GetSubAgents(entities.Select(x => x.Id), cancellationToken);

        var models = entities.Select(x => x.MapToAgentModel(_vocabulariesService)).ToList();

        models = [.. models.Select(model =>
        {
            return model with
            {
                HasSubOrganizations = subAgents.GetValueOrDefault(model.Id)?.Select(x => x.MapToIdNameModel()).ToList() ?? []
            };
        })];

        return models;
    }

    public async Task<Guid> AddAgent(AgentInputModel inputModel, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(inputModel, nameof(inputModel));

        EnsureUserCanCreateResources();

        EnsureAgentInputModelIsValid(inputModel);

        var entity = inputModel.MapToAgent();

        await _iopDbContext.Agents.AddAsync(entity, cancellationToken);
        await _iopDbContext.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }

    public async Task UpdateAgent(Guid id, AgentInputModel updateModel, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(updateModel, nameof(updateModel));

        var entity = await GetEnsuredEntity(id, asNoTracking: false, EntityIncludeLevel.All, cancellationToken);

        EnsureUserCanUpdateResource(entity);

        EnsureAgentInputModelIsValid(updateModel, entity);

        updateModel.MapToAgent(entity);

        _iopDbContext.SetMainEntityStateToModified(entity);
        await _iopDbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAgent(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await GetEnsuredEntity(id, cancellationToken: cancellationToken);

        EnsureUserCanDeleteResource(entity);

        try
        {
            _iopDbContext.Remove(entity);
            await _iopDbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException pgEx && pgEx.SqlState == "23503")
        {
            var relatedResources = await GetAllAgentRelatedResources(id, cancellationToken);

            throw new ConflictException(relatedResources.Count == 0
                ? "The agent cannot be deleted. It is referenced from other resources."
                : $"The agent cannot be deleted. It is referenced from the following resources: {string.Join(", ", relatedResources)}."
                , AllowActionMessageCode.ResourceReferenced
                );
        }
    }

    private async Task<IReadOnlyDictionary<Guid, IReadOnlyCollection<Agent>>> GetSubAgents(
        IEnumerable<Guid> agentsIds,
        CancellationToken cancellationToken)
    {
        var parentIds = agentsIds.Distinct().ToList();

        var subAgents = await _iopDbContext.Agents
            .AsNoTracking()
            .Where(x => x.SubOrganizationOfId != null && parentIds.Contains(x.SubOrganizationOfId.Value))
            .ToListAsync(cancellationToken);

        return subAgents
            .GroupBy(x => x.SubOrganizationOfId!.Value)
            .ToDictionary(
                x => x.Key,
                x => (IReadOnlyCollection<Agent>)x.ToList().AsReadOnly());
    }

    private async Task<IReadOnlyCollection<string>> GetAllAgentRelatedResources(Guid id, CancellationToken cancellationToken)
    {
        var relatedResources = new List<string>();

        relatedResources.AddRange(await GetAgentRelatedResource(_iopDbContext.Datasets, id, cancellationToken));
        relatedResources.AddRange(await GetAgentRelatedResource(_iopDbContext.DataServices, id, cancellationToken));
        relatedResources.AddRange(await GetAgentRelatedResource(_iopDbContext.DcatCatalogs, id, cancellationToken));
        relatedResources.AddRange(await GetAgentRelatedResource(_iopDbContext.IopConcepts, id, cancellationToken));
        relatedResources.AddRange(await GetAgentRelatedResource(_iopDbContext.MappingTables, id, cancellationToken));
        relatedResources.AddRange(await GetAgentRelatedResource(_iopDbContext.PublicServices, id, cancellationToken));

        var qualifiedAttributionDatasetIds = await _iopDbContext.QualifiedAttributions.AsNoTracking()
            .Where(x => x.AgentId == id && x.DatasetId != null)
            .Select(x => x.DatasetId!.Value)
            .Distinct()
            .ToListAsync(cancellationToken);

        relatedResources.AddRange(qualifiedAttributionDatasetIds.Select(x => $"{x}:{nameof(Dataset)}"));

        var subAgent = await _iopDbContext.Agents.AsNoTracking()
            .Where(x => x.SubOrganizationOfId == id)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        relatedResources.AddRange(subAgent.Select(x => $"{x}:{nameof(Agent)}"));

        return relatedResources.Distinct().ToList().AsReadOnly();
    }

    /// <summary>
    /// Lists the resources of the given type that have the agent as publisher, as '{id}:{entity type}' entries.
    /// </summary>
    private static async Task<IEnumerable<string>> GetAgentRelatedResource<TEntity>(
        DbSet<TEntity> entities,
        Guid agentId,
        CancellationToken cancellationToken)
            where TEntity : EntityBase, IOwnedEntity
    {
        var ids = await entities.AsNoTracking()
            .Where(x => x.TenantId == agentId)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        return ids.Select(x => $"{x}:{typeof(TEntity).Name}");
    }

    public async Task<Guid> GetAgentId(string identifier, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(identifier, nameof(identifier));

        var query = _iopDbContext.CreateGetAgentsQuery(asNoTracking: true, EntityIncludeLevel.Minimal, filter: x => x.Identifier == identifier);

        var agent = await query.SingleOrDefaultAsync(x => x.Identifier == identifier, cancellationToken)
            ?? throw new NotFoundException($"No agent with the identifier '{identifier}' has been found.");

        return agent.Id;
    }

    protected override Task<Agent> GetEnsuredResourceForAuthorization(
        Guid id,
        CancellationToken cancellationToken = default) =>
        GetEnsuredEntity(id, asNoTracking: true, cancellationToken: cancellationToken);

    private async Task<Agent> GetEnsuredEntity(
        Guid id,
        bool asNoTracking = false,
        EntityIncludeLevel entityIncludeLevel = EntityIncludeLevel.Minimal, 
        CancellationToken cancellationToken = default)
    {
        var query = _iopDbContext.CreateGetAgentsQuery(asNoTracking, entityIncludeLevel);

        var entity = await query.SingleOrDefaultAsync(d => d.Id == id, cancellationToken)
            ?? throw new NotFoundException("No resource has been found.");

        return entity;
    }

    private void EnsureAgentInputModelIsValid(AgentInputModel model, Agent? existing = null)
    {
        var context = new ValidationContext<AgentInputModel>(model);
        var result = _agentValidator.Validate(context);

        if (existing is not null && model.Identifier != existing.Identifier)
        {
            result.Errors.Add(new(nameof(model.Identifier),
                "The identifier cannot be changed once the agent has been created."));
        }

        var existingId = existing?.Id;

        var identifierExists = existingId.HasValue
            ? _iopDbContext.Agents.Any(x => x.Identifier == model.Identifier && x.Id != existingId)
            : _iopDbContext.Agents.Any(x => x.Identifier == model.Identifier);

        if (identifierExists)
        {
            result.Errors.Add(new(nameof(model.Identifier), "An agent with the same identifier already exists."));
        }

        if (model.SubOrganizationOf is not null && _iopDbContext.Agents.Find(model.SubOrganizationOf.Id) is null)
        {
            result.Errors.Add(new(nameof(model.SubOrganizationOf), $"No agent with the id '{model.SubOrganizationOf.Id}' has been found."));
        }

        if (!result.IsValid)
        {
            throw new ValidationException(result.Errors);
        }
    }
}
