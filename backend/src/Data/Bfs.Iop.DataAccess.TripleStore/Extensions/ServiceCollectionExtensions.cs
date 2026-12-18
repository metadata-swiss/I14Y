using Bfs.Iop.DataAccess.Authorization;
using Bfs.Iop.DataAccess.TripleStore.Contracts;
using Bfs.Iop.DataAccess.TripleStore.Rdf;
using Bfs.Iop.DataAccess.TripleStore.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Semiodesk.Trinity;
using Semiodesk.Trinity.Store.Fuseki;

namespace Bfs.Iop.DataAccess.TripleStore.Extensions;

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

        var connectionString = options.GetConnectionString();

        services.AddScoped(_ => StoreFactory.CreateStore(connectionString));

        services.AddAuthorizationServices();
        services.AddRdfServices();

        return services;
    }

    private static IServiceCollection AddAuthorizationServices(this IServiceCollection services)
    {
        // TryAdd is used because the relational data access registers the same services.
        services.TryAddScoped<IRegistrationStatusPolicyService, RegistrationStatusPolicyService>();
        services.TryAddScoped<IPublicationLevelPolicyService, PublicationLevelPolicyService>();
        services.TryAddScoped<IEntityAuthorizationService, EntityAuthorizationService>();
        services.TryAddScoped<IPublishableEntityAuthorizationService, PublishableEntityAuthorizationService>();
        return services;
    }

    private static IServiceCollection AddRdfServices(this IServiceCollection services)
    {
        services.AddScoped<IRdfAgentsService, AgentsService>();
        return services;
    }
}
