using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ReportesBarriales.Contratos;
using ReportesBarriales.Dominio;

namespace ReportesBarriales.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CuentasController(ReportesBarrialesContext context) : ControllerBase
{
    private readonly PasswordHasher<Usuario> _passwordHasher = new();

    [HttpGet("{usuarioId:int}")]
    [Authorize]
    public async Task<ActionResult<CuentaDto>> Obtener(int usuarioId, CancellationToken cancellationToken)
    {
        if (!EsUsuarioActual(usuarioId)) return Forbid();
        var cuenta = await BuscarCuenta(usuarioId, cancellationToken);
        return cuenta is null ? NotFound() : Ok(cuenta);
    }

    [HttpPost("iniciar-sesion")]
    public async Task<ActionResult<CuentaDto>> IniciarSesion(IniciarSesionDto solicitud, CancellationToken cancellationToken)
    {
        var usuario = await context.Usuario.SingleOrDefaultAsync(x => x.Username == solicitud.Username.Trim(), cancellationToken);
        if (usuario is null || !usuario.Activo || string.IsNullOrWhiteSpace(usuario.PasswordHash))
            return Unauthorized("Usuario o contraseña incorrectos.");
        var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.PasswordHash, solicitud.Password);
        if (resultado == PasswordVerificationResult.Failed) return Unauthorized("Usuario o contraseña incorrectos.");

