namespace ReportesBarriales.Dominio;

public class ReporteHistorialEstado
{
    public int ReporteId { get; set; }
    public int EstadoReporteId { get; set; }
    public DateTime FechaCambio { get; set; }
    public int UsuarioResponsableId { get; set; }
}
