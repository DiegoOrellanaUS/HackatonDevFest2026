namespace ReportesBarriales.Dominio;

public class CodigoPresidente
{
    public int CodigoId { get; set; }
    public string CodigoUnico { get; set; } = string.Empty;
    public bool Usado { get; set; }
    public DateTime FechaExpiracion { get; set; }
}
