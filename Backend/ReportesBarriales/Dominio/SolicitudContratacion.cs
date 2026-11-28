namespace ReportesBarriales.Dominio;

public class SolicitudContratacion
{
    public int SolicitudId { get; set; }
    public string CodigoTramite { get; set; } = string.Empty;
    public DateOnly FechaInicio { get; set; }
    public string Estado { get; set; } = string.Empty;
}
