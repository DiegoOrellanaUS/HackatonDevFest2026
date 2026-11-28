namespace ReportesBarriales.Dominio;

public class Barrio
{
    public int BarrioId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? PoligonoGeojson { get; set; }
}
