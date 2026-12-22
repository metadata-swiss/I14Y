using Bfs.Iop.DataAccess.Contracts;
using Bfs.Iop.DataAccess.Relational;
using Bfs.Iop.DataAccess.Relational.Mappings;
using Bfs.Iop.DataAccess.TripleStore.Extensions;
using Bfs.Iop.DataAccess.TripleStore.Helpers;
using Bfs.Iop.DataAccess.TripleStore.Mappings;
using Bfs.Iop.DataAccess.TripleStore.Rdf;
using Microsoft.EntityFrameworkCore;
using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.Relational2TripleStore;

internal sealed class VocabulariesImporter : IVocabulariesImporter
{
    private readonly IopDbContext _dbContext;
    private readonly IStore _store;

    public VocabulariesImporter(
        IopDbContext dbContext,
        IStore store,
        IVocabulariesService vocabulariesService)
    {
        _dbContext = dbContext;
        _store = store;
    }

    public async Task<ImportResult> ImportVocabulariesAsync(CancellationToken cancellationToken = default)
    {
        _store.ExecuteNonQuery(new SparqlUpdate("DROP ALL"));

        var failedItems = new Dictionary<string, string>();

        var vocabularyConfigs = await _dbContext.VocabularyConfigs.ToListAsync(cancellationToken);

        foreach (var item in vocabularyConfigs)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                var conceptId = _dbContext.IopConcepts.Single(x => x.Identifiers.Contains(item.ConceptIdentifier) && x.Version == item.ConceptVersion).Id;
                
                if (!_store.ResourceExists<IopConcept>(conceptId))
                {
                    var dbConcept = _dbContext.IopConcepts
                        .Include(x => x.CodeListEntries)
                        .Single(x => x.Id == conceptId);
                   
                    AddConceptToTripleStore(dbConcept);
                }

                // Remove existing VocabularyConfig resource if it exists and add the new one from the relational database
                var uri = UriHelper.CreateUriForResource<VocabularyConfig>(item.Id);
                var model = _store.GetModel(uri);

                if (model is not null)
                {
                    _store.RemoveModel(uri);
                }

                AddVocabularyConfigToTripleStore(item, conceptId);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                failedItems[$"VocabularyConfig {item.Id}"] = ex.Message;
            }
        }

        return new ImportResult
        {
            SuccessCount = vocabularyConfigs.Count - failedItems.Count,
            FailureCount = failedItems.Count,
            FailedItems = failedItems
        };
    }

    private void AddConceptToTripleStore(Relational.Entities.IopConcept relationalConcept)
    {
        var concept = _store.CreateResource<IopConcept>(relationalConcept.Id);
        concept.Identifiers.AddRange([.. relationalConcept.Identifiers]);
        concept.CreatedAt = relationalConcept.CreatedAt.UtcDateTime;
        concept.ModifiedAt = relationalConcept.ModifiedAt?.UtcDateTime;
        concept.CreationType = relationalConcept.CreationType is null
            ? null
            : new UriRef($"{RdfOntology.MdsData.Namespace}{relationalConcept.CreationType!}");

        foreach (var item in relationalConcept.CodeListEntries!)
        {
            var entryUri = UriHelper.CreateUriForCodeListEntry(item.Id, item.Code);
            var entry = concept.Model.CreateResource<CodeListEntry>(entryUri);
            entry.Code = item.Code;
            entry.Name.MapFromMultiLanguageModel(item.Name.MapToMultiLanguageModel());
            concept.CodeListEntries.Add(entry);
        }

        foreach (var item in concept.GetResourceProperties())
        {
            item.Commit();
        }

        concept.Commit();
    }

    private void AddVocabularyConfigToTripleStore(Relational.Entities.VocabularyConfig item, Guid conceptId)
    {
        var config = _store.CreateResource<VocabularyConfig>(item.Id);

        config.Concept = UriHelper.CreateUriForResource<IopConcept>(conceptId);
        config.CreatedAt = item.CreatedAt.UtcDateTime;
        config.ModifiedAt = item.ModifiedAt?.UtcDateTime;
        config.CreationType = item.CreationType is null
            ? null
            : new UriRef($"{RdfOntology.MdsData.Namespace}{item.CreationType!}");

        config.VocabularyIdentifier = item.VocabularyIdentifier;
        config.Commit();
    }
}

public interface IVocabulariesImporter
{
    Task<ImportResult> ImportVocabulariesAsync(CancellationToken cancellationToken = default);
}