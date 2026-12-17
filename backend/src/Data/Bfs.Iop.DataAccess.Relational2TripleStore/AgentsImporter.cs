using Bfs.Iop.Common.Serialization.Json;
using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.Abstractions.Exceptions;
using Bfs.Iop.DataAccess.Contracts;
using Bfs.Iop.DataAccess.Relational;
using Bfs.Iop.DataAccess.Relational.Extensions;
using Bfs.Iop.DataAccess.Relational.Mappings;
using Bfs.Iop.DataAccess.TripleStore.Extensions;
using Bfs.Iop.DataAccess.TripleStore.Helpers;
using Bfs.Iop.DataAccess.TripleStore.Mappings;
using Bfs.Iop.DataAccess.TripleStore.Rdf;
using Bfs.Iop.DataAccess.Vocabularies;
using Microsoft.EntityFrameworkCore;
using Semiodesk.Trinity;
using System.Text;
using VDS.RDF;
using RdfAgent = Bfs.Iop.DataAccess.TripleStore.Rdf.Agent;
using RdfVcard = Bfs.Iop.DataAccess.TripleStore.Rdf.VCard;

namespace Bfs.Iop.DataAccess.Relational2TripleStore;

internal sealed class AgentsImporter : IAgentsImporter
{
    private readonly IopDbContext _dbContext;
    private readonly IVocabulariesService _vocabulariesService;

    private readonly IStore _store;

    private readonly Dictionary<string, Guid> _vocabulariesIds = [];

    public AgentsImporter(
        IopDbContext dbContext, 
        IStore store,
        IVocabulariesService vocabulariesService)
    {
        _dbContext = dbContext;
        _store = store;
        _vocabulariesService = vocabulariesService;
    }

    public async Task<ImportResult> ImportAgentAsync(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var model = await GetAgentModelAsync(id, cancellationToken);

            AddAgentToStore(id, model);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return new ImportResult
            {
                FailureCount = 1,
                FailedItems = new Dictionary<Guid, string> { [id] = ex.Message }
            };
        }

