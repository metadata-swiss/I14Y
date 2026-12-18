namespace Bfs.Iop.DataAccess.Authorization;

/// <summary>
/// Resource that is owned by a Publisher (Agent).
/// </summary>
internal interface IOwnedResource
{
    string OwnerIdentifier { get; }
}
