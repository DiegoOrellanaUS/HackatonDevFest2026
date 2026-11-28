namespace ReportesBarriales.Contratos;

public sealed record LicitacionDto(int LicitacionId, int ReporteId, string TituloReporte, int UsuarioId,
    string Username, decimal Presupuesto, string Estado, DateTime FechaCreacion);
