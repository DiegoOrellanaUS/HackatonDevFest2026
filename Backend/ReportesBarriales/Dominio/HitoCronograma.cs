namespace ReportesBarriales.Dominio;

public class HitoCronograma
{
    public int HitoId { get; set; }
    public string TituloActividad { get; set; } = string.Empty;
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaFin { get; set; }
    public int PorcentajeAvance { get; set; }
}
