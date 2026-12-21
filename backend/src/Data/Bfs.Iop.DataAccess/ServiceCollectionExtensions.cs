using Bfs.Iop.DataAccess.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Bfs.Iop.DataAccess;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAuthorizationServices(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services, nameof(services));

        // TryAdd is used because both relational and triple store data access call this method.
        services.TryAddScoped<IRegistrationStatusPolicyService, RegistrationStatusPolicyService>();
        services.TryAddScoped<IPublicationLevelPolicyService, PublicationLevelPolicyService>();
        services.TryAddScoped<IResourceAuthorizationService, ResourceAuthorizationService>();
        services.TryAddScoped<IPublishableResourceAuthorizationService, PublishableResourceAuthorizationService>();

        return services;
    }
}
