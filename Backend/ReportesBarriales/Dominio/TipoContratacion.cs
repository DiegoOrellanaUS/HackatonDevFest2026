namespace ReportesBarriales.Dominio;

public class TipoContratacion
{
    public int TipoContratacionId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal MontoMinimo { get; set; }
    public decimal MontoMaximo { get; set; }
    public int PlazoDias { get; set; }
}
