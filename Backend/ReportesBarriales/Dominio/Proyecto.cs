namespace ReportesBarriales.Dominio;

public class Proyecto
{
    public int ProyectoId { get; set; }
    public string CodigoProyecto { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public DateOnly? FechaAprobacion { get; set; }
}
