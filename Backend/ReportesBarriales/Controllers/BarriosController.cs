using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ReportesBarriales.Contratos;
using ReportesBarriales.Dominio;

namespace ReportesBarriales.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class BarriosController(ReportesBarrialesContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BarrioDto>>> Listar(CancellationToken cancellationToken)
    {
        var barrios = await (from barrio in context.Barrio.AsNoTracking()
                             join relacion in context.DistritoBarrio.AsNoTracking() on barrio.BarrioId equals relacion.BarrioId
                             orderby barrio.Nombre
                             select new BarrioDto(barrio.BarrioId, barrio.Nombre, relacion.DistritoId, barrio.PoligonoGeojson))
            .ToListAsync(cancellationToken);

        return Ok(barrios);
    }

    [HttpGet("{barrioId:int}")]
    public async Task<ActionResult<BarrioDto>> Obtener(int barrioId, CancellationToken cancellationToken)
    {
        var barrio = await (from item in context.Barrio.AsNoTracking()
                            join relacion in context.DistritoBarrio.AsNoTracking() on item.BarrioId equals relacion.BarrioId
                            where item.BarrioId == barrioId
                            select new BarrioDto(item.BarrioId, item.Nombre, relacion.DistritoId, item.PoligonoGeojson))
            .FirstOrDefaultAsync(cancellationToken);

        return barrio is null ? NotFound() : Ok(barrio);
    }

    [HttpPost]
    public async Task<ActionResult<BarrioDto>> Crear(CrearBarrioDto solicitud, CancellationToken cancellationToken)
    {
        if (!await context.Distrito.AnyAsync(d => d.DistritoId == solicitud.DistritoId, cancellationToken))
            return BadRequest("El distrito indicado no existe.");

        var barrio = new Barrio { Nombre = solicitud.Nombre.Trim(), PoligonoGeojson = solicitud.PoligonoGeojson };
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        context.Barrio.Add(barrio);
        await context.SaveChangesAsync(cancellationToken);
        context.DistritoBarrio.Add(new DistritoBarrio { BarrioId = barrio.BarrioId, DistritoId = solicitud.DistritoId });
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var respuesta = new BarrioDto(barrio.BarrioId, barrio.Nombre, solicitud.DistritoId, barrio.PoligonoGeojson);
        return CreatedAtAction(nameof(Obtener), new { barrioId = barrio.BarrioId }, respuesta);
    }

    [HttpPost("{barrioId:int}/codigos-presidente")]
    [Authorize(Roles = "ADMINISTRADOR")]
    public async Task<ActionResult<CodigoPresidenteDto>> GenerarCodigoPresidente(
        int barrioId, CancellationToken cancellationToken)
    {
        if (!await context.Barrio.AnyAsync(b => b.BarrioId == barrioId, cancellationToken))
            return NotFound("Barrio no encontrado.");

        var codigoTexto = Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
        var codigo = new CodigoPresidente
        {
            CodigoUnico = codigoTexto,
            FechaExpiracion = FechaUtc.Ahora.AddDays(7)
        };
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        context.CodigoPresidente.Add(codigo);
        await context.SaveChangesAsync(cancellationToken);
        context.BarrioCodigoPresidente.Add(new BarrioCodigoPresidente
        {
            BarrioId = barrioId,
            CodigoId = codigo.CodigoId
        });
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Created($"api/barrios/{barrioId}/codigos-presidente/{codigo.CodigoId}",
            new CodigoPresidenteDto(codigo.CodigoId, codigo.CodigoUnico, codigo.FechaExpiracion));
    }

    [HttpDelete("{barrioId:int}/codigos-presidente/{codigoId:int}")]
    public async Task<IActionResult> RevocarCodigoPresidente(
        int barrioId, int codigoId, CancellationToken cancellationToken)
    {
        var relacion = await context.BarrioCodigoPresidente
            .FirstOrDefaultAsync(x => x.BarrioId == barrioId && x.CodigoId == codigoId, cancellationToken);
        if (relacion is null) return NotFound("Código no encontrado para este barrio.");

        var codigo = await context.CodigoPresidente.FindAsync([codigoId], cancellationToken);
        if (codigo is null) return NotFound("Código no encontrado.");
        codigo.Usado = true;
        await context.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
