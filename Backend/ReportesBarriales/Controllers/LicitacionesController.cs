using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportesBarriales.Contratos;
using ReportesBarriales.Dominio;

namespace ReportesBarriales.Controllers;

[ApiController]
[Route("api/licitaciones")]
public sealed class LicitacionesController(ReportesBarrialesContext context, IWebHostEnvironment environment) : ControllerBase
{
    [HttpGet("reporte/{reporteId:int}")]
    public async Task<ActionResult<IReadOnlyList<LicitacionDto>>> PorReporte(int reporteId, CancellationToken ct)
    {
        if (!await context.Reporte.AnyAsync(x => x.ReporteId == reporteId, ct)) return NotFound();
        var items = await (from l in context.Licitacion.AsNoTracking()
                           join r in context.Reporte.AsNoTracking() on l.ReporteId equals r.ReporteId
                           join u in context.Usuario.AsNoTracking() on l.UsuarioId equals u.UsuarioId
                           where l.ReporteId == reporteId
                           orderby l.FechaCreacion descending
                           select new LicitacionDto(l.LicitacionId, l.ReporteId, r.Titulo, l.UsuarioId, u.Username,
                               l.Presupuesto, l.Estado, l.FechaCreacion)).ToListAsync(ct);
        return Ok(items);
    }

