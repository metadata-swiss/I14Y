using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.Abstractions.Exceptions;
using Bfs.Iop.DataAccess.Contracts;
using Bfs.Iop.DataAccess.Authorization;
using Bfs.Iop.DataAccess.Relational.Entities;
using Bfs.Iop.DataAccess.Relational.Extensions;
using Bfs.Iop.DataAccess.Relational.Mappings;
using Bfs.Iop.DataAccess.Relational.Validation.Models;
using Bfs.Iop.Infrastructure.Security.Services;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Bfs.Iop.DataAccess.Relational.Services;

internal class DcatCatalogsService : AuthorizedResourceServiceBase<DcatCatalog>, IDcatCatalogsService
{
    private readonly IopDbContext _dbContext;
    private readonly IAgentsService _agentsService;
    private readonly IVocabulariesService _vocabulariesService;
    private readonly IPublishableResourceAuthorizationService _publishableResourceAuthorizationService;
    private readonly IValidator<DcatCatalogInputModel> _dcatCatalogInputModelValidator;

    public DcatCatalogsService(
        IopDbContext dbContext,
        IAgentsService agentsService,
        IValidator<DcatCatalogInputModel> dcatCatalogInputModelValidator,
        IVocabulariesService vocabulariesService,
        IPublishableResourceAuthorizationService publishableResourceAuthorizationService,
        IResourceAuthorizationService resourceAuthorizationService,
        IUserContextService userContextService) : base(resourceAuthorizationService, userContextService)
    {
        _dbContext = dbContext 
            ?? throw new ArgumentNullException(nameof(dbContext));

        _dcatCatalogInputModelValidator = dcatCatalogInputModelValidator 
            ?? throw new ArgumentNullException(nameof(dcatCatalogInputModelValidator));

        _vocabulariesService = vocabulariesService 
            ?? throw new ArgumentNullException(nameof(vocabulariesService));

        _agentsService = agentsService ?? throw new ArgumentNullException(nameof(agentsService));

        _publishableResourceAuthorizationService = publishableResourceAuthorizationService;
    }

    public async Task<DcatCatalogModel> GetDcatCatalog(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await GetEnsuredEntity(id, asNoTracking: true, EntityIncludeLevel.All, cancellationToken);

        return entity.MapToDcatCatalogModel(_vocabulariesService);
    }

