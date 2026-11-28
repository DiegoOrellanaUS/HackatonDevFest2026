using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ReportesBarriales.Contratos;

namespace ReportesBarriales.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class EvidenciasController(IWebHostEnvironment environment) : ControllerBase
{
    private const long MaxBytes = 5 * 1024 * 1024;
    private static readonly HashSet<string> AllowedTypes = ["image/jpeg", "image/png", "image/webp"];

    [HttpPost]
    [Authorize]
    [RequestSizeLimit(MaxBytes + 64 * 1024)]
    public async Task<ActionResult<EvidenciaSubidaDto>> Subir([FromForm] IFormFile? archivo, CancellationToken cancellationToken)
    {
        if (archivo is null || archivo.Length == 0) return BadRequest("Selecciona una imagen.");
        if (archivo.Length > MaxBytes) return BadRequest("La imagen no puede superar los 5 MB.");
        if (!AllowedTypes.Contains(archivo.ContentType)) return BadRequest("Solo se aceptan imágenes JPG, PNG o WebP.");

        var extension = archivo.ContentType switch { "image/jpeg" => ".jpg", "image/png" => ".png", _ => ".webp" };
        var folder = Path.Combine(environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"), "evidencias");
        Directory.CreateDirectory(folder);
        var name = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(folder, name);
        await using (var output = System.IO.File.Create(fullPath))
            await archivo.CopyToAsync(output, cancellationToken);

        var url = $"{Request.Scheme}://{Request.Host}/evidencias/{name}";
        return Ok(new EvidenciaSubidaDto(url, archivo.ContentType));
    }
}
