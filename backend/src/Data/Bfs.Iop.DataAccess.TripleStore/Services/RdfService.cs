using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.TripleStore.Extensions;
using Bfs.Iop.DataAccess.TripleStore.Rdf;
using Bfs.Iop.Infrastructure.Security.Services;

namespace Bfs.Iop.DataAccess.TripleStore.Services;

internal abstract class RdfService<TResource> where TResource : MainResource
{
    protected readonly IUserContextService _userContextService;

    protected RdfService(IUserContextService userContextService) => _userContextService = userContextService;

    protected virtual void CommitResource(TResource resource)
    {
        if (resource.CreatedAt == default)
        {
            resource.CreatedAt = DateTime.UtcNow;
            resource.CreationType =_userContextService.IsTechnicalUser() 
                ? CreationType.Automated.ToString()
                : CreationType.Manual.ToString();
        }
        else
        {
            resource.ModifiedAt = DateTime.UtcNow;
        }

        // Get all the child Resources to commit them before the main resource.
        foreach (var child in resource.GetResourceProperties())
        {
            child.Commit();
        }

        resource.Commit();
    }
}
