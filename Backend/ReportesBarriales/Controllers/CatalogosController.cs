using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportesBarriales.Contratos;

namespace ReportesBarriales.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CatalogosController(ReportesBarrialesContext context) : ControllerBase
{
    [HttpGet("categorias-reportes")]
    public async Task<ActionResult<IReadOnlyList<CatalogoReporteDto>>> Categorias(CancellationToken cancellationToken)
    {
        var items = await context.CategoriaReporte.AsNoTracking()
            .OrderBy(x => x.Nombre)
            .Select(x => new CatalogoReporteDto(x.CategoriaId, x.Nombre))
            .ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("estados-reportes")]
    public async Task<ActionResult<IReadOnlyList<CatalogoReporteDto>>> Estados(CancellationToken cancellationToken)
    {
        var items = await context.EstadoReporte.AsNoTracking()
            .OrderBy(x => x.EstadoReporteId)
            .Select(x => new CatalogoReporteDto(x.EstadoReporteId, x.Nombre, x.ColorHex))
            .ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("distritos")]
    public async Task<IActionResult> Distritos(CancellationToken cancellationToken)
    {
        var items = await context.Distrito.AsNoTracking()
            .OrderBy(x => x.Nombre)
            .Select(x => new { x.DistritoId, x.Nombre })
            .ToListAsync(cancellationToken);
        return Ok(items);
    }
}
