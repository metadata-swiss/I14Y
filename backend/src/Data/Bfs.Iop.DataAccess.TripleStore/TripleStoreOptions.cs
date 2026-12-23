namespace Bfs.Iop.DataAccess.TripleStore;

internal sealed class TripleStoreOptions
{
    public const string SectionName = "TripleStore";

    public string? Provider { get; init; }

    public string? Host { get; init; }

    public string? Username { get; init; }

    public string? Password { get; init; }

    public string? Dataset { get; init; }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Provider) || string.IsNullOrWhiteSpace(Host) || string.IsNullOrWhiteSpace(Dataset))
        {
            throw new InvalidOperationException($"Configuration section '{SectionName}' requires '{nameof(Provider)}', '{nameof(Host)}' and '{nameof(Dataset)}'.");
        }
    }

    public string GetConnectionString()
    {
        if (Username?.Contains(';') == true || Password?.Contains(';') == true)
        {
            throw new InvalidOperationException("TripleStore credentials must not contain ';' when using an unescaped connection string.");
        }

        return $"provider={Provider};host={Host};uid={Username};pw={Password};dataset={Dataset}";
    }
}
