using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportesBarriales.Contratos;
using ReportesBarriales.Dominio;

namespace ReportesBarriales.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ContratacionesController(ReportesBarrialesContext context) : ControllerBase
{
    [HttpGet("tipos")]
    public async Task<ActionResult<IReadOnlyList<TipoContratacionDto>>> ListarTipos(CancellationToken cancellationToken)
    {
        var items = await context.TipoContratacion.AsNoTracking().OrderBy(x => x.MontoMinimo)
            .Select(x => new TipoContratacionDto(x.TipoContratacionId, x.Nombre,
                x.MontoMinimo, x.MontoMaximo, x.PlazoDias))
            .ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpPost("tipos")]
    public async Task<ActionResult<TipoContratacionDto>> CrearTipo(
        CrearTipoContratacionDto solicitud, CancellationToken cancellationToken)
    {
        if (solicitud.MontoMaximo < solicitud.MontoMinimo)
            return BadRequest("El monto máximo no puede ser menor al monto mínimo.");
        if (await context.TipoContratacion.AnyAsync(x => x.Nombre == solicitud.Nombre, cancellationToken))
            return Conflict("Ya existe un tipo de contratación con ese nombre.");

        var tipo = new TipoContratacion
        {
            Nombre = solicitud.Nombre.Trim(),
            MontoMinimo = solicitud.MontoMinimo,
            MontoMaximo = solicitud.MontoMaximo,
            PlazoDias = solicitud.PlazoDias
        };
        context.TipoContratacion.Add(tipo);
        await context.SaveChangesAsync(cancellationToken);
        var respuesta = new TipoContratacionDto(tipo.TipoContratacionId, tipo.Nombre,
            tipo.MontoMinimo, tipo.MontoMaximo, tipo.PlazoDias);
        return CreatedAtAction(nameof(ListarTipos), new { }, respuesta);
    }

    [HttpGet("solicitudes")]
    public async Task<ActionResult<IReadOnlyList<SolicitudContratacionDto>>> ListarSolicitudes(
        CancellationToken cancellationToken)
    {
        var items = await (from solicitud in context.SolicitudContratacion.AsNoTracking()
                           join tipo in context.ContratacionTipo.AsNoTracking()
                               on solicitud.SolicitudId equals tipo.SolicitudId
                           orderby solicitud.FechaInicio descending
                           select new SolicitudContratacionDto(solicitud.SolicitudId,
                               solicitud.CodigoTramite, solicitud.FechaInicio,
                               solicitud.Estado, tipo.TipoContratacionId))
            .ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpPost("solicitudes")]
    public async Task<ActionResult<SolicitudContratacionDto>> CrearSolicitud(
        CrearSolicitudContratacionDto solicitudDto, CancellationToken cancellationToken)
    {
        var existeTipo = await context.TipoContratacion
            .AnyAsync(x => x.TipoContratacionId == solicitudDto.TipoContratacionId, cancellationToken);
        if (!existeTipo) return BadRequest("El tipo de contratación indicado no existe.");

        var solicitud = new SolicitudContratacion
        {
            CodigoTramite = $"SC-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"[..24],
            FechaInicio = DateOnly.FromDateTime(DateTime.UtcNow),
            Estado = "INICIADA"
        };
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        context.SolicitudContratacion.Add(solicitud);
        await context.SaveChangesAsync(cancellationToken);
        context.ContratacionTipo.Add(new ContratacionTipo
        {
            SolicitudId = solicitud.SolicitudId,
            TipoContratacionId = solicitudDto.TipoContratacionId
        });
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var respuesta = new SolicitudContratacionDto(solicitud.SolicitudId, solicitud.CodigoTramite,
            solicitud.FechaInicio, solicitud.Estado, solicitudDto.TipoContratacionId);
        return CreatedAtAction(nameof(ListarSolicitudes), new { }, respuesta);
    }
}
