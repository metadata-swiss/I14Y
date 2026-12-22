using Bfs.Iop.Common.Api.Attributes;
using Bfs.Iop.DataAccess.Relational2TripleStore;
using Bfs.Iop.DataAccess.Relational2TripleStore.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Bfs.Iop.Core.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TripleStoreController : ControllerBase
{
    private readonly IAgentsImporter _agentsImporter;
    private readonly IImportJobRunner _importJobRunner;
    private readonly IImportReportStore _importReportStore;

    public TripleStoreController(
        IAgentsImporter agentsImporter,
        IImportJobRunner importJobRunner,
        IImportReportStore importReportStore)
    {
        _agentsImporter = agentsImporter;
        _importJobRunner = importJobRunner;
        _importReportStore = importReportStore;
    }

    //[Authorize]
    [HttpPost("import")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [Unauthorized]
    [Conflict]
    public IActionResult PostImport()
    {
        return _importJobRunner.TryStart()
            ? Accepted()
            : Conflict("An import is already running.");
    }

    //[Authorize]
    [HttpGet("import/report")]
    [Ok(typeof(ImportReport))]
    [NotFound]
    [Unauthorized]
    public IActionResult GetImportReport()
    {
        var report = _importReportStore.Get();
        return report is null ? NotFound() : Ok(report);
    }

    [HttpGet("agents/ttl/{id:guid}")]
    [Ok(typeof(string))]
    public IActionResult GetAgentTtl(Guid id)
    {
        var text = _agentsImporter.ExportAgent(id);
        return Content(text, "text/turtle");
    }
}
