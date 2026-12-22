using Bfs.Iop.DataAccess.Relational2TripleStore.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace Bfs.Iop.DataAccess.Relational2TripleStore;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRelational2TripleStoreServices(this IServiceCollection serviceCollection)
    {
        ArgumentNullException.ThrowIfNull(serviceCollection, nameof(serviceCollection));

        serviceCollection
            .AddScoped<IAgentsImporter, AgentsImporter>()
            .AddScoped<IVocabulariesImporter, VocabulariesImporter>()
            .AddScoped<IImportReportStore, ImportReportStore>()
            .AddSingleton<ImportJobRunner>()
            .AddSingleton<IImportJobRunner>(sp => sp.GetRequiredService<ImportJobRunner>())
            .AddHostedService<ImportBackgroundService>();

        return serviceCollection;
    }
}
