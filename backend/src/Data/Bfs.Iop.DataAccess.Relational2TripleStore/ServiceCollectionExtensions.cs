using Microsoft.Extensions.DependencyInjection;

namespace Bfs.Iop.DataAccess.Relational2TripleStore;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRelational2TripleStoreServices(this IServiceCollection serviceCollection)
    {
        ArgumentNullException.ThrowIfNull(serviceCollection, nameof(serviceCollection));

        serviceCollection
            .AddScoped<IAgentsImporter, AgentsImporter>()
            .AddScoped<IVocabulariesImporter, VocabulariesImporter>();

        return serviceCollection;
    }
}
