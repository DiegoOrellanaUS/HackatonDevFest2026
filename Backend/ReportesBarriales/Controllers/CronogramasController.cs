using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportesBarriales.Contratos;
using ReportesBarriales.Dominio;

namespace ReportesBarriales.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CronogramasController(ReportesBarrialesContext context) : ControllerBase
{
    [HttpGet("proyectos/{proyectoId:int}/hitos")]
    public async Task<ActionResult<IReadOnlyList<HitoDto>>> Listar(
        int proyectoId, CancellationToken cancellationToken)
    {
        var items = await (from relacion in context.ProyectoCronogramaHito.AsNoTracking()
                           join hito in context.HitoCronograma.AsNoTracking() on relacion.HitoId equals hito.HitoId
                           where relacion.ProyectoId == proyectoId
                           orderby hito.FechaInicio
                           select new HitoDto(hito.HitoId, hito.TituloActividad,
                               hito.FechaInicio, hito.FechaFin, hito.PorcentajeAvance,
                               relacion.ProyectoId, relacion.UsuarioResponsableId))
            .ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpPost("proyectos/{proyectoId:int}/hitos")]
    public async Task<ActionResult<HitoDto>> Crear(
        int proyectoId, CrearHitoDto solicitud, CancellationToken cancellationToken)
    {
        var proyecto = await context.Proyecto.AsNoTracking()
            .FirstOrDefaultAsync(x => x.ProyectoId == proyectoId, cancellationToken);
        if (proyecto is null) return NotFound("Proyecto no encontrado.");
        if (proyecto.Estado != "APROBADO")
            return Conflict("El cronograma solo se puede registrar para proyectos aprobados.");
        if (!await context.Usuario.AnyAsync(x => x.UsuarioId == solicitud.UsuarioResponsableId, cancellationToken))
            return BadRequest("El usuario responsable no existe.");
        if (solicitud.FechaFin < solicitud.FechaInicio)
            return BadRequest("La fecha fin debe ser igual o posterior a la fecha inicio.");

        var hito = new HitoCronograma
        {
            TituloActividad = solicitud.TituloActividad.Trim(),
            FechaInicio = solicitud.FechaInicio,
            FechaFin = solicitud.FechaFin,
            PorcentajeAvance = 0
        };
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        context.HitoCronograma.Add(hito);
        await context.SaveChangesAsync(cancellationToken);
        context.ProyectoCronogramaHito.Add(new ProyectoCronogramaHito
        {
            ProyectoId = proyectoId,
            HitoId = hito.HitoId,
            UsuarioResponsableId = solicitud.UsuarioResponsableId
        });
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var respuesta = new HitoDto(hito.HitoId, hito.TituloActividad, hito.FechaInicio,
            hito.FechaFin, hito.PorcentajeAvance, proyectoId, solicitud.UsuarioResponsableId);
        return CreatedAtAction(nameof(Listar), new { proyectoId }, respuesta);
    }

    [HttpPatch("proyectos/{proyectoId:int}/hitos/{hitoId:int}/avance")]
    public async Task<ActionResult<HitoDto>> ActualizarAvance(
        int proyectoId, int hitoId, ActualizarAvanceHitoDto solicitud, CancellationToken cancellationToken)
    {
        var relacion = await context.ProyectoCronogramaHito.FirstOrDefaultAsync(
            x => x.ProyectoId == proyectoId && x.HitoId == hitoId, cancellationToken);
        if (relacion is null) return NotFound("Hito no encontrado para este proyecto.");
        var hito = await context.HitoCronograma.FindAsync([hitoId], cancellationToken);
        if (hito is null) return NotFound();

        hito.PorcentajeAvance = solicitud.PorcentajeAvance;
        await context.SaveChangesAsync(cancellationToken);

        if (solicitud.PorcentajeAvance == 100)
            await MarcarReportesResueltosSiCronogramaCompleto(proyectoId, relacion.UsuarioResponsableId, cancellationToken);

        return Ok(new HitoDto(hito.HitoId, hito.TituloActividad, hito.FechaInicio,
            hito.FechaFin, hito.PorcentajeAvance, proyectoId, relacion.UsuarioResponsableId));
    }

    private async Task MarcarReportesResueltosSiCronogramaCompleto(
        int proyectoId, int usuarioResponsableId, CancellationToken cancellationToken)
    {
        var hitoIds = await context.ProyectoCronogramaHito.Where(x => x.ProyectoId == proyectoId)
            .Select(x => x.HitoId).ToArrayAsync(cancellationToken);
        if (hitoIds.Length == 0 || await context.HitoCronograma
                .AnyAsync(x => hitoIds.Contains(x.HitoId) && x.PorcentajeAvance < 100, cancellationToken))
            return;

        var estadoResuelto = await context.EstadoReporte.Where(x => x.Nombre == "RESUELTO")
            .Select(x => (int?)x.EstadoReporteId).FirstOrDefaultAsync(cancellationToken);
        if (estadoResuelto is null) return;
        var reporteIds = await context.ProyectoReporte.Where(x => x.ProyectoId == proyectoId)
            .Select(x => x.ReporteId).ToArrayAsync(cancellationToken);
        foreach (var reporteId in reporteIds)
            context.ReporteHistorialEstado.Add(new ReporteHistorialEstado
            {
                ReporteId = reporteId,
                EstadoReporteId = estadoResuelto.Value,
                UsuarioResponsableId = usuarioResponsableId,
                FechaCambio = FechaUtc.Ahora
            });
        await context.SaveChangesAsync(cancellationToken);
    }
}
