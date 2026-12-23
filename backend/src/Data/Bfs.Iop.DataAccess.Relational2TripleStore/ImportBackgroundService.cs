using Bfs.Iop.DataAccess.Relational2TripleStore.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.Relational2TripleStore;

internal sealed class ImportBackgroundService : BackgroundService
{
    private readonly ImportJobRunner _runner;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ImportBackgroundService> _logger;

    public ImportBackgroundService(
        ImportJobRunner runner,
        IServiceScopeFactory scopeFactory,
        ILogger<ImportBackgroundService> logger)
    {
        _runner = runner;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var _ in _runner.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await RunImportAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Triple store import failed.");
            }
            finally
            {
                _runner.Complete();
            }
        }
    }

    private async Task RunImportAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var services = scope.ServiceProvider;

        var reportStore = services.GetRequiredService<IImportReportStore>();
        var report = new ImportReport { Status = ImportStatus.Running, StartedAt = DateTimeOffset.UtcNow };

        try
        {
            services.GetRequiredService<IStore>().ExecuteNonQuery(new SparqlUpdate("DROP ALL"));
            reportStore.Save(report);

            await RunSectionAsync(report, reportStore, "Vocabularies",
                ct => services.GetRequiredService<IVocabulariesImporter>().ImportVocabulariesAsync(ct), cancellationToken);

            await RunSectionAsync(report, reportStore, "Agents",
                ct => services.GetRequiredService<IAgentsImporter>().ImportAgentsAsync(ct), cancellationToken);

            report.Status = report.Sections.Any(x => x.Error is not null || x.FailureCount > 0) 
                ? ImportStatus.Failed 
                : ImportStatus.Completed;
        }
        catch (Exception ex)
        {
            report.Status = ImportStatus.Failed;
            report.Error = ex.Message;
            throw;
        }
        finally
        {
            report.FinishedAt = DateTimeOffset.UtcNow;
            reportStore.Save(report);
        }
    }

    private static async Task RunSectionAsync(
        ImportReport report,
        IImportReportStore reportStore,
        string section,
        Func<CancellationToken, Task<ImportResult>> import,
        CancellationToken cancellationToken)
    {
        var startedAt = DateTimeOffset.UtcNow;
        ImportResult result;

        try
        {
            result = await import(cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            result = new ImportResult { Error = ex.Message };
        }

        report.Sections.Add(result with { Section = section, StartedAt = startedAt, FinishedAt = DateTimeOffset.UtcNow });
        reportStore.Save(report);
    }
}
