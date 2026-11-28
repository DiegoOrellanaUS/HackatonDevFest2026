namespace ReportesBarriales.Dominio;

public class ReporteVoto
{
    public int VotoId { get; set; }
    public int ReporteId { get; set; }
    public int UsuarioId { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaEliminacion { get; set; }
}
