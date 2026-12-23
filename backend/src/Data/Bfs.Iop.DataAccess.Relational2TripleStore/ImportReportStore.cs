using Bfs.Iop.DataAccess.Relational2TripleStore.Contracts;
using Semiodesk.Trinity;
using System.Text.Json;

namespace Bfs.Iop.DataAccess.Relational2TripleStore;

internal sealed class ImportReportStore : IImportReportStore
{
    public const string ReportGraphUri = "https://register.ld.admin.ch/mds/graphs/import-report";

    private static readonly UriRef GraphUri = new(ReportGraphUri);
    private static readonly UriRef ReportUri = new($"{ReportGraphUri}/report");
    private static readonly Property ContentProperty = new(new UriRef("https://schema.ld.admin.ch/mds/importReportContent"));

    private readonly IStore _store;

    public ImportReportStore(IStore store)
    {
        _store = store;
    }

    public void Save(ImportReport report)
    {
        ArgumentNullException.ThrowIfNull(report, nameof(report));

        if (_store.GetModel(GraphUri) is not null)
        {
            _store.RemoveModel(GraphUri);
        }

        var model = _store.CreateModel(GraphUri);
        var resource = model.CreateResource(ReportUri);
        resource.AddProperty(ContentProperty, JsonSerializer.Serialize(report));
        resource.Commit();
    }

    public ImportReport? Get()
    {
        var model = _store.GetModel(GraphUri);

        if (model is null || model.IsEmpty || !model.ContainsResource(ReportUri))
        {
            return null;
        }

        var json = model.GetResource(ReportUri).GetValue(ContentProperty) as string;

        return string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<ImportReport>(json);
    }
}
