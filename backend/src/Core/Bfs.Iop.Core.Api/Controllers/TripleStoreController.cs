using Bfs.Iop.Common.Api.Attributes;
using Bfs.Iop.DataAccess.Relational2TripleStore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Bfs.Iop.Core.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TripleStoreController : ControllerBase
{
    private readonly IAgentsImporter _agentsImporter;
    private readonly IVocabulariesImporter _vocabulariesImporter;

    public TripleStoreController(
        IAgentsImporter agentsImporter,
        IVocabulariesImporter vocabulariesImporter)
    {
        _agentsImporter = agentsImporter;
        _vocabulariesImporter = vocabulariesImporter;
    }

    [Authorize]
    [HttpPost("agents/to-triple-store/{id:guid}")]
    [Ok(typeof(object))]
    public async Task<IActionResult> PostAgentAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await _agentsImporter.ImportAgentAsync(id, cancellationToken);
        return Ok(result);
    }

    [Authorize]
    [HttpPost("agents/to-triple-store")]
    [Ok(typeof(object))]
    public async Task<IActionResult> PostAgentsAsync(CancellationToken cancellationToken)
    {
        var result = await _agentsImporter.ImportAgentsAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("agents/ttl/{id:guid}")]
    [Ok(typeof(string))]
    public IActionResult GetAgentTtl(Guid id)
    {
        var text = _agentsImporter.ExportAgent(id);
        return Content(text, "text/turtle");
    }

    //[Authorize]
    [HttpPost("vocabularyConfigs/to-triple-store")]
    [Ok(typeof(object))]
    public async Task<IActionResult> PostVocabularyConfigsAsync(CancellationToken cancellationToken)
    {
        var result = await _vocabulariesImporter.ImportVocabulariesAsync(cancellationToken);
        return Ok(result);
    }
}
