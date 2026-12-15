using Bfs.Iop.DataAccess.TripleStore.Rdf;
using Semiodesk.Trinity;
using System.Collections;
using System.Reflection;

namespace Bfs.Iop.DataAccess.TripleStore.Extensions;

internal static class MainResourceExtensions
{
    /// <summary>
    /// Returns all nested resources at any depth. Children are returned before their parents,
    /// so they can be committed before the resources that reference them.
    /// </summary>
    public static IReadOnlyCollection<Resource> GetResourceProperties(this MainResource resource)
    {
        ArgumentNullException.ThrowIfNull(resource, nameof(resource));

        var visited = new HashSet<Resource>(ReferenceEqualityComparer.Instance) { resource };

        return GetDescendants(resource, visited).ToList().AsReadOnly();
    }

    private static IEnumerable<Resource> GetDescendants(Resource resource, HashSet<Resource> visited)
    {
        foreach (var child in GetChildResources(resource))
        {
            // Skip resources already visited to avoid endless loops with circular references.
            if (!visited.Add(child))
            {
                continue;
            }

            foreach (var descendant in GetDescendants(child, visited))
            {
                yield return descendant;
            }

            yield return child;
        }
    }

    private static IEnumerable<Resource> GetChildResources(Resource resource)
    {
        var properties = resource.GetType()
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.GetIndexParameters().Length == 0 && p.CanRead);

        foreach (var property in properties)
        {
            var propertyType = property.PropertyType;

            if (typeof(Resource).IsAssignableFrom(propertyType))
            {
                if (property.GetValue(resource) is Resource child)
                {
                    yield return child;
                }
            }
            else if (propertyType != typeof(string)
                && typeof(IEnumerable).IsAssignableFrom(propertyType)
                && property.GetValue(resource) is IEnumerable items)
            {
                foreach (var item in items.OfType<Resource>())
                {
                    yield return item;
                }
            }
        }
    }
}
