namespace ReportesBarriales.Dominio;

public class Evidencia
{
    public int EvidenciaId { get; set; }
    public string ArchivoUrl { get; set; } = string.Empty;
    public string TipoMime { get; set; } = string.Empty;
}
