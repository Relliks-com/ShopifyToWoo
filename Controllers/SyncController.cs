using Microsoft.AspNetCore.Mvc;
using ShopifyWooSync.Application.Interfaces;
using ShopifyWooSync.Models.SyncModels;

namespace ShopifyWooSync.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class SyncController : ControllerBase
{
    private readonly ISyncOrchestrator _syncOrchestrator;

    public SyncController(ISyncOrchestrator syncOrchestrator)
    {
        _syncOrchestrator = syncOrchestrator;
    }

    [HttpPost("collection")]
    [ProducesResponseType(typeof(SyncResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(SyncResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SyncCollectionAsync([FromBody] SyncRequest request, CancellationToken cancellationToken)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.CollectionUrl))
        {
            return BadRequest(new SyncResponse { Errors = ["CollectionUrl is required."] });
        }

        var result = await _syncOrchestrator.SyncCollectionAsync(request, cancellationToken);
        if (result.Errors.Count > 0 && result.ImportedProducts == 0)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}
