using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ReportesBarriales.Controllers;

[ApiController]
[Route("api/health")]
public sealed class HealthController(ReportesBarrialesContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var databaseAvailable = await context.Database.CanConnectAsync(cancellationToken);
        return Ok(new
        {
            api = "ok",
            database = databaseAvailable ? "ok" : "unavailable",
            checkedAt = DateTimeOffset.UtcNow
        });
    }
}
