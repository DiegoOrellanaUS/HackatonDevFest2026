namespace ReportesBarriales.Dominio;

public class Persona
{
    public int PersonaId { get; set; }
    public string Ci { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public DateOnly? FechaNacimiento { get; set; }
}
