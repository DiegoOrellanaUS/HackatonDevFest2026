using System.ComponentModel.DataAnnotations;

namespace ReportesBarriales.Contratos;

public sealed record BarrioDto(int BarrioId, string Nombre, int DistritoId, string? PoligonoGeojson);
public sealed record CrearBarrioDto(
    [param: Required, StringLength(120, MinimumLength = 2)] string Nombre,
    [param: Range(1, int.MaxValue)] int DistritoId,
    string? PoligonoGeojson);
public sealed record CodigoPresidenteDto(int CodigoId, string Codigo, DateTime FechaExpiracion);

public sealed record SolicitarMembresiaDto(
    [param: Range(1, int.MaxValue)] int UsuarioId,
    [param: Range(1, int.MaxValue)] int BarrioId);
public sealed record ResolverMembresiaDto(
    [param: Required] string Estado,
    [param: Range(1, int.MaxValue)] int AprobadoPorUsuarioId);
public sealed record MembresiaDto(
    int UsuarioId, int BarrioId, string Estado, DateTime? FechaAprobacion,
    string? Username = null, string? NombreVecino = null);

public sealed record DireccionRegistroDto(
    [param: Required, StringLength(150)] string CalleAvenida,
    [param: StringLength(20)] string? NumeroPuerta,
    [param: StringLength(255)] string? Referencia);
public abstract record DatosRegistroDto(
    [param: Required, StringLength(20)] string Ci,
    [param: Required, StringLength(100)] string Nombres,
    [param: Required, StringLength(100)] string Apellidos,
    DateOnly? FechaNacimiento,
    [param: Required, StringLength(60)] string Username,
    [param: Required, MinLength(8), StringLength(128)] string Password,
    [param: Required] DireccionRegistroDto Direccion);
public sealed record RegistrarVecinoDto(
    string Ci, string Nombres, string Apellidos, DateOnly? FechaNacimiento,
    string Username, string Password, DireccionRegistroDto Direccion,
    [param: Range(1, int.MaxValue)] int BarrioId)
    : DatosRegistroDto(Ci, Nombres, Apellidos, FechaNacimiento, Username, Password, Direccion);
public sealed record RegistrarPresidenteDto(
    string Ci, string Nombres, string Apellidos, DateOnly? FechaNacimiento,
    string Username, string Password, DireccionRegistroDto Direccion,
    [param: Required, StringLength(50)] string CodigoInvitacion)
    : DatosRegistroDto(Ci, Nombres, Apellidos, FechaNacimiento, Username, Password, Direccion);
public sealed record RegistrarPersonalAlcaldiaDto(
    string Ci, string Nombres, string Apellidos, DateOnly? FechaNacimiento,
    string Username, string Password, DireccionRegistroDto Direccion,
    [param: Required, StringLength(50)] string CodigoAcceso)
    : DatosRegistroDto(Ci, Nombres, Apellidos, FechaNacimiento, Username, Password, Direccion);
public sealed record CuentaDto(int UsuarioId, string Username, int PersonaId, string Rol, int? BarrioId, string? EstadoMembresia = null);
public sealed record IniciarSesionDto(
    [param: Required, StringLength(60)] string Username,
    [param: Required, StringLength(128)] string Password);

public sealed record CrearReporteDto(
    [param: Required, StringLength(180, MinimumLength = 3)] string Titulo,
    [param: Required, StringLength(5000, MinimumLength = 5)] string Descripcion,
    [param: Range(typeof(decimal), "-90", "90")] decimal Latitud,
    [param: Range(typeof(decimal), "-180", "180")] decimal Longitud,
    [param: Range(1, int.MaxValue)] int BarrioId,
    [param: Range(1, int.MaxValue)] int UsuarioAutorId,
    [param: Range(1, int.MaxValue)] int CategoriaId,
    IReadOnlyList<NuevaEvidenciaDto>? Evidencias);
public sealed record NuevaEvidenciaDto(
    [param: Required, StringLength(500)] string ArchivoUrl,
    [param: Required, StringLength(50)] string TipoMime);
