namespace ReportesBarriales.Dominio;

public class Reporte
{
    public int ReporteId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal Latitud { get; set; }
    public decimal Longitud { get; set; }
    public DateTime FechaCreacion { get; set; }
}
