namespace ReportesBarriales.Dominio;

public class Licitacion
{
    public int LicitacionId { get; set; }
    public int ReporteId { get; set; }
    public int UsuarioId { get; set; }
    public decimal Presupuesto { get; set; }
    public string CvArchivo { get; set; } = string.Empty;
    public string Estado { get; set; } = "PENDIENTE";
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaDecision { get; set; }
}