public sealed record EvidenciaSubidaDto(string ArchivoUrl, string TipoMime);
public sealed record CambiarEstadoReporteDto(
    [param: Range(1, int.MaxValue)] int EstadoReporteId,
    [param: Range(1, int.MaxValue)] int UsuarioResponsableId);
public sealed record ReporteDto(
    int ReporteId,
    string Titulo,
    string Descripcion,
    decimal Latitud,
    decimal Longitud,
    DateTime FechaCreacion,
    int BarrioId,
    int UsuarioAutorId,
    int CategoriaId,
    string Categoria,
    string? Estado,
    string? ColorEstado,
    int TotalVotos = 0,
    bool UsuarioVoto = false);
public sealed record VotarReporteDto([param: Range(1, int.MaxValue)] int UsuarioId);
public sealed record HistorialReporteDto(DateTime FechaCambio, string Estado, string Color, int UsuarioResponsableId);
public sealed record CatalogoReporteDto(int Id, string Nombre, string? Color = null);

public sealed record CrearPoaDto(
    [param: Range(2020, 9999)] int Gestion,
    [param: Required, StringLength(200)] string Denominacion);
public sealed record CrearPartidaDto(
    [param: Required, StringLength(50)] string CodigoPartida,
    [param: Required, StringLength(180)] string NombrePartida,
    [param: Range(typeof(decimal), "0", "999999999999.99")] decimal MontoTecho);
public sealed record AsignarPartidaPoaDto([param: Range(1, int.MaxValue)] int PartidaId);
public sealed record PoaDto(int PoaId, int Gestion, string Denominacion);
public sealed record PartidaDto(int PartidaId, string CodigoPartida, string NombrePartida, decimal MontoTecho);

public sealed record CrearTipoContratacionDto(
    [param: Required, StringLength(120)] string Nombre,
    [param: Range(typeof(decimal), "0", "999999999999.99")] decimal MontoMinimo,
    [param: Range(typeof(decimal), "0", "999999999999.99")] decimal MontoMaximo,
    [param: Range(1, 3650)] int PlazoDias);
public sealed record CrearSolicitudContratacionDto(
    [param: Range(1, int.MaxValue)] int TipoContratacionId);
public sealed record TipoContratacionDto(
    int TipoContratacionId, string Nombre, decimal MontoMinimo, decimal MontoMaximo, int PlazoDias);
public sealed record SolicitudContratacionDto(
    int SolicitudId, string CodigoTramite, DateOnly FechaInicio, string Estado, int TipoContratacionId);

public sealed record AsignacionPartidaDto(
    [param: Range(1, int.MaxValue)] int PartidaId,
    [param: Range(typeof(decimal), "0.01", "999999999999.99")] decimal MontoAsignadoBs);
public sealed record CrearProyectoDto(
    [param: Required, StringLength(60)] string CodigoProyecto,
    [param: Required, StringLength(200)] string Nombre,
    [param: Range(1, int.MaxValue)] int PoaId,
    [param: Required, MinLength(1)] IReadOnlyList<int> ReporteIds,
    [param: Range(1, int.MaxValue)] int SolicitudId,
    [param: Required, MinLength(1)] IReadOnlyList<AsignacionPartidaDto> Partidas);
public sealed record AprobarProyectoDto([param: Range(1, int.MaxValue)] int UsuarioResponsableId);
public sealed record ProyectoDto(
    int ProyectoId, string CodigoProyecto, string Nombre, string Estado,
    DateOnly? FechaAprobacion, IReadOnlyList<int> ReporteIds);

public sealed record CrearHitoDto(
    [param: Required, StringLength(200)] string TituloActividad,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    [param: Range(1, int.MaxValue)] int UsuarioResponsableId);
public sealed record ActualizarAvanceHitoDto([param: Range(0, 100)] int PorcentajeAvance);
public sealed record HitoDto(
    int HitoId, string TituloActividad, DateOnly FechaInicio, DateOnly FechaFin,
    int PorcentajeAvance, int ProyectoId, int UsuarioResponsableId);
