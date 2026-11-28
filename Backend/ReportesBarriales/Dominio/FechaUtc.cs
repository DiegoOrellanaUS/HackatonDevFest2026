namespace ReportesBarriales.Dominio;

public static class FechaUtc
{
    // The SQL schema uses timestamp without time zone; store UTC wall-clock values as Unspecified for Npgsql.
    public static DateTime Ahora => DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);
}
