namespace ReportesBarriales.Dominio;

public class UsuarioBarrioMembresia
{
    public int UsuarioId { get; set; }
    public int BarrioId { get; set; }
    public string EstadoAprobacion { get; set; } = string.Empty;
    public int? AprobadoPorUsuarioId { get; set; }
    public DateTime? FechaAprobacion { get; set; }
}
