using Bfs.Iop.DataAccess.TripleStore.Contracts;
using Bfs.Iop.DataAccess.TripleStore.Rdf;
using Bfs.Iop.DataAccess.TripleStore.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Semiodesk.Trinity;
using Semiodesk.Trinity.Store.Fuseki;

namespace Bfs.Iop.DataAccess.TripleStore;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTripleStoreServices(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services, nameof(services));
        ArgumentNullException.ThrowIfNull(configuration, nameof(configuration));

        MappingDiscovery.RegisterAssembly(typeof(Agent).Assembly);
        StoreFactory.LoadProvider<FusekiStoreProvider>();

        var options = configuration.GetSection(TripleStoreOptions.SectionName).Get<TripleStoreOptions>()
            ?? throw new InvalidOperationException($"Configuration section '{TripleStoreOptions.SectionName}' is missing.");

        options.Validate();

        var connectionString = options.GetConnectionString();

        services.AddScoped(_ => StoreFactory.CreateStore(connectionString));

        services.AddAuthorizationServices();
        services.AddRdfServices();

        return services;
    }

    private static IServiceCollection AddRdfServices(this IServiceCollection services)
    {
        services.AddScoped<IRdfAgentsService, AgentsService>();
        return services;
    }
}
