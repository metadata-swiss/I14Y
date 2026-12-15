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
//[Authorize]
public class DebugController : ControllerBase
{
    private readonly IAgentsImporter _agentsImporter;

    public DebugController(IAgentsImporter agentsImporter)
    {
        _agentsImporter = agentsImporter;
    }

    [HttpPost("agents/to-triple-store/{id:guid}")]
    [Ok(typeof(object))]
    public async Task<IActionResult> PostAgentAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await _agentsImporter.ImportAgentAsync(id, cancellationToken);
        return Ok(result);
    }

    [HttpPost("agents/to-triple-store")]
    [Ok(typeof(object))]
    public async Task<IActionResult> PostAgentsAsync(CancellationToken cancellationToken)
    {
        var result = await _agentsImporter.ImportAllAgentsAsync(cancellationToken);
        return Ok(result);
    }
}