        var cuenta = await BuscarCuenta(usuario.UsuarioId, cancellationToken);
        if (cuenta is null) return Unauthorized("La cuenta no tiene un perfil válido.");
        if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
        {
            usuario.PasswordHash = _passwordHasher.HashPassword(usuario, solicitud.Password);
            await context.SaveChangesAsync(cancellationToken);
        }
        await IniciarCookie(cuenta);
        return Ok(cuenta);
    }

    [HttpPost("cerrar-sesion")]
    [Authorize]
    public async Task<IActionResult> CerrarSesion()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    [HttpPost("vecinos")]
    public async Task<ActionResult<CuentaDto>> RegistrarVecino(
        RegistrarVecinoDto solicitud, CancellationToken cancellationToken)
    {
        if (!await context.Barrio.AnyAsync(x => x.BarrioId == solicitud.BarrioId, cancellationToken))
            return BadRequest("El barrio indicado no existe.");
        var rol = await context.Rol.FirstOrDefaultAsync(x => x.Nombre == "VECINO", cancellationToken);
        if (rol is null) return StatusCode(500, "No está configurado el rol VECINO.");
        if (await YaExisteCuenta(solicitud, cancellationToken))
            return Conflict("El CI o el nombre de usuario ya está registrado.");

        var cuenta = CrearCuenta(solicitud, rol);
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        await GuardarCuenta(cuenta, solicitud.Direccion, cancellationToken);
        context.UsuarioBarrioMembresia.Add(new UsuarioBarrioMembresia
        {
            UsuarioId = cuenta.Usuario.UsuarioId,
            BarrioId = solicitud.BarrioId,
            EstadoAprobacion = "PENDIENTE"
        });
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var respuesta = new CuentaDto(cuenta.Usuario.UsuarioId, cuenta.Usuario.Username,
            cuenta.Persona.PersonaId, rol.Nombre, solicitud.BarrioId, "PENDIENTE");
        await IniciarCookie(respuesta);
        return CreatedAtAction(nameof(Obtener), new { usuarioId = cuenta.Usuario.UsuarioId }, respuesta);
    }

    [HttpPost("presidentes")]
    public async Task<ActionResult<CuentaDto>> RegistrarPresidente(
        RegistrarPresidenteDto solicitud, CancellationToken cancellationToken)
    {
        var invitacion = await (from relacion in context.BarrioCodigoPresidente
                                join codigo in context.CodigoPresidente on relacion.CodigoId equals codigo.CodigoId
                                where codigo.CodigoUnico == solicitud.CodigoInvitacion &&
                                      !codigo.Usado && codigo.FechaExpiracion > FechaUtc.Ahora &&
                                      relacion.UsuarioPresidenteId == null
                                select new { relacion.BarrioId, codigo.CodigoId })
            .FirstOrDefaultAsync(cancellationToken);
        if (invitacion is null) return BadRequest("El código es inválido, vencido o ya fue utilizado.");
        var rol = await context.Rol.FirstOrDefaultAsync(x => x.Nombre == "PRESIDENTE_BARRIO", cancellationToken);
        if (rol is null) return StatusCode(500, "No está configurado el rol PRESIDENTE_BARRIO.");
        if (await YaExisteCuenta(solicitud, cancellationToken))
            return Conflict("El CI o el nombre de usuario ya está registrado.");

        var cuenta = CrearCuenta(solicitud, rol);
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        await GuardarCuenta(cuenta, solicitud.Direccion, cancellationToken);
        context.UsuarioBarrioMembresia.Add(new UsuarioBarrioMembresia
        {
            UsuarioId = cuenta.Usuario.UsuarioId,
            BarrioId = invitacion.BarrioId,
            EstadoAprobacion = "APROBADO",
            AprobadoPorUsuarioId = cuenta.Usuario.UsuarioId,
            FechaAprobacion = FechaUtc.Ahora
        });
        var relacionCodigo = await context.BarrioCodigoPresidente
            .FirstAsync(x => x.CodigoId == invitacion.CodigoId, cancellationToken);
        relacionCodigo.UsuarioPresidenteId = cuenta.Usuario.UsuarioId;
        var codigoUsado = await context.CodigoPresidente.FindAsync([invitacion.CodigoId], cancellationToken);
        codigoUsado!.Usado = true;
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var respuesta = new CuentaDto(cuenta.Usuario.UsuarioId, cuenta.Usuario.Username,
            cuenta.Persona.PersonaId, rol.Nombre, invitacion.BarrioId, "APROBADO");
        await IniciarCookie(respuesta);
        return CreatedAtAction(nameof(Obtener), new { usuarioId = cuenta.Usuario.UsuarioId }, respuesta);
    }

    [HttpPost("alcaldia")]
    public async Task<ActionResult<CuentaDto>> RegistrarPersonalAlcaldia(
        RegistrarPersonalAlcaldiaDto solicitud, CancellationToken cancellationToken)
    {
        var rol = await context.Rol.FirstOrDefaultAsync(x => x.Nombre == "TECNICO_ALCALDIA", cancellationToken);
        if (rol is null) return StatusCode(500, "No está configurado el rol TECNICO_ALCALDIA.");
        var codigo = await context.CodigoAcceso.FirstOrDefaultAsync(x =>
            x.CodigoUnico == solicitud.CodigoAcceso.Trim() && x.RolId == rol.RolId &&
            !x.Usado && x.UsuarioId == null && x.FechaExpiracion > FechaUtc.Ahora, cancellationToken);
        if (codigo is null) return BadRequest("El código de Alcaldía es inválido, vencido o ya fue utilizado.");
        if (await YaExisteCuenta(solicitud, cancellationToken))
            return Conflict("El CI o el nombre de usuario ya está registrado.");

        var cuenta = CrearCuenta(solicitud, rol);
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        await GuardarCuenta(cuenta, solicitud.Direccion, cancellationToken);
        codigo.Usado = true;
        codigo.UsuarioId = cuenta.Usuario.UsuarioId;
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var respuesta = new CuentaDto(cuenta.Usuario.UsuarioId, cuenta.Usuario.Username,
            cuenta.Persona.PersonaId, rol.Nombre, null, "APROBADO");
        await IniciarCookie(respuesta);
        return CreatedAtAction(nameof(Obtener), new { usuarioId = cuenta.Usuario.UsuarioId }, respuesta);
    }

    private Task<CuentaDto?> BuscarCuenta(int usuarioId, CancellationToken cancellationToken) =>
        (from usuario in context.Usuario.AsNoTracking()
         join personaUsuario in context.PersonaUsuario.AsNoTracking() on usuario.UsuarioId equals personaUsuario.UsuarioId
         join persona in context.Persona.AsNoTracking() on personaUsuario.PersonaId equals persona.PersonaId
         join usuarioRol in context.UsuarioRol.AsNoTracking() on usuario.UsuarioId equals usuarioRol.UsuarioId
         join rol in context.Rol.AsNoTracking() on usuarioRol.RolId equals rol.RolId
         where usuario.UsuarioId == usuarioId
         select new CuentaDto(usuario.UsuarioId, usuario.Username, persona.PersonaId, rol.Nombre,
             context.UsuarioBarrioMembresia.Where(x => x.UsuarioId == usuario.UsuarioId).Select(x => (int?)x.BarrioId).FirstOrDefault()
                 ?? context.BarrioCodigoPresidente.Where(x => x.UsuarioPresidenteId == usuario.UsuarioId).Select(x => (int?)x.BarrioId).FirstOrDefault(),
             context.UsuarioBarrioMembresia.Where(x => x.UsuarioId == usuario.UsuarioId).Select(x => x.EstadoAprobacion).FirstOrDefault()
                 ?? (rol.Nombre == "PRESIDENTE_BARRIO" ? "APROBADO" : null)))
        .FirstOrDefaultAsync(cancellationToken);

    private async Task IniciarCookie(CuentaDto cuenta)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, cuenta.UsuarioId.ToString()),
            new(ClaimTypes.Name, cuenta.Username),
            new(ClaimTypes.Role, cuenta.Rol)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity), new AuthenticationProperties { IsPersistent = true });
    }

    private bool EsUsuarioActual(int usuarioId) =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var actual) && actual == usuarioId;

    private async Task<bool> YaExisteCuenta(DatosRegistroDto solicitud, CancellationToken cancellationToken) =>
        await context.Persona.AnyAsync(x => x.Ci == solicitud.Ci, cancellationToken) ||
        await context.Usuario.AnyAsync(x => x.Username == solicitud.Username, cancellationToken);

    private (Persona Persona, Usuario Usuario, Rol Rol) CrearCuenta(DatosRegistroDto solicitud, Rol rol)
    {
        var persona = new Persona
        {
            Ci = solicitud.Ci.Trim(),
            Nombres = solicitud.Nombres.Trim(),
            Apellidos = solicitud.Apellidos.Trim(),
            FechaNacimiento = solicitud.FechaNacimiento
        };
        var usuario = new Usuario { Username = solicitud.Username.Trim(), Activo = true };
        usuario.PasswordHash = _passwordHasher.HashPassword(usuario, solicitud.Password);
        return (persona, usuario, rol);
    }

    private async Task GuardarCuenta(
        (Persona Persona, Usuario Usuario, Rol Rol) cuenta,
        DireccionRegistroDto direccion,
        CancellationToken cancellationToken)
    {
        var entidadDireccion = new Direccion
        {
            CalleAvenida = direccion.CalleAvenida.Trim(),
            NumeroPuerta = direccion.NumeroPuerta?.Trim(),
            Referencia = direccion.Referencia?.Trim()
        };
        context.Persona.Add(cuenta.Persona);
        context.Usuario.Add(cuenta.Usuario);
        context.Direccion.Add(entidadDireccion);
        await context.SaveChangesAsync(cancellationToken);
        context.PersonaUsuario.Add(new PersonaUsuario
        {
            PersonaId = cuenta.Persona.PersonaId,
            UsuarioId = cuenta.Usuario.UsuarioId
        });
        context.UsuarioRol.Add(new UsuarioRol
        {
            UsuarioId = cuenta.Usuario.UsuarioId,
            RolId = cuenta.Rol.RolId
        });
        context.PersonaDireccion.Add(new PersonaDireccion
        {
            PersonaId = cuenta.Persona.PersonaId,
            DireccionId = entidadDireccion.DireccionId
        });
    }
}
