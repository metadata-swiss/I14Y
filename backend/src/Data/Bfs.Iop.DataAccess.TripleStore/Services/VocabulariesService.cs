using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.Authorization;
using Bfs.Iop.DataAccess.Contracts;
using Bfs.Iop.DataAccess.TripleStore.Rdf;
using Bfs.Iop.DataAccess.Vocabularies;
using Bfs.Iop.Infrastructure.Security;
using Bfs.Iop.Infrastructure.Security.Services;
using Semiodesk.Trinity;
using System.Collections.Concurrent;

namespace Bfs.Iop.DataAccess.TripleStore.Services;

internal sealed class VocabulariesService : RdfService<VocabularyConfig>, IVocabulariesService
{
    private readonly IStore _store;

    private readonly ConcurrentDictionary<string, VocabularyModel> _vocabularysCache = new();
    private readonly SemaphoreSlim _vocabularysCacheLock = new(initialCount: 1, maxCount: 1);

    public VocabulariesService(
        IStore store,
        IResourceAuthorizationService resourceAuthorizationService, 
        IUserContextService userContextService) : base(resourceAuthorizationService, userContextService)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    protected override IEnumerable<BusinessRole> AllowedBusinessRolesToCreateUpdateDeleteResource =>
        [
            BusinessRole.InteroperabilityService
        ];

    public Task<Guid> AddVocabularyConfig(VocabularyConfigInputModel model, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task BuildAllVocabulariesInCache(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task DeleteVocabularyConfig(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<VocabularyModel> GetVocabulary(string vocabularyIdentifier, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<VocabularyConfigModel> GetVocabularyConfig(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<VocabularyConfigModel>> GetVocabularyConfigs(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<T?> TryGetVocabulary<T>(CancellationToken cancellationToken = default) where T : IdentifiedVocabularyBase, new()
    {
        throw new NotImplementedException();
    }

    public Task<VocabularyModel?> TryGetVocabulary(string vocabularyIdentifier, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task UpdateVocabularyConfig(Guid id, VocabularyConfigInputModel model, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    protected override Task<VocabularyConfig> GetEnsuredResourceForAuthorization(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
