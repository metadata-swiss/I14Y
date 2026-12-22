using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.Authorization;
using Bfs.Iop.DataAccess.TripleStore.Extensions;
using Bfs.Iop.DataAccess.TripleStore.Rdf;
using Bfs.Iop.Infrastructure.Security.Services;
using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Services;

internal abstract class RdfService<TResource> : AuthorizedResourceServiceBase<TResource> where TResource : MainResource
{
    protected RdfService(
        IResourceAuthorizationService resourceAuthorizationService,
        IUserContextService userContextService) : base(resourceAuthorizationService, userContextService)
    { }

    protected virtual void CommitResource(TResource resource)
    {
        if (resource.CreatedAt == default)
        {
            var creationType = _userContextService.IsTechnicalUser()
                ? CreationType.Automated
                : CreationType.Manual;

            resource.CreatedAt = DateTime.UtcNow;
            resource.CreationType = new UriRef($"{RdfOntology.MdsData.Namespace}{creationType}");
        }
        else
        {
            resource.ModifiedAt = DateTime.UtcNow;
        }

        // Trinity uses a NoOpTransaction, so these commits are not atomic:
        // if a later commit fails, the graph can be left partially written.
        // Get all the child Resources to commit them before the main resource.
        foreach (var child in resource.GetResourceProperties())
        {
            child.Commit();
        }

        resource.Commit();
    }
}
