using Microsoft.EntityFrameworkCore;

public class ReportesBarrialesContext(DbContextOptions<ReportesBarrialesContext> options) : DbContext(options)
{
    public DbSet<ReportesBarriales.Dominio.Prueba> Prueba { get; set; } = default!;
}
