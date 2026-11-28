namespace ReportesBarriales.Dominio;

public class Partida
{
    public int PartidaId { get; set; }
    public string CodigoPartida { get; set; } = string.Empty;
    public string NombrePartida { get; set; } = string.Empty;
    public decimal MontoTecho { get; set; }
}
