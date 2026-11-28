namespace ReportesBarriales.Dominio;

public class CodigoAcceso
{
    public int CodigoAccesoId { get; set; }
    public string CodigoUnico { get; set; } = string.Empty;
    public int RolId { get; set; }
    public bool Usado { get; set; }
    public DateTime FechaExpiracion { get; set; }
    public int? UsuarioId { get; set; }
}
