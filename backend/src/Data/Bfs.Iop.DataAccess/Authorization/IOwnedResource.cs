namespace Bfs.Iop.DataAccess.Authorization;

/// <summary>
/// Resource that is owned by a organization.
/// </summary>
internal interface IOwnedResource : IAuthorizableResource
{
    string OwnerIdentifier { get; }
}