    [HttpPost("reporte/{reporteId:int}")]
    [Authorize(Roles = "VECINO")]
    [RequestSizeLimit(5_250_000)]
    public async Task<ActionResult<LicitacionDto>> Crear(int reporteId, [FromForm] decimal presupuesto,
        [FromForm] IFormFile cv, CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var usuarioId)) return Unauthorized();
        if (presupuesto <= 0) return BadRequest("El presupuesto debe ser mayor a cero.");
        var extension = cv is null ? string.Empty : Path.GetExtension(cv.FileName).ToLowerInvariant();
        var allowedTypes = new Dictionary<string, string[]>
        {
            [".pdf"] = ["application/pdf"],
            [".doc"] = ["application/msword", "application/octet-stream"],
            [".docx"] = ["application/vnd.openxmlformats-officedocument.wordprocessingml.document", "application/octet-stream"]
        };
        if (cv is null || cv.Length == 0 || cv.Length > 5_000_000 || !allowedTypes.TryGetValue(extension, out var mimeTypes) || !mimeTypes.Contains(cv.ContentType, StringComparer.OrdinalIgnoreCase))
            return BadRequest("Adjunta tu CV en PDF o Word (.doc, .docx), máximo 5 MB.");
        if (!await context.Reporte.AnyAsync(x => x.ReporteId == reporteId, ct)) return NotFound("El reporte no existe.");
        var currentState = await (from h in context.ReporteHistorialEstado
                                  join s in context.EstadoReporte on h.EstadoReporteId equals s.EstadoReporteId
                                  where h.ReporteId == reporteId orderby h.FechaCambio descending
                                  select s.Nombre).FirstOrDefaultAsync(ct);
        if (currentState != "VERIFICADO_ALCALDIA") return Conflict("La Alcaldía debe comprobar el reporte antes de recibir licitaciones.");
        if (await context.Licitacion.AnyAsync(x => x.ReporteId == reporteId && x.UsuarioId == usuarioId, ct))
            return Conflict("Ya enviaste una licitación para este reporte.");

        var folder = Path.Combine(environment.ContentRootPath, "App_Data", "cv");
        Directory.CreateDirectory(folder);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        await using (var stream = System.IO.File.Create(Path.Combine(folder, fileName))) await cv.CopyToAsync(stream, ct);
        var item = new Licitacion { ReporteId = reporteId, UsuarioId = usuarioId, Presupuesto = presupuesto,
            CvArchivo = fileName, Estado = "PENDIENTE", FechaCreacion = FechaUtc.Ahora };
        context.Licitacion.Add(item);
        try { await context.SaveChangesAsync(ct); }
        catch (DbUpdateException) { System.IO.File.Delete(Path.Combine(folder, fileName)); return Conflict("Ya existe una licitación para este reporte."); }
        var titulo = await context.Reporte.Where(x => x.ReporteId == reporteId).Select(x => x.Titulo).SingleAsync(ct);
        var username = await context.Usuario.Where(x => x.UsuarioId == usuarioId).Select(x => x.Username).SingleAsync(ct);
        return Ok(new LicitacionDto(item.LicitacionId, item.ReporteId, titulo, usuarioId, username, item.Presupuesto, item.Estado, item.FechaCreacion));
    }

    [HttpGet]
    [Authorize(Roles = "TECNICO_ALCALDIA,ADMINISTRADOR")]
    public async Task<ActionResult<IReadOnlyList<LicitacionDto>>> Listar(CancellationToken ct)
    {
        var items = await (from l in context.Licitacion.AsNoTracking()
                           join r in context.Reporte.AsNoTracking() on l.ReporteId equals r.ReporteId
                           join u in context.Usuario.AsNoTracking() on l.UsuarioId equals u.UsuarioId
                           orderby l.FechaCreacion descending
                           select new LicitacionDto(l.LicitacionId, l.ReporteId, r.Titulo, l.UsuarioId, u.Username,
                               l.Presupuesto, l.Estado, l.FechaCreacion)).ToListAsync(ct);
        return Ok(items);
    }

    [HttpPut("{id:int}/resolver")]
    [Authorize(Roles = "TECNICO_ALCALDIA,ADMINISTRADOR")]
    public async Task<IActionResult> Resolver(int id, [FromBody] string decision, CancellationToken ct)
    {
        var offer = await context.Licitacion.FirstOrDefaultAsync(x => x.LicitacionId == id, ct);
        if (offer is null) return NotFound();
        if (offer.Estado != "PENDIENTE") return Conflict("La licitación ya fue resuelta.");
        if (decision is not ("APROBAR" or "RECHAZAR")) return BadRequest("Decisión inválida.");
        await using var tx = await context.Database.BeginTransactionAsync(ct);
        var now = FechaUtc.Ahora;
        if (decision == "APROBAR")
        {
            offer.Estado = "APROBADA";
            await context.Licitacion.Where(x => x.ReporteId == offer.ReporteId && x.LicitacionId != id && x.Estado == "PENDIENTE")
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Estado, "RECHAZADA").SetProperty(x => x.FechaDecision, now), ct);
            var approvedStateId = await context.EstadoReporte.Where(x => x.Nombre == "PROYECTO_APROBADO").Select(x => x.EstadoReporteId).SingleAsync(ct);
            var reviewerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            context.ReporteHistorialEstado.Add(new ReporteHistorialEstado { ReporteId = offer.ReporteId, EstadoReporteId = approvedStateId, FechaCambio = now, UsuarioResponsableId = reviewerId });
        }
        else offer.Estado = "RECHAZADA";
        offer.FechaDecision = now;
        await context.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return NoContent();
    }

    [HttpPut("{id:int}/concluir")]
    [Authorize(Roles = "TECNICO_ALCALDIA,ADMINISTRADOR")]
    public async Task<IActionResult> Concluir(int id, CancellationToken ct)
    {
        var offer = await context.Licitacion.FirstOrDefaultAsync(x => x.LicitacionId == id, ct);
        if (offer is null) return NotFound();
        if (offer.Estado != "APROBADA") return Conflict("Solo se puede concluir una licitación aprobada.");
        var resolvedId = await context.EstadoReporte.Where(x => x.Nombre == "RESUELTO").Select(x => x.EstadoReporteId).SingleAsync(ct);
        var reviewerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var now = FechaUtc.Ahora;
        await using var tx = await context.Database.BeginTransactionAsync(ct);
        offer.Estado = "COMPLETADA";
        offer.FechaDecision = now;
        context.ReporteHistorialEstado.Add(new ReporteHistorialEstado { ReporteId = offer.ReporteId, EstadoReporteId = resolvedId, FechaCambio = now, UsuarioResponsableId = reviewerId });
        await context.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return NoContent();
    }

    [HttpGet("{id:int}/cv")]
    [Authorize(Roles = "TECNICO_ALCALDIA,ADMINISTRADOR")]
    public async Task<IActionResult> DescargarCv(int id, CancellationToken ct)
    {
        var name = await context.Licitacion.Where(x => x.LicitacionId == id).Select(x => x.CvArchivo).SingleOrDefaultAsync(ct);
        if (name is null) return NotFound();
        var path = Path.Combine(environment.ContentRootPath, "App_Data", "cv", name);
        var extension = Path.GetExtension(name).ToLowerInvariant();
        var contentType = extension switch
        {
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            _ => "application/pdf"
        };
        return System.IO.File.Exists(path) ? PhysicalFile(path, contentType, $"cv{extension}") : NotFound();
    }
}
