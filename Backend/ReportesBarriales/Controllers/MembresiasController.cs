using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ReportesBarriales.Contratos;
using ReportesBarriales.Dominio;

namespace ReportesBarriales.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class MembresiasController(ReportesBarrialesContext context) : ControllerBase
{
    [HttpGet("barrios/{barrioId:int}")]
    [Authorize(Roles = "PRESIDENTE_BARRIO,ADMINISTRADOR")]
    public async Task<ActionResult<IReadOnlyList<MembresiaDto>>> ListarPorBarrio(
        int barrioId, string? estado, CancellationToken cancellationToken)
    {
        if (User.IsInRole("PRESIDENTE_BARRIO"))
        {
            var usuarioActual = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(usuarioActual, out var presidenteId) || !await context.BarrioCodigoPresidente.AnyAsync(
                    x => x.BarrioId == barrioId && x.UsuarioPresidenteId == presidenteId, cancellationToken)) return Forbid();
        }

        var query = from membresia in context.UsuarioBarrioMembresia.AsNoTracking()
                    join usuario in context.Usuario.AsNoTracking() on membresia.UsuarioId equals usuario.UsuarioId
                    join personaUsuario in context.PersonaUsuario.AsNoTracking() on usuario.UsuarioId equals personaUsuario.UsuarioId
                    join persona in context.Persona.AsNoTracking() on personaUsuario.PersonaId equals persona.PersonaId
                    where membresia.BarrioId == barrioId
                    select new { membresia, usuario, persona };
        if (!string.IsNullOrWhiteSpace(estado)) query = query.Where(x => x.membresia.EstadoAprobacion == estado.ToUpperInvariant());

        var items = await query.OrderBy(x => x.membresia.EstadoAprobacion).ThenBy(x => x.usuario.UsuarioId)
            .Select(x => new MembresiaDto(x.usuario.UsuarioId, x.membresia.BarrioId,
                x.membresia.EstadoAprobacion, x.membresia.FechaAprobacion,
                x.usuario.Username, x.persona.Nombres + " " + x.persona.Apellidos))
            .ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult<MembresiaDto>> Solicitar(
        SolicitarMembresiaDto solicitud, CancellationToken cancellationToken)
    {
        if (!await context.Usuario.AnyAsync(x => x.UsuarioId == solicitud.UsuarioId, cancellationToken))
            return BadRequest("El usuario indicado no existe.");
        if (!await context.Barrio.AnyAsync(x => x.BarrioId == solicitud.BarrioId, cancellationToken))
            return BadRequest("El barrio indicado no existe.");

        var existente = await context.UsuarioBarrioMembresia.FindAsync(
            [solicitud.UsuarioId, solicitud.BarrioId], cancellationToken);
        if (existente is not null && existente.EstadoAprobacion != "RECHAZADO")
            return Conflict("Ya existe una solicitud para este usuario y barrio.");

        if (existente is null)
        {
            existente = new UsuarioBarrioMembresia
            {
                UsuarioId = solicitud.UsuarioId,
                BarrioId = solicitud.BarrioId,
                EstadoAprobacion = "PENDIENTE"
            };
            context.UsuarioBarrioMembresia.Add(existente);
        }
        else
        {
            existente.EstadoAprobacion = "PENDIENTE";
            existente.AprobadoPorUsuarioId = null;
            existente.FechaAprobacion = null;
        }

        await context.SaveChangesAsync(cancellationToken);
        var respuesta = new MembresiaDto(existente.UsuarioId, existente.BarrioId,
            existente.EstadoAprobacion, existente.FechaAprobacion);
        return CreatedAtAction(nameof(ListarPorBarrio), new { barrioId = existente.BarrioId }, respuesta);
    }

    [HttpPut("{barrioId:int}/{usuarioId:int}/resolver")]
    [Authorize(Roles = "PRESIDENTE_BARRIO,ADMINISTRADOR")]
    public async Task<ActionResult<MembresiaDto>> Resolver(
        int barrioId, int usuarioId, ResolverMembresiaDto solicitud, CancellationToken cancellationToken)
    {
        var estado = solicitud.Estado.Trim().ToUpperInvariant();
        if (estado is not ("APROBADO" or "RECHAZADO"))
            return BadRequest("El estado debe ser APROBADO o RECHAZADO.");
        if (!await context.Usuario.AnyAsync(x => x.UsuarioId == solicitud.AprobadoPorUsuarioId, cancellationToken))
            return BadRequest("El usuario que resuelve la solicitud no existe.");
        if (!await context.BarrioCodigoPresidente.AnyAsync(x =>
                x.BarrioId == barrioId && x.UsuarioPresidenteId == solicitud.AprobadoPorUsuarioId,
                cancellationToken))
            return StatusCode(StatusCodes.Status403Forbidden,
                "El usuario indicado no es presidente de este barrio.");

        var membresia = await context.UsuarioBarrioMembresia.FindAsync([usuarioId, barrioId], cancellationToken);
        if (membresia is null) return NotFound("Solicitud de membresía no encontrada.");
        if (membresia.EstadoAprobacion != "PENDIENTE")
            return Conflict("La solicitud ya fue resuelta.");

        membresia.EstadoAprobacion = estado;
        membresia.AprobadoPorUsuarioId = solicitud.AprobadoPorUsuarioId;
        membresia.FechaAprobacion = FechaUtc.Ahora;
        await context.SaveChangesAsync(cancellationToken);

        return Ok(new MembresiaDto(membresia.UsuarioId, membresia.BarrioId,
            membresia.EstadoAprobacion, membresia.FechaAprobacion));
    }
}
