using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.Contracts;
using Bfs.Iop.DataAccess.Relational.Entities;

namespace Bfs.Iop.DataAccess.Relational.Mappings;

internal static class DcatCatalogMappingExtensions
{
    public static DcatCatalogModel MapToDcatCatalogModel(this DcatCatalog entity, IVocabulariesService vocabulariesService)
    {
        ArgumentNullException.ThrowIfNull(entity, nameof(entity));
        ArgumentNullException.ThrowIfNull(vocabulariesService, nameof(vocabulariesService));

        return new()
        {
            DataServices = [.. entity.DataServices.Select(ds => new IdModel
            {
                Id = ds.DataServiceId
            })],
            Datasets = [.. entity.Datasets.Select(d => new IdModel
            {
                Id = d.DatasetId
            })],
            Description = entity.Description.MapToMultiLanguageModel(),
            Id = entity.Id,
            Publisher = entity.Publisher is not null
                ? entity.Publisher.MapToIdentifierNameModel()
                : new()
                {
                    Identifier = entity.ExternalPublisherIdentifier,
                    Name = entity.ExternalPublisherName?.MapToMultiLanguageModel()
                },
            Tenant = entity.Tenant.MapToAgentModel(vocabulariesService),
            System = entity.MapSystemInfoToSystemInfoModel(),
            Title = entity.Title.MapToMultiLanguageModel(),
            ThemeTaxonomy = entity.ThemeTaxonomy ?? []
        };
    }

    public static DcatCatalog MapToDcatCatalog(
        this DcatCatalogInputModel model, 
        Guid tenantId, 
        Guid? publisherId, 
        DcatCatalog? entity = null)
    {
        ArgumentNullException.ThrowIfNull(model, nameof(model));

        entity ??= new();

        entity.DataServices = [.. model.DataServices.Select(ds => new DcatCatalogDataService
        {
            DataServiceId = ds.Id
        })];
        entity.Datasets = [.. model.Datasets.Select(d => new DcatCatalogDataset
        {
            DatasetId = d.Id
        })];
        entity.Description = model.Description.MapToMultiLanguage();
        entity.ExternalPublisherIdentifier = publisherId is null ? model.Publisher.Identifier : null;
        entity.ExternalPublisherName = publisherId is null ? model.Publisher.Name?.MapToMultiLanguage() : null;
        entity.PublisherId = publisherId;
        entity.TenantId = tenantId;
        entity.ThemeTaxonomy = model.ThemeTaxonomy.ToArray();
        entity.Title = model.Title.MapToMultiLanguage();

        return entity;
    }
}
