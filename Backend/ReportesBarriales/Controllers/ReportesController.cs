using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Security.Claims;
using ReportesBarriales.Contratos;
using ReportesBarriales.Dominio;

namespace ReportesBarriales.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ReportesController(ReportesBarrialesContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ReporteDto>>> Listar(
        [FromQuery] int? barrioId,
        [FromQuery] int? categoriaId,
        [FromQuery] int? estadoReporteId,
        [FromQuery] int? autorId,
        [FromQuery] int? usuarioId,
        CancellationToken cancellationToken)
    {
        var query = from reporte in context.Reporte.AsNoTracking()
                    join ubicacion in context.ReporteUbicacionBarrio.AsNoTracking()
                        on reporte.ReporteId equals ubicacion.ReporteId
                    join relacionCategoria in context.ReporteCategoria.AsNoTracking()
                        on reporte.ReporteId equals relacionCategoria.ReporteId
                    join categoria in context.CategoriaReporte.AsNoTracking()
                        on relacionCategoria.CategoriaId equals categoria.CategoriaId
                    select new { reporte, ubicacion, relacionCategoria, categoria };

        if (barrioId.HasValue) query = query.Where(x => x.ubicacion.BarrioId == barrioId.Value);
        if (autorId.HasValue) query = query.Where(x => x.ubicacion.UsuarioAutorId == autorId.Value);
        if (categoriaId.HasValue) query = query.Where(x => x.relacionCategoria.CategoriaId == categoriaId.Value);
        if (estadoReporteId.HasValue)
            query = query.Where(x => context.ReporteHistorialEstado
                .Where(h => h.ReporteId == x.reporte.ReporteId)
                .OrderByDescending(h => h.FechaCambio)
                .ThenByDescending(h => h.EstadoReporteId)
                .Select(h => (int?)h.EstadoReporteId).FirstOrDefault() == estadoReporteId.Value);

        var items = await query.OrderByDescending(x => x.reporte.FechaCreacion)
            .Select(x => new ReporteDto(
                x.reporte.ReporteId, x.reporte.Titulo, x.reporte.Descripcion,
                x.reporte.Latitud, x.reporte.Longitud, x.reporte.FechaCreacion,
                x.ubicacion.BarrioId, x.ubicacion.UsuarioAutorId,
                x.categoria.CategoriaId, x.categoria.Nombre,
                (from historial in context.ReporteHistorialEstado
                 join estado in context.EstadoReporte on historial.EstadoReporteId equals estado.EstadoReporteId
                 where historial.ReporteId == x.reporte.ReporteId
                 orderby historial.FechaCambio descending, historial.EstadoReporteId descending
                 select estado.Nombre).FirstOrDefault(),
                (from historial in context.ReporteHistorialEstado
                 join estado in context.EstadoReporte on historial.EstadoReporteId equals estado.EstadoReporteId
                 where historial.ReporteId == x.reporte.ReporteId
                 orderby historial.FechaCambio descending, historial.EstadoReporteId descending
                select estado.ColorHex).FirstOrDefault(),
                context.ReporteVoto.Count(v => v.ReporteId == x.reporte.ReporteId && v.FechaEliminacion == null),
                usuarioId.HasValue && context.ReporteVoto.Any(v => v.ReporteId == x.reporte.ReporteId && v.UsuarioId == usuarioId.Value && v.FechaEliminacion == null)))
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    [HttpGet("{reporteId:int}")]
    public async Task<ActionResult<ReporteDto>> Obtener(int reporteId, [FromQuery] int? usuarioId, CancellationToken cancellationToken)
    {
        var reporte = await BuscarDto(reporteId, usuarioId, cancellationToken);
        return reporte is null ? NotFound() : Ok(reporte);
    }

    [HttpGet("{reporteId:int}/historial")]
    public async Task<ActionResult<IReadOnlyList<HistorialReporteDto>>> Historial(int reporteId, CancellationToken cancellationToken)
    {
        if (!await context.Reporte.AnyAsync(x => x.ReporteId == reporteId, cancellationToken)) return NotFound();
        var items = await (from historial in context.ReporteHistorialEstado.AsNoTracking()
                           join estado in context.EstadoReporte.AsNoTracking() on historial.EstadoReporteId equals estado.EstadoReporteId
                           where historial.ReporteId == reporteId
                           orderby historial.FechaCambio
                           select new HistorialReporteDto(historial.FechaCambio, estado.Nombre, estado.ColorHex, historial.UsuarioResponsableId))
            .ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpPut("{reporteId:int}/votos")]
    [Authorize]
    public async Task<IActionResult> Votar(int reporteId, VotarReporteDto solicitud, CancellationToken cancellationToken)
    {
        if (!EsUsuarioActual(solicitud.UsuarioId)) return Forbid();
        if (!await context.Reporte.AnyAsync(x => x.ReporteId == reporteId, cancellationToken)) return NotFound("Reporte no encontrado.");
        if (!await context.Usuario.AnyAsync(x => x.UsuarioId == solicitud.UsuarioId, cancellationToken)) return BadRequest("El usuario no existe.");
        if (await context.ReporteVoto.AnyAsync(x => x.ReporteId == reporteId && x.UsuarioId == solicitud.UsuarioId && x.FechaEliminacion == null, cancellationToken))
            return NoContent();
        context.ReporteVoto.Add(new ReporteVoto { ReporteId = reporteId, UsuarioId = solicitud.UsuarioId, FechaCreacion = FechaUtc.Ahora });
        try { await context.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException) { return Conflict("Ya existe un voto activo de este usuario para el reporte."); }
        return NoContent();
    }

    [HttpDelete("{reporteId:int}/votos/{usuarioId:int}")]
    [Authorize]
    public async Task<IActionResult> QuitarVoto(int reporteId, int usuarioId, CancellationToken cancellationToken)
    {
        if (!EsUsuarioActual(usuarioId)) return Forbid();
        var voto = await context.ReporteVoto.FirstOrDefaultAsync(x => x.ReporteId == reporteId && x.UsuarioId == usuarioId && x.FechaEliminacion == null, cancellationToken);
        if (voto is null) return NoContent();
        voto.FechaEliminacion = FechaUtc.Ahora;
        await context.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ReporteDto>> Crear(CrearReporteDto solicitud, CancellationToken cancellationToken)
    {
        if (!EsUsuarioActual(solicitud.UsuarioAutorId)) return Forbid();
        if (!await context.Usuario.AnyAsync(x => x.UsuarioId == solicitud.UsuarioAutorId, cancellationToken))
            return BadRequest("El usuario autor no existe.");
        var barrio = await context.Barrio.AsNoTracking()
            .FirstOrDefaultAsync(x => x.BarrioId == solicitud.BarrioId, cancellationToken);
        if (barrio is null)
            return BadRequest("El barrio indicado no existe.");
        if (!PuntoDentroDelBarrio(barrio.PoligonoGeojson, solicitud.Longitud, solicitud.Latitud))
            return BadRequest("Las coordenadas del reporte deben estar dentro del polígono GeoJSON del barrio.");
        if (!await context.CategoriaReporte.AnyAsync(x => x.CategoriaId == solicitud.CategoriaId, cancellationToken))
            return BadRequest("La categoría indicada no existe.");
        if (!await context.UsuarioBarrioMembresia.AnyAsync(x =>
                x.UsuarioId == solicitud.UsuarioAutorId && x.BarrioId == solicitud.BarrioId &&
                x.EstadoAprobacion == "APROBADO", cancellationToken))
            return StatusCode(StatusCodes.Status403Forbidden, "El usuario no tiene membresía aprobada en este barrio.");

        var estadoPendiente = await context.EstadoReporte
            .Where(x => x.Nombre == "PENDIENTE")
            .Select(x => (int?)x.EstadoReporteId)
            .FirstOrDefaultAsync(cancellationToken);
        if (estadoPendiente is null) return StatusCode(500, "No está configurado el estado PENDIENTE.");

        var reporte = new Reporte
        {
            Titulo = solicitud.Titulo.Trim(),
            Descripcion = solicitud.Descripcion.Trim(),
            Latitud = solicitud.Latitud,
            Longitud = solicitud.Longitud
        };

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        context.Reporte.Add(reporte);
        await context.SaveChangesAsync(cancellationToken);
        context.ReporteUbicacionBarrio.Add(new ReporteUbicacionBarrio
        {
            ReporteId = reporte.ReporteId,
            BarrioId = solicitud.BarrioId,
            UsuarioAutorId = solicitud.UsuarioAutorId
        });
        context.ReporteCategoria.Add(new ReporteCategoria
        {
            ReporteId = reporte.ReporteId,
            CategoriaId = solicitud.CategoriaId
        });
        context.ReporteHistorialEstado.Add(new ReporteHistorialEstado
        {
            ReporteId = reporte.ReporteId,
            EstadoReporteId = estadoPendiente.Value,
            UsuarioResponsableId = solicitud.UsuarioAutorId,
            FechaCambio = FechaUtc.Ahora
        });
        foreach (var evidenciaDto in solicitud.Evidencias ?? [])
        {
            var evidencia = new Evidencia
            {
                ArchivoUrl = evidenciaDto.ArchivoUrl,
                TipoMime = evidenciaDto.TipoMime
            };
            context.Evidencia.Add(evidencia);
            await context.SaveChangesAsync(cancellationToken);
            context.ReporteEvidencia.Add(new ReporteEvidencia
            {
                ReporteId = reporte.ReporteId,
                EvidenciaId = evidencia.EvidenciaId
            });
        }
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var respuesta = await BuscarDto(reporte.ReporteId, solicitud.UsuarioAutorId, cancellationToken);
        return CreatedAtAction(nameof(Obtener), new { reporteId = reporte.ReporteId }, respuesta);
    }

    [HttpPost("{reporteId:int}/estado")]
    [Authorize(Roles = "PRESIDENTE_BARRIO,TECNICO_ALCALDIA,ADMINISTRADOR")]
    public async Task<ActionResult<ReporteDto>> CambiarEstado(
        int reporteId, CambiarEstadoReporteDto solicitud, CancellationToken cancellationToken)
    {
        if (!EsUsuarioActual(solicitud.UsuarioResponsableId)) return Forbid();
        if (!await context.Reporte.AnyAsync(x => x.ReporteId == reporteId, cancellationToken)) return NotFound();
        if (!await context.EstadoReporte.AnyAsync(x => x.EstadoReporteId == solicitud.EstadoReporteId, cancellationToken))
            return BadRequest("El estado indicado no existe.");
        if (!await context.Usuario.AnyAsync(x => x.UsuarioId == solicitud.UsuarioResponsableId, cancellationToken))
            return BadRequest("El usuario responsable no existe.");

        context.ReporteHistorialEstado.Add(new ReporteHistorialEstado
        {
            ReporteId = reporteId,
            EstadoReporteId = solicitud.EstadoReporteId,
            UsuarioResponsableId = solicitud.UsuarioResponsableId,
            FechaCambio = FechaUtc.Ahora
        });
        await context.SaveChangesAsync(cancellationToken);
        return await Obtener(reporteId, null, cancellationToken);
    }

    private Task<ReporteDto?> BuscarDto(int reporteId, int? usuarioId, CancellationToken cancellationToken) =>
        (from reporte in context.Reporte.AsNoTracking()
         join ubicacion in context.ReporteUbicacionBarrio.AsNoTracking()
             on reporte.ReporteId equals ubicacion.ReporteId
         join relacionCategoria in context.ReporteCategoria.AsNoTracking()
             on reporte.ReporteId equals relacionCategoria.ReporteId
         join categoria in context.CategoriaReporte.AsNoTracking()
             on relacionCategoria.CategoriaId equals categoria.CategoriaId
         where reporte.ReporteId == reporteId
         select new ReporteDto(
             reporte.ReporteId, reporte.Titulo, reporte.Descripcion,
             reporte.Latitud, reporte.Longitud, reporte.FechaCreacion,
             ubicacion.BarrioId, ubicacion.UsuarioAutorId,
             categoria.CategoriaId, categoria.Nombre,
             (from historial in context.ReporteHistorialEstado
              join estado in context.EstadoReporte on historial.EstadoReporteId equals estado.EstadoReporteId
              where historial.ReporteId == reporte.ReporteId
              orderby historial.FechaCambio descending, historial.EstadoReporteId descending
              select estado.Nombre).FirstOrDefault(),
             (from historial in context.ReporteHistorialEstado
              join estado in context.EstadoReporte on historial.EstadoReporteId equals estado.EstadoReporteId
              where historial.ReporteId == reporte.ReporteId
              orderby historial.FechaCambio descending, historial.EstadoReporteId descending
             select estado.ColorHex).FirstOrDefault(),
             context.ReporteVoto.Count(v => v.ReporteId == reporte.ReporteId && v.FechaEliminacion == null),
             usuarioId.HasValue && context.ReporteVoto.Any(v => v.ReporteId == reporte.ReporteId && v.UsuarioId == usuarioId.Value && v.FechaEliminacion == null)))
        .FirstOrDefaultAsync(cancellationToken);

    private bool EsUsuarioActual(int usuarioId) =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var actual) && actual == usuarioId;

    private static bool PuntoDentroDelBarrio(string? geoJson, decimal longitud, decimal latitud)
    {
        // La zona piloto aún no tiene un límite oficial cargado; no se inventa uno.
        if (string.IsNullOrWhiteSpace(geoJson)) return true;
        try
        {
            using var document = JsonDocument.Parse(geoJson);
            var geometry = document.RootElement;
            if (geometry.TryGetProperty("type", out var rootType) && rootType.GetString() == "Feature")
                geometry = geometry.GetProperty("geometry");

            var type = geometry.GetProperty("type").GetString();
            var coordinates = geometry.GetProperty("coordinates");
            return type switch
            {
                "Polygon" => PoligonoContiene(coordinates, (double)longitud, (double)latitud),
                "MultiPolygon" => coordinates.EnumerateArray()
                    .Any(poligono => PoligonoContiene(poligono, (double)longitud, (double)latitud)),
                _ => false
            };
        }
        catch (JsonException)
        {
            return false;
        }
        catch (KeyNotFoundException)
        {
            return false;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    private static bool PoligonoContiene(JsonElement anillos, double x, double y)
    {
        if (anillos.ValueKind != JsonValueKind.Array || anillos.GetArrayLength() == 0) return false;
        var anillo = anillos.EnumerateArray();
        if (!PuntoEnAnillo(anillo.First(), x, y)) return false;
        return !anillo.Skip(1).Any(hueco => PuntoEnAnillo(hueco, x, y));
    }

    private static bool PuntoEnAnillo(JsonElement puntos, double x, double y)
    {
        var vertices = puntos.EnumerateArray()
            .Select(p => (X: p[0].GetDouble(), Y: p[1].GetDouble())).ToArray();
        if (vertices.Length < 3) return false;

        var dentro = false;
        var anterior = vertices[^1];
        foreach (var actual in vertices)
        {
            var productoCruzado = (x - anterior.X) * (actual.Y - anterior.Y) -
                                  (y - anterior.Y) * (actual.X - anterior.X);
            if (Math.Abs(productoCruzado) < 1e-10 &&
                x >= Math.Min(anterior.X, actual.X) && x <= Math.Max(anterior.X, actual.X) &&
                y >= Math.Min(anterior.Y, actual.Y) && y <= Math.Max(anterior.Y, actual.Y))
                return true;

            if ((actual.Y > y) != (anterior.Y > y) &&
                x < (anterior.X - actual.X) * (y - actual.Y) / (anterior.Y - actual.Y) + actual.X)
                dentro = !dentro;
            anterior = actual;
        }
        return dentro;
    }
}
