using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportesBarriales.Contratos;
using ReportesBarriales.Dominio;

namespace ReportesBarriales.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProyectosController(ReportesBarrialesContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProyectoDto>>> Listar(CancellationToken cancellationToken)
    {
        var proyectos = await context.Proyecto.AsNoTracking().OrderByDescending(x => x.ProyectoId)
            .ToListAsync(cancellationToken);
        var ids = proyectos.Select(x => x.ProyectoId).ToArray();
        var reportes = await context.ProyectoReporte.AsNoTracking().Where(x => ids.Contains(x.ProyectoId))
            .ToListAsync(cancellationToken);
        var items = proyectos.Select(x => new ProyectoDto(x.ProyectoId, x.CodigoProyecto, x.Nombre,
            x.Estado, x.FechaAprobacion,
            reportes.Where(r => r.ProyectoId == x.ProyectoId).Select(r => r.ReporteId).ToArray()))
            .ToArray();
        return Ok(items);
    }

    [HttpGet("{proyectoId:int}")]
    public async Task<ActionResult<ProyectoDto>> Obtener(int proyectoId, CancellationToken cancellationToken)
    {
        var proyecto = await context.Proyecto.AsNoTracking()
            .FirstOrDefaultAsync(x => x.ProyectoId == proyectoId, cancellationToken);
        if (proyecto is null) return NotFound();
        var reporteIds = await context.ProyectoReporte.AsNoTracking().Where(x => x.ProyectoId == proyectoId)
            .Select(x => x.ReporteId).ToArrayAsync(cancellationToken);
        return Ok(new ProyectoDto(proyecto.ProyectoId, proyecto.CodigoProyecto, proyecto.Nombre,
            proyecto.Estado, proyecto.FechaAprobacion, reporteIds));
    }

    [HttpPost]
    public async Task<ActionResult<ProyectoDto>> Crear(CrearProyectoDto solicitud, CancellationToken cancellationToken)
    {
        if (await context.Proyecto.AnyAsync(x => x.CodigoProyecto == solicitud.CodigoProyecto, cancellationToken))
            return Conflict("Ya existe un proyecto con ese código.");
        if (!await context.SolicitudContratacion.AnyAsync(x => x.SolicitudId == solicitud.SolicitudId, cancellationToken))
            return BadRequest("La solicitud de contratación indicada no existe.");
        if (!await context.Poa.AnyAsync(x => x.PoaId == solicitud.PoaId, cancellationToken))
            return BadRequest("El POA indicado no existe.");
        if (solicitud.ReporteIds.Distinct().Count() != solicitud.ReporteIds.Count)
            return BadRequest("La lista de reportes contiene identificadores repetidos.");
        if (solicitud.Partidas.Select(x => x.PartidaId).Distinct().Count() != solicitud.Partidas.Count)
            return BadRequest("La lista de partidas contiene identificadores repetidos.");

        var reportesExistentes = await context.Reporte.CountAsync(x => solicitud.ReporteIds.Contains(x.ReporteId), cancellationToken);
        if (reportesExistentes != solicitud.ReporteIds.Count)
            return BadRequest("Uno o más reportes no existen.");
        var partidaIds = solicitud.Partidas.Select(p => p.PartidaId).ToArray();
        var partidas = await context.Partida.Where(x => partidaIds.Contains(x.PartidaId))
            .ToDictionaryAsync(x => x.PartidaId, cancellationToken);
        if (partidas.Count != solicitud.Partidas.Count)
            return BadRequest("Una o más partidas no existen.");
        var partidasVinculadasAlPoa = await context.PoaPartida
            .Where(x => x.PoaId == solicitud.PoaId && partidaIds.Contains(x.PartidaId))
            .Select(x => x.PartidaId).ToArrayAsync(cancellationToken);
        if (partidasVinculadasAlPoa.Length != solicitud.Partidas.Count)
            return BadRequest("Todas las partidas del proyecto deben pertenecer al POA seleccionado.");
        var asignacionesActuales = await context.ProyectoPartidaPresupuesto
            .Where(x => partidaIds.Contains(x.PartidaId))
            .GroupBy(x => x.PartidaId)
            .Select(grupo => new { PartidaId = grupo.Key, Total = grupo.Sum(x => x.MontoAsignadoBs) })
            .ToDictionaryAsync(x => x.PartidaId, x => x.Total, cancellationToken);
        foreach (var asignacion in solicitud.Partidas)
        {
            var yaAsignado = asignacionesActuales.GetValueOrDefault(asignacion.PartidaId);
            if (yaAsignado + asignacion.MontoAsignadoBs > partidas[asignacion.PartidaId].MontoTecho)
                return BadRequest($"La asignación de la partida {asignacion.PartidaId} supera su monto techo disponible.");
        }

        var proyecto = new Proyecto
        {
            CodigoProyecto = solicitud.CodigoProyecto.Trim(),
            Nombre = solicitud.Nombre.Trim(),
            Estado = "EN_REVISION"
        };

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        context.Proyecto.Add(proyecto);
        await context.SaveChangesAsync(cancellationToken);
        context.ProyectoReporte.AddRange(solicitud.ReporteIds.Select(reporteId =>
            new ProyectoReporte { ProyectoId = proyecto.ProyectoId, ReporteId = reporteId }));
        context.ProyectoContratacion.Add(new ProyectoContratacion
        {
            ProyectoId = proyecto.ProyectoId,
            SolicitudId = solicitud.SolicitudId
        });
        context.ProyectoPartidaPresupuesto.AddRange(solicitud.Partidas.Select(partida =>
            new ProyectoPartidaPresupuesto
            {
                ProyectoId = proyecto.ProyectoId,
                PartidaId = partida.PartidaId,
                MontoAsignadoBs = partida.MontoAsignadoBs
            }));
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var respuesta = new ProyectoDto(proyecto.ProyectoId, proyecto.CodigoProyecto, proyecto.Nombre,
            proyecto.Estado, proyecto.FechaAprobacion, solicitud.ReporteIds);
        return CreatedAtAction(nameof(Obtener), new { proyectoId = proyecto.ProyectoId }, respuesta);
    }

    [HttpPost("{proyectoId:int}/aprobar")]
    public async Task<ActionResult<ProyectoDto>> Aprobar(
        int proyectoId, AprobarProyectoDto solicitud, CancellationToken cancellationToken)
    {
        var proyecto = await context.Proyecto.FirstOrDefaultAsync(x => x.ProyectoId == proyectoId, cancellationToken);
        if (proyecto is null) return NotFound();
        if (proyecto.Estado == "APROBADO") return Conflict("El proyecto ya está aprobado.");
        var autoridadMunicipal = await (from usuarioRol in context.UsuarioRol
                                         join rol in context.Rol on usuarioRol.RolId equals rol.RolId
                                         where usuarioRol.UsuarioId == solicitud.UsuarioResponsableId &&
                                               rol.Nombre == "AUTORIDAD_MUNICIPAL"
                                         select usuarioRol.UsuarioId).AnyAsync(cancellationToken);
        if (!autoridadMunicipal)
            return StatusCode(StatusCodes.Status403Forbidden,
                "La aprobación requiere un usuario con el rol AUTORIDAD_MUNICIPAL.");

        var estadoAprobado = await context.EstadoReporte
            .Where(x => x.Nombre == "PROYECTO_APROBADO")
            .Select(x => (int?)x.EstadoReporteId).FirstOrDefaultAsync(cancellationToken);
        if (estadoAprobado is null) return StatusCode(500, "No está configurado el estado PROYECTO_APROBADO.");

        var reporteIds = await context.ProyectoReporte.Where(x => x.ProyectoId == proyectoId)
            .Select(x => x.ReporteId).ToArrayAsync(cancellationToken);
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        proyecto.Estado = "APROBADO";
        proyecto.FechaAprobacion = DateOnly.FromDateTime(DateTime.UtcNow);
        foreach (var reporteId in reporteIds)
            context.ReporteHistorialEstado.Add(new ReporteHistorialEstado
            {
                ReporteId = reporteId,
                EstadoReporteId = estadoAprobado.Value,
                UsuarioResponsableId = solicitud.UsuarioResponsableId,
                FechaCambio = FechaUtc.Ahora
            });
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return await Obtener(proyectoId, cancellationToken);
    }
}
