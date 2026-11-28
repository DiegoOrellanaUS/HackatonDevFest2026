namespace ReportesBarriales.Dominio;

public class Direccion
{
    public int DireccionId { get; set; }
    public string CalleAvenida { get; set; } = string.Empty;
    public string? NumeroPuerta { get; set; }
    public string? Referencia { get; set; }
}