    public async Task<PagedResult<DcatCatalogModel>> GetDcatCatalogs(
        string? publisherIdentifier,
        string? tenantIdentifier, 
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page, nameof(page));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize, nameof(pageSize));

        Expression<Func<DcatCatalog, bool>> filter = x =>
            (string.IsNullOrWhiteSpace(publisherIdentifier) || x.ExternalPublisherIdentifier == publisherIdentifier || (x.Publisher != null && x.Publisher.Identifier == publisherIdentifier)) &&
            (string.IsNullOrWhiteSpace(tenantIdentifier) || x.Tenant.Identifier == tenantIdentifier);

        var query = _dbContext.CreateGetDcatCatalogsQuery(asNoTracking: true, EntityIncludeLevel.Minimal, filter);

        var count = await query.CountAsync(cancellationToken);

        var results = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<DcatCatalogModel>()
        {
            Page = page,
            PageSize = pageSize,
            Results = results.Select(x => x.MapToDcatCatalogModel(_vocabulariesService)).ToList().AsReadOnly(),
            TotalCount = count
        };
    }

    public async Task<IReadOnlyCollection<DcatCatalogModel>> GetDcatCatalogs(
        IEnumerable<Guid> ids,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(ids, nameof(ids));

        var distinctIds = ids.Distinct().ToArray();

        if (distinctIds.Length == 0)
        {
            return [];
        }

        var results = await _dbContext
            .CreateGetDcatCatalogsQuery(asNoTracking: true, EntityIncludeLevel.Minimal, filter: x => distinctIds.Contains(x.Id))
            .ToListAsync(cancellationToken);

        return results.Select(x => x.MapToDcatCatalogModel(_vocabulariesService)).ToList().AsReadOnly();
    }

    public async Task<PagedResult<DcatCatalogModel>> GetDcatCatalogsFromTenants(
        IEnumerable<string> tenantIdentifiers,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tenantIdentifiers, nameof(tenantIdentifiers));

        var ids = (await _agentsService.GetAgents(tenantIdentifiers, cancellationToken)).Select(x => x.Id);

        var query = _dbContext.CreateGetDcatCatalogsQuery(asNoTracking: true, EntityIncludeLevel.Minimal, x => ids.Contains(x.TenantId));

        var totalCount = await query.CountAsync(cancellationToken);

        var results = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<DcatCatalogModel>()
        {
            Page = page,
            PageSize = pageSize is int.MaxValue ? totalCount : pageSize,
            Results = results.Select(x => x.MapToDcatCatalogModel(_vocabulariesService)).ToList().AsReadOnly(),
            TotalCount = totalCount
        };
    }

    public async Task<Guid> AddDcatCatalog(DcatCatalogInputModel inputModel, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(inputModel, nameof(inputModel));

        EnsureUserCanCreateResource(inputModel.Tenant.Identifier);

        EnsureInputModelIsValid(inputModel);

        var tenantId = await _agentsService.GetAgentId(inputModel.Tenant.Identifier, cancellationToken);

        Guid? publisherId = !string.IsNullOrWhiteSpace(inputModel.Publisher.Identifier)
            ? await _agentsService.TryGetAgentId(inputModel.Publisher.Identifier, cancellationToken)
            : null;

        var entity = inputModel.MapToDcatCatalog(tenantId, publisherId);

        await _dbContext.DcatCatalogs.AddAsync(entity, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }

    public async Task UpdateDcatCatalog(Guid id, DcatCatalogInputModel updateModel, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(updateModel, nameof(updateModel));

        var entity = await GetEnsuredEntity(id, asNoTracking: false, EntityIncludeLevel.All, cancellationToken);

        EnsureUserCanUpdateResource(entity);

        EnsureInputModelIsValid(updateModel);

        var tenantId = await _agentsService.GetAgentId(updateModel.Tenant.Identifier, cancellationToken);

        Guid? publisherId = !string.IsNullOrWhiteSpace(updateModel.Publisher.Identifier)
            ? await _agentsService.TryGetAgentId(updateModel.Publisher.Identifier, cancellationToken)
            : null;

        updateModel.MapToDcatCatalog(tenantId, publisherId, entity);

        _dbContext.SetMainEntityStateToModified(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteDcatCatalog(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await GetEnsuredEntity(id, asNoTracking: false, EntityIncludeLevel.All, cancellationToken);

        EnsureUserCanDeleteResource(entity);

        _dbContext.DcatCatalogs.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResult<DcatCatalogModel>> GetDcatCatalogsFromResource(
        Guid resourceId, 
        int page, 
        int pageSize, 
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(page, nameof(page));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize, nameof(pageSize));

        var query = _dbContext.CreateGetDcatCatalogsQuery(
            asNoTracking: true, 
            EntityIncludeLevel.All,
            x => x.DataServices.Any(ds => ds.DataServiceId == resourceId) || x.Datasets.Any(ds => ds.DatasetId == resourceId));

        var totalCount = await query.CountAsync(cancellationToken);
        var results = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new()
        {
            Page = page,
            PageSize = pageSize is int.MaxValue ? totalCount : pageSize,
            Results = results.Select(x => x.MapToDcatCatalogModel(_vocabulariesService)).ToList().AsReadOnly(),
            TotalCount = totalCount,
        };
    }

    protected override Task<DcatCatalog> GetEnsuredResourceForAuthorization(
        Guid id,
        CancellationToken cancellationToken = default) =>
        GetEnsuredEntity(id, asNoTracking: true, cancellationToken: cancellationToken);

    private async Task<DcatCatalog> GetEnsuredEntity(
        Guid id,
        bool asNoTracking = false,
        EntityIncludeLevel entityIncludeLevel = EntityIncludeLevel.Minimal,
        CancellationToken cancellationToken = default)
    {
        var userHasValidToken = _userContextService.IsUserTokenValid();

        var query = _dbContext.CreateGetDcatCatalogsQuery(asNoTracking, entityIncludeLevel);

        var entity = await query.SingleOrDefaultAsync(d => d.Id == id, cancellationToken);

        if (entity is null)
        {
            throw (await _dbContext.FindAsync<DcatCatalog>(id, cancellationToken)) is null
                ? new NotFoundException("No resource has been found.")
                : userHasValidToken
                    ? new ForbiddenException("The resource is forbidden.")
                    : new UnauthorizedException("No authorization to access the resource.");
        }

        return entity;
    }

    private void EnsureInputModelIsValid(DcatCatalogInputModel inputModel)
    {
        var context = new ValidationContext<DcatCatalogInputModel>(inputModel);
        var result = _dcatCatalogInputModelValidator.Validate(context);

        // Ensure all vocabularies exist
        var allVocabularyConfigs = _vocabulariesService.GetVocabularyConfigs(default).GetAwaiter().GetResult();

        for (var i = 0; i < inputModel.ThemeTaxonomy.Count(); i++)
        {
            var item = inputModel.ThemeTaxonomy.ElementAt(i);
            var propertyName = $"{nameof(inputModel.ThemeTaxonomy)}[{i}]";

            if (allVocabularyConfigs.SingleOrDefault(x => x.VocabularyIdentifier == item) is null)
            {
                result.Errors.Add(new(propertyName, $"The string '{item}' is not a vocabulary identifier."));
            }
        }

        if (!result.IsValid)
        {
            throw new ValidationException(result.Errors);
        }
    }
}