        return new ImportResult { SuccessCount = 1 };
    }

    public async Task<ImportResult> ImportAllAgentsAsync(CancellationToken cancellationToken)
    {
        var failedItems = new Dictionary<Guid, string>();

        var dbQuery = _dbContext.CreateGetAgentsQuery(
            asNoTracking: true, 
            entityIncludeLevel: Relational.Services.EntityIncludeLevel.All);

        var agents = await dbQuery.ToListAsync(cancellationToken);

        foreach (var agent in agents)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                var model = agent.MapToAgentModel(_vocabulariesService);
                AddAgentToStore(agent.Id, model);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                failedItems[agent.Id] = ex.Message;
            }
        }

        return new ImportResult
        {
            SuccessCount = agents.Count - failedItems.Count,
            FailureCount = failedItems.Count,
            FailedItems = failedItems
        };
    }

    public string ExportAgent(Guid id)
    {
        var uri = UriHelper.CreateUriForMainResource(RdfAgent.RdfNamespace, RdfAgent.RdfResourceName, id);

        var model = _store.GetModel(uri);

        if (model is null || model.IsEmpty)
        {
            throw new NotFoundException($"Agent with id '{id}' not found in the triple store.");
        }

        using var stream = new MemoryStream();

        model.Write(stream, RdfSerializationFormat.Turtle, RdfOntology.NamespaceMapper);
        
        return Encoding.UTF8.GetString(stream.ToArray());
    }

    private async Task<AgentModel> GetAgentModelAsync(Guid id, CancellationToken cancellationToken)
    {
        var queryRe = _dbContext.CreateGetAgentsQuery(asNoTracking: true, Relational.Services.EntityIncludeLevel.All, x => x.Id == id);
        var agentRe = await queryRe.SingleOrDefaultAsync(cancellationToken);

        return (agentRe?.MapToAgentModel(_vocabulariesService))
            ?? throw new InvalidOperationException($"Agent with id '{id}' not found.");
    }

    private async Task<AgentInputModel> GetAgentInputModelAsync(Guid id, CancellationToken cancellationToken)
    {
        var queryRe = _dbContext.CreateGetAgentsQuery(asNoTracking: true, Relational.Services.EntityIncludeLevel.All, x => x.Id == id);
        var agentRe = await queryRe.SingleOrDefaultAsync(cancellationToken);
        var agentModel = (agentRe?.MapToAgentModel(_vocabulariesService))
            ?? throw new InvalidOperationException($"Agent with id '{id}' not found.");

        using var stream = IopJsonSerializer.Serialize(agentModel);
        return IopJsonSerializer.DeserializeStreamData<AgentInputModel>(stream, true);
    }

    private void AddAgentToStore(Guid id, AgentModel model)
    {
        var uri = UriHelper.CreateUriForMainResource(RdfAgent.RdfNamespace, RdfAgent.RdfResourceName, id);

        if (_store.GetModel(uri) is not null)
        {
            _store.RemoveModel(uri);
        }

        var agent = _store.CreateResource<RdfAgent>(id);

        MapFromAgentModel(agent, model);

        var properties = agent.GetResourceProperties();

        foreach (var item in properties)
        {
            item.Commit();
        }

        agent.Commit();
    }

    private void MapFromAgentModel(RdfAgent agent, AgentModel model)
    {
        ArgumentNullException.ThrowIfNull(agent, nameof(agent));
        ArgumentNullException.ThrowIfNull(model, nameof(model));

        agent.Identifier = model.Identifier;

        agent.ContactPoint ??= agent.Model.CreateResource<RdfVcard>(UriHelper.CreateUriForResource(agent.Uri, RdfVcard.RdfResourceName));
        agent.ContactPoint.MapFromVCardModel(model.ContactPoint!);

        agent.PrefLabel.MapFromMultiLanguageModel(model.PrefLabel);
        agent.Name.MapFromMultiLanguageModel(model.Name);
        agent.Description.MapFromMultiLanguageModel(model.Description);

        agent.HomePage = string.IsNullOrWhiteSpace(model.HomePage) ? null : new UriRef(model.HomePage);

        agent.SubOrganizationOf = model.SubOrganizationOf is null
            ? null
            : UriHelper.CreateUriForMainResource(RdfAgent.RdfNamespace, RdfAgent.RdfResourceName, model.SubOrganizationOf.Id);

        agent.Images.Clear();
        foreach (var image in model.Images)
        {
            agent.Images.Add(new UriRef(image.Uri));
        }

        agent.Spatial.Clear();
        foreach (var spatial in model.Spatial)
        {
            agent.Spatial.Add(spatial);
        }

        agent.Classification = model.Classification is null
            ? null
            : GetCodeListEntryUri<LegalFormVocabulary>(model.Classification.Code);

        agent.SpatialCH.Clear();
        foreach (var spatialCH in model.SpatialCH)
        {
            agent.SpatialCH.Add(GetCodeListEntryUri<SpatialCHVocabulary>(spatialCH.Code));
        }

        agent.AdmsIdentifiers.Clear();

        if (!string.IsNullOrWhiteSpace(model.Uid))
        {
            var admsIdentifierUri = UriHelper.CreateUriForResource(agent.Uri, $"{AdmsIdentifier.RdfResourceName}_0");
            var admsIdentifier = agent.Model.CreateResource<AdmsIdentifier>(admsIdentifierUri);

            admsIdentifier.Notation = model.Uid;
            admsIdentifier.SchemaAgency = "UID";

            agent.AdmsIdentifiers.Add(admsIdentifier);
        }

        agent.CreatedAt = model.System.CreatedAt.UtcDateTime;
        agent.ModifiedAt = model.System.ModifiedAt?.UtcDateTime;
        agent.CreationType = model.System.CreationType is null
            ? null
            : new UriRef($"{RdfOntology.MdsData.Namespace}{model.System.CreationType!}");
    }

    private UriRef GetCodeListEntryUri<T>(string value) where T : IdentifiedVocabularyBase, new()
    {
        var a = new T();

        if (!_vocabulariesIds.TryGetValue(a.Identifier, out Guid conceptId))
        {
            var configs = _vocabulariesService.GetVocabularyConfigs().GetAwaiter().GetResult();
            var config = configs.Single(x => x.VocabularyIdentifier == a.Identifier);
            conceptId = _dbContext.IopConcepts.Single(x => x.Identifiers.Contains(config.ConceptIdentifier) && x.Version == config.ConceptVersion).Id;
            _vocabulariesIds[a.Identifier] = conceptId;
        }

        return UriHelper.CreateUriForCodeListEntry(conceptId, value);
    }
}

public interface IAgentsImporter
{
    Task<ImportResult> ImportAgentAsync(Guid id, CancellationToken cancellationToken);

    Task<ImportResult> ImportAllAgentsAsync(CancellationToken cancellationToken);

    string ExportAgent(Guid id);
}