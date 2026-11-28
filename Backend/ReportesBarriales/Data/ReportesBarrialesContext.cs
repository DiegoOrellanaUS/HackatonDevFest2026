using Microsoft.EntityFrameworkCore;
using ReportesBarriales.Dominio;

public class ReportesBarrialesContext(DbContextOptions<ReportesBarrialesContext> options) : DbContext(options)
{
    public DbSet<Persona> Persona => Set<Persona>();
    public DbSet<Telefono> Telefono => Set<Telefono>();
    public DbSet<Correo> Correo => Set<Correo>();
    public DbSet<Direccion> Direccion => Set<Direccion>();
    public DbSet<Usuario> Usuario => Set<Usuario>();
    public DbSet<Rol> Rol => Set<Rol>();
    public DbSet<Distrito> Distrito => Set<Distrito>();
    public DbSet<Barrio> Barrio => Set<Barrio>();
    public DbSet<CodigoPresidente> CodigoPresidente => Set<CodigoPresidente>();
    public DbSet<CodigoAcceso> CodigoAcceso => Set<CodigoAcceso>();
    public DbSet<CategoriaReporte> CategoriaReporte => Set<CategoriaReporte>();
    public DbSet<EstadoReporte> EstadoReporte => Set<EstadoReporte>();
    public DbSet<Reporte> Reporte => Set<Reporte>();
    public DbSet<Evidencia> Evidencia => Set<Evidencia>();
    public DbSet<Poa> Poa => Set<Poa>();
    public DbSet<Partida> Partida => Set<Partida>();
    public DbSet<TipoContratacion> TipoContratacion => Set<TipoContratacion>();
    public DbSet<SolicitudContratacion> SolicitudContratacion => Set<SolicitudContratacion>();
    public DbSet<Proyecto> Proyecto => Set<Proyecto>();
    public DbSet<HitoCronograma> HitoCronograma => Set<HitoCronograma>();
    public DbSet<PersonaTelefono> PersonaTelefono => Set<PersonaTelefono>();
    public DbSet<PersonaCorreo> PersonaCorreo => Set<PersonaCorreo>();
    public DbSet<PersonaDireccion> PersonaDireccion => Set<PersonaDireccion>();
    public DbSet<PersonaUsuario> PersonaUsuario => Set<PersonaUsuario>();
    public DbSet<UsuarioRol> UsuarioRol => Set<UsuarioRol>();
    public DbSet<DistritoBarrio> DistritoBarrio => Set<DistritoBarrio>();
    public DbSet<BarrioCodigoPresidente> BarrioCodigoPresidente => Set<BarrioCodigoPresidente>();
    public DbSet<UsuarioBarrioMembresia> UsuarioBarrioMembresia => Set<UsuarioBarrioMembresia>();
    public DbSet<ReporteUbicacionBarrio> ReporteUbicacionBarrio => Set<ReporteUbicacionBarrio>();
    public DbSet<ReporteCategoria> ReporteCategoria => Set<ReporteCategoria>();
    public DbSet<ReporteHistorialEstado> ReporteHistorialEstado => Set<ReporteHistorialEstado>();
    public DbSet<ReporteEvidencia> ReporteEvidencia => Set<ReporteEvidencia>();
    public DbSet<ReporteVoto> ReporteVoto => Set<ReporteVoto>();
    public DbSet<Licitacion> Licitacion => Set<Licitacion>();
    public DbSet<PoaPartida> PoaPartida => Set<PoaPartida>();
    public DbSet<ContratacionTipo> ContratacionTipo => Set<ContratacionTipo>();
    public DbSet<ProyectoReporte> ProyectoReporte => Set<ProyectoReporte>();
    public DbSet<ProyectoPartidaPresupuesto> ProyectoPartidaPresupuesto => Set<ProyectoPartidaPresupuesto>();
    public DbSet<ProyectoContratacion> ProyectoContratacion => Set<ProyectoContratacion>();
    public DbSet<ProyectoCronogramaHito> ProyectoCronogramaHito => Set<ProyectoCronogramaHito>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Persona>(entity =>
        {
            entity.ToTable("persona", "reportes_tarija_5nf");
            entity.HasKey(e => e.PersonaId);
            entity.Property(e => e.PersonaId).HasColumnName("persona_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.Ci).HasColumnName("ci").HasColumnType("varchar(20)").IsRequired();
            entity.Property(e => e.Nombres).HasColumnName("nombres").HasColumnType("varchar(100)").IsRequired();
            entity.Property(e => e.Apellidos).HasColumnName("apellidos").HasColumnType("varchar(100)").IsRequired();
            entity.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento").HasColumnType("date");
            entity.HasIndex(e => e.Ci).IsUnique();
        });
        modelBuilder.Entity<Telefono>(entity =>
        {
            entity.ToTable("telefono", "reportes_tarija_5nf");
            entity.HasKey(e => e.TelefonoId);
            entity.Property(e => e.TelefonoId).HasColumnName("telefono_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.CodigoPais).HasColumnName("codigo_pais").HasColumnType("varchar(10)").IsRequired().HasDefaultValueSql("'+591'").IsRequired();
            entity.Property(e => e.Numero).HasColumnName("numero").HasColumnType("varchar(25)").IsRequired();
            entity.HasIndex(e => e.Numero).IsUnique();
        });
        modelBuilder.Entity<Correo>(entity =>
        {
            entity.ToTable("correo", "reportes_tarija_5nf");
            entity.HasKey(e => e.CorreoId);
            entity.Property(e => e.CorreoId).HasColumnName("correo_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.Email).HasColumnName("email").HasColumnType("varchar(150)").IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();
        });
        modelBuilder.Entity<Direccion>(entity =>
        {
            entity.ToTable("direccion", "reportes_tarija_5nf");
            entity.HasKey(e => e.DireccionId);
            entity.Property(e => e.DireccionId).HasColumnName("direccion_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.CalleAvenida).HasColumnName("calle_avenida").HasColumnType("varchar(150)").IsRequired();
            entity.Property(e => e.NumeroPuerta).HasColumnName("numero_puerta").HasColumnType("varchar(20)");
            entity.Property(e => e.Referencia).HasColumnName("referencia").HasColumnType("varchar(255)");
        });
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("usuario", "reportes_tarija_5nf");
            entity.HasKey(e => e.UsuarioId);
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.Username).HasColumnName("username").HasColumnType("varchar(60)").IsRequired();
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash").HasColumnType("varchar(255)").IsRequired();
            entity.Property(e => e.Activo).HasColumnName("activo").HasColumnType("boolean").IsRequired().HasDefaultValueSql("TRUE").HasSentinel(true).IsRequired();
            entity.HasIndex(e => e.Username).IsUnique();
        });
        modelBuilder.Entity<Rol>(entity =>
        {
            entity.ToTable("rol", "reportes_tarija_5nf");
            entity.HasKey(e => e.RolId);
            entity.Property(e => e.RolId).HasColumnName("rol_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.Nombre).HasColumnName("nombre").HasColumnType("varchar(60)").IsRequired();
            entity.HasIndex(e => e.Nombre).IsUnique();
        });
        modelBuilder.Entity<Distrito>(entity =>
        {
            entity.ToTable("distrito", "reportes_tarija_5nf");
            entity.HasKey(e => e.DistritoId);
            entity.Property(e => e.DistritoId).HasColumnName("distrito_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.Nombre).HasColumnName("nombre").HasColumnType("varchar(80)").IsRequired();
            entity.HasIndex(e => e.Nombre).IsUnique();
        });
        modelBuilder.Entity<Barrio>(entity =>
        {
            entity.ToTable("barrio", "reportes_tarija_5nf");
            entity.HasKey(e => e.BarrioId);
            entity.Property(e => e.BarrioId).HasColumnName("barrio_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.Nombre).HasColumnName("nombre").HasColumnType("varchar(120)").IsRequired();
            entity.Property(e => e.PoligonoGeojson).HasColumnName("poligono_geojson").HasColumnType("text");
        });
        modelBuilder.Entity<CodigoPresidente>(entity =>
        {
            entity.ToTable("codigo_presidente", "reportes_tarija_5nf");
            entity.HasKey(e => e.CodigoId);
            entity.Property(e => e.CodigoId).HasColumnName("codigo_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.CodigoUnico).HasColumnName("codigo_unico").HasColumnType("varchar(50)").IsRequired();
            entity.Property(e => e.Usado).HasColumnName("usado").HasColumnType("boolean").IsRequired().HasDefaultValueSql("FALSE").IsRequired();
            entity.Property(e => e.FechaExpiracion).HasColumnName("fecha_expiracion").HasColumnType("timestamp without time zone").IsRequired();
            entity.HasIndex(e => e.CodigoUnico).IsUnique();
        });
        modelBuilder.Entity<CodigoAcceso>(entity =>
        {
            entity.ToTable("codigo_acceso", "reportes_tarija_5nf");
            entity.HasKey(e => e.CodigoAccesoId);
            entity.Property(e => e.CodigoAccesoId).HasColumnName("codigo_acceso_id").UseIdentityByDefaultColumn();
            entity.Property(e => e.CodigoUnico).HasColumnName("codigo_unico").HasColumnType("varchar(50)").IsRequired();
            entity.Property(e => e.RolId).HasColumnName("rol_id").IsRequired();
            entity.Property(e => e.Usado).HasColumnName("usado").HasColumnType("boolean").IsRequired().HasDefaultValueSql("FALSE");
            entity.Property(e => e.FechaExpiracion).HasColumnName("fecha_expiracion").HasColumnType("timestamp without time zone").IsRequired();
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");
            entity.HasIndex(e => e.CodigoUnico).IsUnique();
            entity.HasOne<Rol>().WithMany().HasForeignKey(e => e.RolId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Usuario>().WithMany().HasForeignKey(e => e.UsuarioId).OnDelete(DeleteBehavior.SetNull);
        });
        modelBuilder.Entity<CategoriaReporte>(entity =>
        {
            entity.ToTable("categoria_reporte", "reportes_tarija_5nf");
            entity.HasKey(e => e.CategoriaId);
            entity.Property(e => e.CategoriaId).HasColumnName("categoria_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.Nombre).HasColumnName("nombre").HasColumnType("varchar(100)").IsRequired();
            entity.HasIndex(e => e.Nombre).IsUnique();
        });
        modelBuilder.Entity<EstadoReporte>(entity =>
        {
            entity.ToTable("estado_reporte", "reportes_tarija_5nf");
            entity.HasKey(e => e.EstadoReporteId);
            entity.Property(e => e.EstadoReporteId).HasColumnName("estado_reporte_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.Nombre).HasColumnName("nombre").HasColumnType("varchar(60)").IsRequired();
            entity.Property(e => e.ColorHex).HasColumnName("color_hex").HasColumnType("varchar(7)").IsRequired();
            entity.HasIndex(e => e.Nombre).IsUnique();
            entity.ToTable(table => table.HasCheckConstraint("CK_estado_reporte_1", @"color_hex ~ '^#[0-9A-Fa-f]{6}$'"));
        });
        modelBuilder.Entity<Reporte>(entity =>
        {
            entity.ToTable("reporte", "reportes_tarija_5nf");
            entity.HasKey(e => e.ReporteId);
            entity.Property(e => e.ReporteId).HasColumnName("reporte_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.Titulo).HasColumnName("titulo").HasColumnType("varchar(180)").IsRequired();
            entity.Property(e => e.Descripcion).HasColumnName("descripcion").HasColumnType("text").IsRequired();
            entity.Property(e => e.Latitud).HasColumnName("latitud").HasColumnType("decimal(10,7)").IsRequired();
            entity.Property(e => e.Longitud).HasColumnName("longitud").HasColumnType("decimal(10,7)").IsRequired();
            entity.Property(e => e.FechaCreacion).HasColumnName("fecha_creacion").HasColumnType("timestamp without time zone").IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
        });
        modelBuilder.Entity<Evidencia>(entity =>
        {
            entity.ToTable("evidencia", "reportes_tarija_5nf");
            entity.HasKey(e => e.EvidenciaId);
            entity.Property(e => e.EvidenciaId).HasColumnName("evidencia_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.ArchivoUrl).HasColumnName("archivo_url").HasColumnType("text").IsRequired();
            entity.Property(e => e.TipoMime).HasColumnName("tipo_mime").HasColumnType("varchar(50)").IsRequired();
        });
        modelBuilder.Entity<Poa>(entity =>
        {
            entity.ToTable("poa", "reportes_tarija_5nf");
            entity.HasKey(e => e.PoaId);
            entity.Property(e => e.PoaId).HasColumnName("poa_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.Gestion).HasColumnName("gestion").HasColumnType("integer").IsRequired();
            entity.Property(e => e.Denominacion).HasColumnName("denominacion").HasColumnType("varchar(200)").IsRequired();
            entity.HasIndex(e => e.Gestion).IsUnique();
            entity.ToTable(table => table.HasCheckConstraint("CK_poa_1", @"gestion >= 2020"));
        });
        modelBuilder.Entity<Partida>(entity =>
        {
            entity.ToTable("partida", "reportes_tarija_5nf");
            entity.HasKey(e => e.PartidaId);
            entity.Property(e => e.PartidaId).HasColumnName("partida_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.CodigoPartida).HasColumnName("codigo_partida").HasColumnType("varchar(50)").IsRequired();
            entity.Property(e => e.NombrePartida).HasColumnName("nombre_partida").HasColumnType("varchar(180)").IsRequired();
            entity.Property(e => e.MontoTecho).HasColumnName("monto_techo").HasColumnType("decimal(14,2)").IsRequired();
            entity.HasIndex(e => e.CodigoPartida).IsUnique();
            entity.ToTable(table => table.HasCheckConstraint("CK_partida_1", @"monto_techo >= 0"));
        });
        modelBuilder.Entity<TipoContratacion>(entity =>
        {
            entity.ToTable("tipo_contratacion", "reportes_tarija_5nf");
            entity.HasKey(e => e.TipoContratacionId);
            entity.Property(e => e.TipoContratacionId).HasColumnName("tipo_contratacion_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.Nombre).HasColumnName("nombre").HasColumnType("varchar(120)").IsRequired();
            entity.Property(e => e.MontoMinimo).HasColumnName("monto_minimo").HasColumnType("decimal(14,2)").IsRequired();
            entity.Property(e => e.MontoMaximo).HasColumnName("monto_maximo").HasColumnType("decimal(14,2)").IsRequired();
            entity.Property(e => e.PlazoDias).HasColumnName("plazo_dias").HasColumnType("integer").IsRequired();
            entity.HasIndex(e => e.Nombre).IsUnique();
            entity.ToTable(table => table.HasCheckConstraint("CK_tipo_contratacion_1", @"monto_minimo >= 0"));
            entity.ToTable(table => table.HasCheckConstraint("CK_tipo_contratacion_2", @"plazo_dias > 0"));
            entity.ToTable(table => table.HasCheckConstraint("CK_tipo_contratacion_3", @"monto_maximo >= monto_minimo"));
        });
        modelBuilder.Entity<SolicitudContratacion>(entity =>
        {
            entity.ToTable("solicitud_contratacion", "reportes_tarija_5nf");
            entity.HasKey(e => e.SolicitudId);
            entity.Property(e => e.SolicitudId).HasColumnName("solicitud_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.CodigoTramite).HasColumnName("codigo_tramite").HasColumnType("varchar(60)").IsRequired();
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio").HasColumnType("date").IsRequired().HasDefaultValueSql("CURRENT_DATE").IsRequired();
            entity.Property(e => e.Estado).HasColumnName("estado").HasColumnType("varchar(50)").IsRequired().HasDefaultValueSql("'INICIADA'").IsRequired();
            entity.HasIndex(e => e.CodigoTramite).IsUnique();
        });
        modelBuilder.Entity<Proyecto>(entity =>
        {
            entity.ToTable("proyecto", "reportes_tarija_5nf");
            entity.HasKey(e => e.ProyectoId);
            entity.Property(e => e.ProyectoId).HasColumnName("proyecto_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.CodigoProyecto).HasColumnName("codigo_proyecto").HasColumnType("varchar(60)").IsRequired();
            entity.Property(e => e.Nombre).HasColumnName("nombre").HasColumnType("varchar(200)").IsRequired();
            entity.Property(e => e.Estado).HasColumnName("estado").HasColumnType("varchar(50)").IsRequired().HasDefaultValueSql("'EN_FORMULACION'").IsRequired();
            entity.Property(e => e.FechaAprobacion).HasColumnName("fecha_aprobacion").HasColumnType("date");
            entity.HasIndex(e => e.CodigoProyecto).IsUnique();
        });
        modelBuilder.Entity<HitoCronograma>(entity =>
        {
            entity.ToTable("hito_cronograma", "reportes_tarija_5nf");
            entity.HasKey(e => e.HitoId);
            entity.Property(e => e.HitoId).HasColumnName("hito_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.TituloActividad).HasColumnName("titulo_actividad").HasColumnType("varchar(200)").IsRequired();
            entity.Property(e => e.FechaInicio).HasColumnName("fecha_inicio").HasColumnType("date").IsRequired();
            entity.Property(e => e.FechaFin).HasColumnName("fecha_fin").HasColumnType("date").IsRequired();
            entity.Property(e => e.PorcentajeAvance).HasColumnName("porcentaje_avance").HasColumnType("integer").IsRequired().HasDefaultValueSql("0").IsRequired();
            entity.ToTable(table => table.HasCheckConstraint("CK_hito_cronograma_1", @"porcentaje_avance BETWEEN 0 AND 100"));
            entity.ToTable(table => table.HasCheckConstraint("CK_hito_cronograma_2", @"fecha_fin >= fecha_inicio"));
        });
        modelBuilder.Entity<PersonaTelefono>(entity =>
        {
            entity.ToTable("persona_telefono", "reportes_tarija_5nf");
            entity.HasKey(e => new { e.PersonaId, e.TelefonoId });
            entity.Property(e => e.PersonaId).HasColumnName("persona_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.TelefonoId).HasColumnName("telefono_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.EsPrincipal).HasColumnName("es_principal").HasColumnType("boolean").IsRequired().HasDefaultValueSql("FALSE").IsRequired();
            entity.HasOne<Persona>().WithMany().HasForeignKey(e => e.PersonaId).HasPrincipalKey(e => e.PersonaId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Telefono>().WithMany().HasForeignKey(e => e.TelefonoId).HasPrincipalKey(e => e.TelefonoId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<PersonaCorreo>(entity =>
        {
            entity.ToTable("persona_correo", "reportes_tarija_5nf");
            entity.HasKey(e => new { e.PersonaId, e.CorreoId });
            entity.Property(e => e.PersonaId).HasColumnName("persona_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.CorreoId).HasColumnName("correo_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.EsPrincipal).HasColumnName("es_principal").HasColumnType("boolean").IsRequired().HasDefaultValueSql("FALSE").IsRequired();
            entity.HasOne<Persona>().WithMany().HasForeignKey(e => e.PersonaId).HasPrincipalKey(e => e.PersonaId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Correo>().WithMany().HasForeignKey(e => e.CorreoId).HasPrincipalKey(e => e.CorreoId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<PersonaDireccion>(entity =>
        {
            entity.ToTable("persona_direccion", "reportes_tarija_5nf");
            entity.HasKey(e => new { e.PersonaId, e.DireccionId });
            entity.Property(e => e.PersonaId).HasColumnName("persona_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.DireccionId).HasColumnName("direccion_id").HasColumnType("integer").IsRequired();
            entity.HasOne<Persona>().WithMany().HasForeignKey(e => e.PersonaId).HasPrincipalKey(e => e.PersonaId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Direccion>().WithMany().HasForeignKey(e => e.DireccionId).HasPrincipalKey(e => e.DireccionId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<PersonaUsuario>(entity =>
        {
            entity.ToTable("persona_usuario", "reportes_tarija_5nf");
            entity.HasKey(e => new { e.PersonaId, e.UsuarioId });
            entity.Property(e => e.PersonaId).HasColumnName("persona_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id").HasColumnType("integer").IsRequired();
            entity.HasIndex(e => e.UsuarioId).IsUnique();
            entity.HasOne<Persona>().WithMany().HasForeignKey(e => e.PersonaId).HasPrincipalKey(e => e.PersonaId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Usuario>().WithMany().HasForeignKey(e => e.UsuarioId).HasPrincipalKey(e => e.UsuarioId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<UsuarioRol>(entity =>
        {
            entity.ToTable("usuario_rol", "reportes_tarija_5nf");
            entity.HasKey(e => new { e.UsuarioId, e.RolId });
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.RolId).HasColumnName("rol_id").HasColumnType("integer").IsRequired();
            entity.HasOne<Usuario>().WithMany().HasForeignKey(e => e.UsuarioId).HasPrincipalKey(e => e.UsuarioId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Rol>().WithMany().HasForeignKey(e => e.RolId).HasPrincipalKey(e => e.RolId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<DistritoBarrio>(entity =>
        {
            entity.ToTable("distrito_barrio", "reportes_tarija_5nf");
            entity.HasKey(e => new { e.DistritoId, e.BarrioId });
            entity.Property(e => e.DistritoId).HasColumnName("distrito_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.BarrioId).HasColumnName("barrio_id").HasColumnType("integer").IsRequired();
            entity.HasIndex(e => e.BarrioId).IsUnique();
            entity.HasOne<Distrito>().WithMany().HasForeignKey(e => e.DistritoId).HasPrincipalKey(e => e.DistritoId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Barrio>().WithMany().HasForeignKey(e => e.BarrioId).HasPrincipalKey(e => e.BarrioId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<BarrioCodigoPresidente>(entity =>
        {
            entity.ToTable("barrio_codigo_presidente", "reportes_tarija_5nf");
            entity.HasKey(e => new { e.BarrioId, e.CodigoId });
            entity.Property(e => e.BarrioId).HasColumnName("barrio_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.CodigoId).HasColumnName("codigo_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.UsuarioPresidenteId).HasColumnName("usuario_presidente_id").HasColumnType("integer");
            entity.HasIndex(e => e.CodigoId).IsUnique();
            entity.HasOne<Barrio>().WithMany().HasForeignKey(e => e.BarrioId).HasPrincipalKey(e => e.BarrioId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<CodigoPresidente>().WithMany().HasForeignKey(e => e.CodigoId).HasPrincipalKey(e => e.CodigoId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Usuario>().WithMany().HasForeignKey(e => e.UsuarioPresidenteId).HasPrincipalKey(e => e.UsuarioId).OnDelete(DeleteBehavior.SetNull);
        });
        modelBuilder.Entity<UsuarioBarrioMembresia>(entity =>
        {
            entity.ToTable("usuario_barrio_membresia", "reportes_tarija_5nf");
            entity.HasKey(e => new { e.UsuarioId, e.BarrioId });
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.BarrioId).HasColumnName("barrio_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.EstadoAprobacion).HasColumnName("estado_aprobacion").HasColumnType("varchar(30)").IsRequired().HasDefaultValueSql("'PENDIENTE'").IsRequired();
            entity.Property(e => e.AprobadoPorUsuarioId).HasColumnName("aprobado_por_usuario_id").HasColumnType("integer");
            entity.Property(e => e.FechaAprobacion).HasColumnName("fecha_aprobacion").HasColumnType("timestamp without time zone");
            entity.HasOne<Usuario>().WithMany().HasForeignKey(e => e.UsuarioId).HasPrincipalKey(e => e.UsuarioId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Barrio>().WithMany().HasForeignKey(e => e.BarrioId).HasPrincipalKey(e => e.BarrioId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Usuario>().WithMany().HasForeignKey(e => e.AprobadoPorUsuarioId).HasPrincipalKey(e => e.UsuarioId).OnDelete(DeleteBehavior.SetNull);
            entity.ToTable(table => table.HasCheckConstraint("CK_usuario_barrio_membresia_1", @"estado_aprobacion IN ('PENDIENTE', 'APROBADO', 'RECHAZADO')"));
        });
        modelBuilder.Entity<ReporteUbicacionBarrio>(entity =>
        {
            entity.ToTable("reporte_ubicacion_barrio", "reportes_tarija_5nf");
            entity.HasKey(e => new { e.ReporteId, e.BarrioId });
            entity.Property(e => e.ReporteId).HasColumnName("reporte_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.BarrioId).HasColumnName("barrio_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.UsuarioAutorId).HasColumnName("usuario_autor_id").HasColumnType("integer").IsRequired();
            entity.HasIndex(e => e.ReporteId).IsUnique();
            entity.HasOne<Reporte>().WithMany().HasForeignKey(e => e.ReporteId).HasPrincipalKey(e => e.ReporteId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Barrio>().WithMany().HasForeignKey(e => e.BarrioId).HasPrincipalKey(e => e.BarrioId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Usuario>().WithMany().HasForeignKey(e => e.UsuarioAutorId).HasPrincipalKey(e => e.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ReporteCategoria>(entity =>
        {
            entity.ToTable("reporte_categoria", "reportes_tarija_5nf");
            entity.HasKey(e => new { e.ReporteId, e.CategoriaId });
            entity.Property(e => e.ReporteId).HasColumnName("reporte_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.CategoriaId).HasColumnName("categoria_id").HasColumnType("integer").IsRequired();
            entity.HasOne<Reporte>().WithMany().HasForeignKey(e => e.ReporteId).HasPrincipalKey(e => e.ReporteId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<CategoriaReporte>().WithMany().HasForeignKey(e => e.CategoriaId).HasPrincipalKey(e => e.CategoriaId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ReporteHistorialEstado>(entity =>
        {
            entity.ToTable("reporte_historial_estado", "reportes_tarija_5nf");
            entity.HasKey(e => new { e.ReporteId, e.EstadoReporteId, e.FechaCambio });
            entity.Property(e => e.ReporteId).HasColumnName("reporte_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.EstadoReporteId).HasColumnName("estado_reporte_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.FechaCambio).HasColumnName("fecha_cambio").HasColumnType("timestamp without time zone").IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
            entity.Property(e => e.UsuarioResponsableId).HasColumnName("usuario_responsable_id").HasColumnType("integer").IsRequired();
            entity.HasOne<Reporte>().WithMany().HasForeignKey(e => e.ReporteId).HasPrincipalKey(e => e.ReporteId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<EstadoReporte>().WithMany().HasForeignKey(e => e.EstadoReporteId).HasPrincipalKey(e => e.EstadoReporteId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Usuario>().WithMany().HasForeignKey(e => e.UsuarioResponsableId).HasPrincipalKey(e => e.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ReporteEvidencia>(entity =>
        {
            entity.ToTable("reporte_evidencia", "reportes_tarija_5nf");
            entity.HasKey(e => new { e.ReporteId, e.EvidenciaId });
            entity.Property(e => e.ReporteId).HasColumnName("reporte_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.EvidenciaId).HasColumnName("evidencia_id").HasColumnType("integer").IsRequired();
            entity.HasOne<Reporte>().WithMany().HasForeignKey(e => e.ReporteId).HasPrincipalKey(e => e.ReporteId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Evidencia>().WithMany().HasForeignKey(e => e.EvidenciaId).HasPrincipalKey(e => e.EvidenciaId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<ReporteVoto>(entity =>
        {
            entity.ToTable("reporte_voto", "reportes_tarija_5nf");
            entity.HasKey(e => e.VotoId);
            entity.Property(e => e.VotoId).HasColumnName("voto_id").UseIdentityByDefaultColumn();
            entity.Property(e => e.ReporteId).HasColumnName("reporte_id").IsRequired();
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id").IsRequired();
            entity.Property(e => e.FechaCreacion).HasColumnName("fecha_creacion").HasColumnType("timestamp without time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.FechaEliminacion).HasColumnName("fecha_eliminacion").HasColumnType("timestamp without time zone");
            entity.HasOne<Reporte>().WithMany().HasForeignKey(e => e.ReporteId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Usuario>().WithMany().HasForeignKey(e => e.UsuarioId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.ReporteId, e.UsuarioId }).IsUnique().HasFilter("fecha_eliminacion IS NULL").HasDatabaseName("ux_reporte_voto_activo");
        });
        modelBuilder.Entity<Licitacion>(entity =>
        {
            entity.ToTable("licitacion", "reportes_tarija_5nf");
            entity.HasKey(e => e.LicitacionId);
            entity.Property(e => e.LicitacionId).HasColumnName("licitacion_id").UseIdentityByDefaultColumn();
            entity.Property(e => e.ReporteId).HasColumnName("reporte_id").IsRequired();
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id").IsRequired();
            entity.Property(e => e.Presupuesto).HasColumnName("presupuesto").HasPrecision(14, 2).IsRequired();
            entity.Property(e => e.CvArchivo).HasColumnName("cv_archivo").HasMaxLength(200).IsRequired();
            entity.Property(e => e.Estado).HasColumnName("estado").HasMaxLength(20).IsRequired();
            entity.Property(e => e.FechaCreacion).HasColumnName("fecha_creacion").HasColumnType("timestamp without time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.FechaDecision).HasColumnName("fecha_decision").HasColumnType("timestamp without time zone");
            entity.HasOne<Reporte>().WithMany().HasForeignKey(e => e.ReporteId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Usuario>().WithMany().HasForeignKey(e => e.UsuarioId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.ReporteId, e.UsuarioId }).IsUnique();
            entity.HasIndex(e => e.ReporteId).IsUnique().HasFilter("estado = 'APROBADA'");
        });
        modelBuilder.Entity<PoaPartida>(entity =>
        {
            entity.ToTable("poa_partida", "reportes_tarija_5nf");
            entity.HasKey(e => new { e.PoaId, e.PartidaId });
            entity.Property(e => e.PoaId).HasColumnName("poa_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.PartidaId).HasColumnName("partida_id").HasColumnType("integer").IsRequired();
            entity.HasIndex(e => e.PartidaId).IsUnique();
            entity.HasOne<Poa>().WithMany().HasForeignKey(e => e.PoaId).HasPrincipalKey(e => e.PoaId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Partida>().WithMany().HasForeignKey(e => e.PartidaId).HasPrincipalKey(e => e.PartidaId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ContratacionTipo>(entity =>
        {
            entity.ToTable("contratacion_tipo", "reportes_tarija_5nf");
            entity.HasKey(e => new { e.SolicitudId, e.TipoContratacionId });
            entity.Property(e => e.SolicitudId).HasColumnName("solicitud_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.TipoContratacionId).HasColumnName("tipo_contratacion_id").HasColumnType("integer").IsRequired();
            entity.HasIndex(e => e.SolicitudId).IsUnique();
            entity.HasOne<SolicitudContratacion>().WithMany().HasForeignKey(e => e.SolicitudId).HasPrincipalKey(e => e.SolicitudId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<TipoContratacion>().WithMany().HasForeignKey(e => e.TipoContratacionId).HasPrincipalKey(e => e.TipoContratacionId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ProyectoReporte>(entity =>
        {
            entity.ToTable("proyecto_reporte", "reportes_tarija_5nf");
            entity.HasKey(e => new { e.ProyectoId, e.ReporteId });
            entity.Property(e => e.ProyectoId).HasColumnName("proyecto_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.ReporteId).HasColumnName("reporte_id").HasColumnType("integer").IsRequired();
            entity.HasOne<Proyecto>().WithMany().HasForeignKey(e => e.ProyectoId).HasPrincipalKey(e => e.ProyectoId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Reporte>().WithMany().HasForeignKey(e => e.ReporteId).HasPrincipalKey(e => e.ReporteId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ProyectoPartidaPresupuesto>(entity =>
        {
            entity.ToTable("proyecto_partida_presupuesto", "reportes_tarija_5nf");
            entity.HasKey(e => new { e.ProyectoId, e.PartidaId });
            entity.Property(e => e.ProyectoId).HasColumnName("proyecto_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.PartidaId).HasColumnName("partida_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.MontoAsignadoBs).HasColumnName("monto_asignado_bs").HasColumnType("decimal(14,2)").IsRequired();
            entity.HasOne<Proyecto>().WithMany().HasForeignKey(e => e.ProyectoId).HasPrincipalKey(e => e.ProyectoId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Partida>().WithMany().HasForeignKey(e => e.PartidaId).HasPrincipalKey(e => e.PartidaId).OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(table => table.HasCheckConstraint("CK_proyecto_partida_presupuesto_1", @"monto_asignado_bs > 0"));
        });
        modelBuilder.Entity<ProyectoContratacion>(entity =>
        {
            entity.ToTable("proyecto_contratacion", "reportes_tarija_5nf");
            entity.HasKey(e => new { e.ProyectoId, e.SolicitudId });
            entity.Property(e => e.ProyectoId).HasColumnName("proyecto_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.SolicitudId).HasColumnName("solicitud_id").HasColumnType("integer").IsRequired();
            entity.HasOne<Proyecto>().WithMany().HasForeignKey(e => e.ProyectoId).HasPrincipalKey(e => e.ProyectoId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<SolicitudContratacion>().WithMany().HasForeignKey(e => e.SolicitudId).HasPrincipalKey(e => e.SolicitudId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<ProyectoCronogramaHito>(entity =>
        {
            entity.ToTable("proyecto_cronograma_hito", "reportes_tarija_5nf");
            entity.HasKey(e => new { e.ProyectoId, e.HitoId });
            entity.Property(e => e.ProyectoId).HasColumnName("proyecto_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.HitoId).HasColumnName("hito_id").HasColumnType("integer").IsRequired();
            entity.Property(e => e.UsuarioResponsableId).HasColumnName("usuario_responsable_id").HasColumnType("integer").IsRequired();
            entity.HasIndex(e => e.HitoId).IsUnique();
            entity.HasOne<Proyecto>().WithMany().HasForeignKey(e => e.ProyectoId).HasPrincipalKey(e => e.ProyectoId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<HitoCronograma>().WithMany().HasForeignKey(e => e.HitoId).HasPrincipalKey(e => e.HitoId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Usuario>().WithMany().HasForeignKey(e => e.UsuarioResponsableId).HasPrincipalKey(e => e.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Reporte>().HasIndex(e => new { e.Latitud, e.Longitud }).HasDatabaseName("idx_reporte_coordenadas");
        modelBuilder.Entity<ReporteHistorialEstado>().HasIndex(e => new { e.ReporteId, e.FechaCambio }).HasDatabaseName("idx_reporte_historial_fecha");
        modelBuilder.Entity<UsuarioBarrioMembresia>().HasIndex(e => new { e.BarrioId, e.EstadoAprobacion }).HasDatabaseName("idx_membresia_barrio_estado");
        modelBuilder.Entity<HitoCronograma>().HasIndex(e => new { e.FechaInicio, e.FechaFin }).HasDatabaseName("idx_cronograma_fechas");

        modelBuilder.Entity<Rol>().HasData(
            new Rol { RolId = 1, Nombre = "ADMINISTRADOR" },
            new Rol { RolId = 2, Nombre = "PRESIDENTE_BARRIO" },
            new Rol { RolId = 3, Nombre = "VECINO" },
            new Rol { RolId = 4, Nombre = "TECNICO_ALCALDIA" },
            new Rol { RolId = 5, Nombre = "PLANIFICADOR_POA" },
            new Rol { RolId = 6, Nombre = "ADQUISICIONES_ALCALDIA" },
            new Rol { RolId = 7, Nombre = "JEFE_PROYECTO" },
            new Rol { RolId = 8, Nombre = "AUTORIDAD_MUNICIPAL" });

        modelBuilder.Entity<EstadoReporte>().HasData(
            new EstadoReporte { EstadoReporteId = 1, Nombre = "PENDIENTE", ColorHex = "#EF4444" },
            new EstadoReporte { EstadoReporteId = 2, Nombre = "AVALADO_BARRIO", ColorHex = "#F97316" },
            new EstadoReporte { EstadoReporteId = 3, Nombre = "EN_REVISION_POA", ColorHex = "#EAB308" },
            new EstadoReporte { EstadoReporteId = 4, Nombre = "PROYECTO_APROBADO", ColorHex = "#3B82F6" },
            new EstadoReporte { EstadoReporteId = 5, Nombre = "RESUELTO", ColorHex = "#22C55E" },
            new EstadoReporte { EstadoReporteId = 6, Nombre = "RECHAZADO", ColorHex = "#9F1239" },
            new EstadoReporte { EstadoReporteId = 7, Nombre = "VERIFICADO_ALCALDIA", ColorHex = "#0F766E" });

        modelBuilder.Entity<CategoriaReporte>().HasData(
            new CategoriaReporte { CategoriaId = 1, Nombre = "Bacheo y Vialidad" },
            new CategoriaReporte { CategoriaId = 2, Nombre = "Alumbrado Público" },
            new CategoriaReporte { CategoriaId = 3, Nombre = "Agua Potable y Alcantarillado" },
            new CategoriaReporte { CategoriaId = 4, Nombre = "Áreas Verdes y Parques" },
            new CategoriaReporte { CategoriaId = 5, Nombre = "Recojo de Basura y Limpieza" },
            new CategoriaReporte { CategoriaId = 6, Nombre = "Seguridad Ciudadana" });

        modelBuilder.Entity<Distrito>().HasData(
            new Distrito { DistritoId = 1, Nombre = "Distrito urbano de Tarija" });
        modelBuilder.Entity<Barrio>().HasData(
            new Barrio { BarrioId = 1, Nombre = "Área piloto de Tarija", PoligonoGeojson = null });
        modelBuilder.Entity<DistritoBarrio>().HasData(
            new DistritoBarrio { DistritoId = 1, BarrioId = 1 });
        modelBuilder.Entity<CodigoPresidente>().HasData(
            new CodigoPresidente
            {
                CodigoId = 1,
                CodigoUnico = "admin",
                Usado = false,
                FechaExpiracion = new DateTime(2099, 12, 31, 23, 59, 59, DateTimeKind.Unspecified)
            });
        modelBuilder.Entity<BarrioCodigoPresidente>().HasData(
            new BarrioCodigoPresidente { BarrioId = 1, CodigoId = 1, UsuarioPresidenteId = null });
        modelBuilder.Entity<CodigoAcceso>().HasData(
            new CodigoAcceso
            {
                CodigoAccesoId = 1,
                CodigoUnico = "alcaldia",
                RolId = 4,
                Usado = false,
                FechaExpiracion = new DateTime(2099, 12, 31, 23, 59, 59, DateTimeKind.Unspecified),
                UsuarioId = null
            });
    }
}
