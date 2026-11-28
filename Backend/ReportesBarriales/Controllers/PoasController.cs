using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportesBarriales.Contratos;
using ReportesBarriales.Dominio;

namespace ReportesBarriales.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PoasController(ReportesBarrialesContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PoaDto>>> Listar(CancellationToken cancellationToken)
    {
        var items = await context.Poa.AsNoTracking().OrderByDescending(x => x.Gestion)
            .Select(x => new PoaDto(x.PoaId, x.Gestion, x.Denominacion))
            .ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult<PoaDto>> Crear(CrearPoaDto solicitud, CancellationToken cancellationToken)
    {
        if (await context.Poa.AnyAsync(x => x.Gestion == solicitud.Gestion, cancellationToken))
            return Conflict("Ya existe un POA para esa gestión.");

        var poa = new Poa { Gestion = solicitud.Gestion, Denominacion = solicitud.Denominacion.Trim() };
        context.Poa.Add(poa);
        await context.SaveChangesAsync(cancellationToken);
        var respuesta = new PoaDto(poa.PoaId, poa.Gestion, poa.Denominacion);
        return CreatedAtAction(nameof(Listar), new { }, respuesta);
    }

    [HttpGet("partidas")]
    public async Task<ActionResult<IReadOnlyList<PartidaDto>>> ListarPartidas(CancellationToken cancellationToken)
    {
        var items = await context.Partida.AsNoTracking().OrderBy(x => x.CodigoPartida)
            .Select(x => new PartidaDto(x.PartidaId, x.CodigoPartida, x.NombrePartida, x.MontoTecho))
            .ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpPost("partidas")]
    public async Task<ActionResult<PartidaDto>> CrearPartida(CrearPartidaDto solicitud, CancellationToken cancellationToken)
    {
        if (await context.Partida.AnyAsync(x => x.CodigoPartida == solicitud.CodigoPartida, cancellationToken))
            return Conflict("Ya existe una partida con ese código.");
        var partida = new Partida
        {
            CodigoPartida = solicitud.CodigoPartida.Trim(),
            NombrePartida = solicitud.NombrePartida.Trim(),
            MontoTecho = solicitud.MontoTecho
        };
        context.Partida.Add(partida);
        await context.SaveChangesAsync(cancellationToken);
        var respuesta = new PartidaDto(partida.PartidaId, partida.CodigoPartida, partida.NombrePartida, partida.MontoTecho);
        return CreatedAtAction(nameof(ListarPartidas), new { }, respuesta);
    }

    [HttpPost("{poaId:int}/partidas")]
    public async Task<IActionResult> AsignarPartida(
        int poaId, AsignarPartidaPoaDto solicitud, CancellationToken cancellationToken)
    {
        if (!await context.Poa.AnyAsync(x => x.PoaId == poaId, cancellationToken)) return NotFound("POA no encontrado.");
        if (!await context.Partida.AnyAsync(x => x.PartidaId == solicitud.PartidaId, cancellationToken))
            return BadRequest("La partida indicada no existe.");
        if (await context.PoaPartida.AnyAsync(x => x.PartidaId == solicitud.PartidaId, cancellationToken))
            return Conflict("La partida ya está vinculada a un POA.");

        context.PoaPartida.Add(new PoaPartida { PoaId = poaId, PartidaId = solicitud.PartidaId });
        await context.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpGet("{poaId:int}/partidas")]
    public async Task<ActionResult<IReadOnlyList<PartidaDto>>> PartidasDePoa(int poaId, CancellationToken cancellationToken)
    {
        var items = await (from relacion in context.PoaPartida.AsNoTracking()
                           join partida in context.Partida.AsNoTracking() on relacion.PartidaId equals partida.PartidaId
                           where relacion.PoaId == poaId
                           orderby partida.CodigoPartida
                           select new PartidaDto(partida.PartidaId, partida.CodigoPartida,
                               partida.NombrePartida, partida.MontoTecho))
            .ToListAsync(cancellationToken);
        return Ok(items);
    }
}
