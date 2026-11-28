using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ReportesBarriales.Migrations
{
    /// <inheritdoc />
    public partial class ModeloInicialReportesBarriales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Prueba");

            migrationBuilder.EnsureSchema(
                name: "reportes_tarija_5nf");

            migrationBuilder.CreateTable(
                name: "barrio",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    barrio_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "varchar(120)", nullable: false),
                    poligono_geojson = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_barrio", x => x.barrio_id);
                });

            migrationBuilder.CreateTable(
                name: "categoria_reporte",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    categoria_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "varchar(100)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categoria_reporte", x => x.categoria_id);
                });

            migrationBuilder.CreateTable(
                name: "codigo_presidente",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    codigo_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo_unico = table.Column<string>(type: "varchar(50)", nullable: false),
                    usado = table.Column<bool>(type: "boolean", nullable: false, defaultValueSql: "FALSE"),
                    fecha_expiracion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_codigo_presidente", x => x.codigo_id);
                });

            migrationBuilder.CreateTable(
                name: "correo",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    correo_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    email = table.Column<string>(type: "varchar(150)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_correo", x => x.correo_id);
                });

            migrationBuilder.CreateTable(
                name: "direccion",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    direccion_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    calle_avenida = table.Column<string>(type: "varchar(150)", nullable: false),
                    numero_puerta = table.Column<string>(type: "varchar(20)", nullable: true),
                    referencia = table.Column<string>(type: "varchar(255)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_direccion", x => x.direccion_id);
                });

            migrationBuilder.CreateTable(
                name: "distrito",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    distrito_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "varchar(80)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_distrito", x => x.distrito_id);
                });

            migrationBuilder.CreateTable(
                name: "estado_reporte",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    estado_reporte_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "varchar(60)", nullable: false),
                    color_hex = table.Column<string>(type: "varchar(7)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_estado_reporte", x => x.estado_reporte_id);
                    table.CheckConstraint("CK_estado_reporte_1", "color_hex ~ '^#[0-9A-Fa-f]{6}$'");
                });

            migrationBuilder.CreateTable(
                name: "evidencia",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    evidencia_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    archivo_url = table.Column<string>(type: "text", nullable: false),
                    tipo_mime = table.Column<string>(type: "varchar(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_evidencia", x => x.evidencia_id);
                });

            migrationBuilder.CreateTable(
                name: "hito_cronograma",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    hito_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    titulo_actividad = table.Column<string>(type: "varchar(200)", nullable: false),
                    fecha_inicio = table.Column<DateOnly>(type: "date", nullable: false),
                    fecha_fin = table.Column<DateOnly>(type: "date", nullable: false),
                    porcentaje_avance = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "0")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hito_cronograma", x => x.hito_id);
                    table.CheckConstraint("CK_hito_cronograma_1", "porcentaje_avance BETWEEN 0 AND 100");
                    table.CheckConstraint("CK_hito_cronograma_2", "fecha_fin >= fecha_inicio");
                });

            migrationBuilder.CreateTable(
                name: "partida",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    partida_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo_partida = table.Column<string>(type: "varchar(50)", nullable: false),
                    nombre_partida = table.Column<string>(type: "varchar(180)", nullable: false),
                    monto_techo = table.Column<decimal>(type: "numeric(14,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_partida", x => x.partida_id);
                    table.CheckConstraint("CK_partida_1", "monto_techo >= 0");
                });

            migrationBuilder.CreateTable(
                name: "persona",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    persona_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ci = table.Column<string>(type: "varchar(20)", nullable: false),
                    nombres = table.Column<string>(type: "varchar(100)", nullable: false),
                    apellidos = table.Column<string>(type: "varchar(100)", nullable: false),
                    fecha_nacimiento = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_persona", x => x.persona_id);
                });

            migrationBuilder.CreateTable(
                name: "poa",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    poa_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    gestion = table.Column<int>(type: "integer", nullable: false),
                    denominacion = table.Column<string>(type: "varchar(200)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_poa", x => x.poa_id);
                    table.CheckConstraint("CK_poa_1", "gestion >= 2020");
                });

            migrationBuilder.CreateTable(
                name: "proyecto",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    proyecto_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo_proyecto = table.Column<string>(type: "varchar(60)", nullable: false),
                    nombre = table.Column<string>(type: "varchar(200)", nullable: false),
                    estado = table.Column<string>(type: "varchar(50)", nullable: false, defaultValueSql: "'EN_FORMULACION'"),
                    fecha_aprobacion = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_proyecto", x => x.proyecto_id);
                });

            migrationBuilder.CreateTable(
                name: "reporte",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    reporte_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    titulo = table.Column<string>(type: "varchar(180)", nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: false),
                    latitud = table.Column<decimal>(type: "numeric(10,7)", nullable: false),
                    longitud = table.Column<decimal>(type: "numeric(10,7)", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reporte", x => x.reporte_id);
                });

            migrationBuilder.CreateTable(
                name: "rol",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    rol_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "varchar(60)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rol", x => x.rol_id);
                });

            migrationBuilder.CreateTable(
                name: "solicitud_contratacion",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    solicitud_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo_tramite = table.Column<string>(type: "varchar(60)", nullable: false),
                    fecha_inicio = table.Column<DateOnly>(type: "date", nullable: false, defaultValueSql: "CURRENT_DATE"),
                    estado = table.Column<string>(type: "varchar(50)", nullable: false, defaultValueSql: "'INICIADA'")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_solicitud_contratacion", x => x.solicitud_id);
                });

            migrationBuilder.CreateTable(
                name: "telefono",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    telefono_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo_pais = table.Column<string>(type: "varchar(10)", nullable: false, defaultValueSql: "'+591'"),
                    numero = table.Column<string>(type: "varchar(25)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_telefono", x => x.telefono_id);
                });

            migrationBuilder.CreateTable(
                name: "tipo_contratacion",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    tipo_contratacion_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "varchar(120)", nullable: false),
                    monto_minimo = table.Column<decimal>(type: "numeric(14,2)", nullable: false),
                    monto_maximo = table.Column<decimal>(type: "numeric(14,2)", nullable: false),
                    plazo_dias = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tipo_contratacion", x => x.tipo_contratacion_id);
                    table.CheckConstraint("CK_tipo_contratacion_1", "monto_minimo >= 0");
                    table.CheckConstraint("CK_tipo_contratacion_2", "plazo_dias > 0");
                    table.CheckConstraint("CK_tipo_contratacion_3", "monto_maximo >= monto_minimo");
                });

            migrationBuilder.CreateTable(
                name: "usuario",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    usuario_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    username = table.Column<string>(type: "varchar(60)", nullable: false),
                    password_hash = table.Column<string>(type: "varchar(255)", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false, defaultValueSql: "TRUE")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuario", x => x.usuario_id);
                });

            migrationBuilder.CreateTable(
                name: "distrito_barrio",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    distrito_id = table.Column<int>(type: "integer", nullable: false),
                    barrio_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_distrito_barrio", x => new { x.distrito_id, x.barrio_id });
                    table.ForeignKey(
                        name: "FK_distrito_barrio_barrio_barrio_id",
                        column: x => x.barrio_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "barrio",
                        principalColumn: "barrio_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_distrito_barrio_distrito_distrito_id",
                        column: x => x.distrito_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "distrito",
                        principalColumn: "distrito_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "persona_correo",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    persona_id = table.Column<int>(type: "integer", nullable: false),
                    correo_id = table.Column<int>(type: "integer", nullable: false),
                    es_principal = table.Column<bool>(type: "boolean", nullable: false, defaultValueSql: "FALSE")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_persona_correo", x => new { x.persona_id, x.correo_id });
                    table.ForeignKey(
                        name: "FK_persona_correo_correo_correo_id",
                        column: x => x.correo_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "correo",
                        principalColumn: "correo_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_persona_correo_persona_persona_id",
                        column: x => x.persona_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "persona",
                        principalColumn: "persona_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "persona_direccion",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    persona_id = table.Column<int>(type: "integer", nullable: false),
                    direccion_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_persona_direccion", x => new { x.persona_id, x.direccion_id });
                    table.ForeignKey(
                        name: "FK_persona_direccion_direccion_direccion_id",
                        column: x => x.direccion_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "direccion",
                        principalColumn: "direccion_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_persona_direccion_persona_persona_id",
                        column: x => x.persona_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "persona",
                        principalColumn: "persona_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "poa_partida",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    poa_id = table.Column<int>(type: "integer", nullable: false),
                    partida_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_poa_partida", x => new { x.poa_id, x.partida_id });
                    table.ForeignKey(
                        name: "FK_poa_partida_partida_partida_id",
                        column: x => x.partida_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "partida",
                        principalColumn: "partida_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_poa_partida_poa_poa_id",
                        column: x => x.poa_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "poa",
                        principalColumn: "poa_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "proyecto_partida_presupuesto",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    proyecto_id = table.Column<int>(type: "integer", nullable: false),
                    partida_id = table.Column<int>(type: "integer", nullable: false),
                    monto_asignado_bs = table.Column<decimal>(type: "numeric(14,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_proyecto_partida_presupuesto", x => new { x.proyecto_id, x.partida_id });
                    table.CheckConstraint("CK_proyecto_partida_presupuesto_1", "monto_asignado_bs > 0");
                    table.ForeignKey(
                        name: "FK_proyecto_partida_presupuesto_partida_partida_id",
                        column: x => x.partida_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "partida",
                        principalColumn: "partida_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_proyecto_partida_presupuesto_proyecto_proyecto_id",
                        column: x => x.proyecto_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "proyecto",
                        principalColumn: "proyecto_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "proyecto_reporte",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    proyecto_id = table.Column<int>(type: "integer", nullable: false),
                    reporte_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_proyecto_reporte", x => new { x.proyecto_id, x.reporte_id });
                    table.ForeignKey(
                        name: "FK_proyecto_reporte_proyecto_proyecto_id",
                        column: x => x.proyecto_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "proyecto",
                        principalColumn: "proyecto_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_proyecto_reporte_reporte_reporte_id",
                        column: x => x.reporte_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "reporte",
                        principalColumn: "reporte_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "reporte_categoria",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    reporte_id = table.Column<int>(type: "integer", nullable: false),
                    categoria_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reporte_categoria", x => new { x.reporte_id, x.categoria_id });
                    table.ForeignKey(
                        name: "FK_reporte_categoria_categoria_reporte_categoria_id",
                        column: x => x.categoria_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "categoria_reporte",
                        principalColumn: "categoria_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_reporte_categoria_reporte_reporte_id",
                        column: x => x.reporte_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "reporte",
                        principalColumn: "reporte_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "reporte_evidencia",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    reporte_id = table.Column<int>(type: "integer", nullable: false),
                    evidencia_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reporte_evidencia", x => new { x.reporte_id, x.evidencia_id });
                    table.ForeignKey(
                        name: "FK_reporte_evidencia_evidencia_evidencia_id",
                        column: x => x.evidencia_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "evidencia",
                        principalColumn: "evidencia_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_reporte_evidencia_reporte_reporte_id",
                        column: x => x.reporte_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "reporte",
                        principalColumn: "reporte_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "proyecto_contratacion",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    proyecto_id = table.Column<int>(type: "integer", nullable: false),
                    solicitud_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_proyecto_contratacion", x => new { x.proyecto_id, x.solicitud_id });
                    table.ForeignKey(
                        name: "FK_proyecto_contratacion_proyecto_proyecto_id",
                        column: x => x.proyecto_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "proyecto",
                        principalColumn: "proyecto_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_proyecto_contratacion_solicitud_contratacion_solicitud_id",
                        column: x => x.solicitud_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "solicitud_contratacion",
                        principalColumn: "solicitud_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "persona_telefono",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    persona_id = table.Column<int>(type: "integer", nullable: false),
                    telefono_id = table.Column<int>(type: "integer", nullable: false),
                    es_principal = table.Column<bool>(type: "boolean", nullable: false, defaultValueSql: "FALSE")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_persona_telefono", x => new { x.persona_id, x.telefono_id });
                    table.ForeignKey(
                        name: "FK_persona_telefono_persona_persona_id",
                        column: x => x.persona_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "persona",
                        principalColumn: "persona_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_persona_telefono_telefono_telefono_id",
                        column: x => x.telefono_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "telefono",
                        principalColumn: "telefono_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "contratacion_tipo",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    solicitud_id = table.Column<int>(type: "integer", nullable: false),
                    tipo_contratacion_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contratacion_tipo", x => new { x.solicitud_id, x.tipo_contratacion_id });
                    table.ForeignKey(
                        name: "FK_contratacion_tipo_solicitud_contratacion_solicitud_id",
                        column: x => x.solicitud_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "solicitud_contratacion",
                        principalColumn: "solicitud_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_contratacion_tipo_tipo_contratacion_tipo_contratacion_id",
                        column: x => x.tipo_contratacion_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "tipo_contratacion",
                        principalColumn: "tipo_contratacion_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "barrio_codigo_presidente",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    barrio_id = table.Column<int>(type: "integer", nullable: false),
                    codigo_id = table.Column<int>(type: "integer", nullable: false),
                    usuario_presidente_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_barrio_codigo_presidente", x => new { x.barrio_id, x.codigo_id });
                    table.ForeignKey(
                        name: "FK_barrio_codigo_presidente_barrio_barrio_id",
                        column: x => x.barrio_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "barrio",
                        principalColumn: "barrio_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_barrio_codigo_presidente_codigo_presidente_codigo_id",
                        column: x => x.codigo_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "codigo_presidente",
                        principalColumn: "codigo_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_barrio_codigo_presidente_usuario_usuario_presidente_id",
                        column: x => x.usuario_presidente_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "usuario",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "persona_usuario",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    persona_id = table.Column<int>(type: "integer", nullable: false),
                    usuario_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_persona_usuario", x => new { x.persona_id, x.usuario_id });
                    table.ForeignKey(
                        name: "FK_persona_usuario_persona_persona_id",
                        column: x => x.persona_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "persona",
                        principalColumn: "persona_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_persona_usuario_usuario_usuario_id",
                        column: x => x.usuario_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "usuario",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "proyecto_cronograma_hito",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    proyecto_id = table.Column<int>(type: "integer", nullable: false),
                    hito_id = table.Column<int>(type: "integer", nullable: false),
                    usuario_responsable_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_proyecto_cronograma_hito", x => new { x.proyecto_id, x.hito_id });
                    table.ForeignKey(
                        name: "FK_proyecto_cronograma_hito_hito_cronograma_hito_id",
                        column: x => x.hito_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "hito_cronograma",
                        principalColumn: "hito_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_proyecto_cronograma_hito_proyecto_proyecto_id",
                        column: x => x.proyecto_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "proyecto",
                        principalColumn: "proyecto_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_proyecto_cronograma_hito_usuario_usuario_responsable_id",
                        column: x => x.usuario_responsable_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "usuario",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "reporte_historial_estado",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    reporte_id = table.Column<int>(type: "integer", nullable: false),
                    estado_reporte_id = table.Column<int>(type: "integer", nullable: false),
                    fecha_cambio = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    usuario_responsable_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reporte_historial_estado", x => new { x.reporte_id, x.estado_reporte_id, x.fecha_cambio });
                    table.ForeignKey(
                        name: "FK_reporte_historial_estado_estado_reporte_estado_reporte_id",
                        column: x => x.estado_reporte_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "estado_reporte",
                        principalColumn: "estado_reporte_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_reporte_historial_estado_reporte_reporte_id",
                        column: x => x.reporte_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "reporte",
                        principalColumn: "reporte_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_reporte_historial_estado_usuario_usuario_responsable_id",
                        column: x => x.usuario_responsable_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "usuario",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "reporte_ubicacion_barrio",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    reporte_id = table.Column<int>(type: "integer", nullable: false),
                    barrio_id = table.Column<int>(type: "integer", nullable: false),
                    usuario_autor_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reporte_ubicacion_barrio", x => new { x.reporte_id, x.barrio_id });
                    table.ForeignKey(
                        name: "FK_reporte_ubicacion_barrio_barrio_barrio_id",
                        column: x => x.barrio_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "barrio",
                        principalColumn: "barrio_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_reporte_ubicacion_barrio_reporte_reporte_id",
                        column: x => x.reporte_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "reporte",
                        principalColumn: "reporte_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_reporte_ubicacion_barrio_usuario_usuario_autor_id",
                        column: x => x.usuario_autor_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "usuario",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "usuario_barrio_membresia",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    usuario_id = table.Column<int>(type: "integer", nullable: false),
                    barrio_id = table.Column<int>(type: "integer", nullable: false),
                    estado_aprobacion = table.Column<string>(type: "varchar(30)", nullable: false, defaultValueSql: "'PENDIENTE'"),
                    aprobado_por_usuario_id = table.Column<int>(type: "integer", nullable: true),
                    fecha_aprobacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuario_barrio_membresia", x => new { x.usuario_id, x.barrio_id });
                    table.CheckConstraint("CK_usuario_barrio_membresia_1", "estado_aprobacion IN ('PENDIENTE', 'APROBADO', 'RECHAZADO')");
                    table.ForeignKey(
                        name: "FK_usuario_barrio_membresia_barrio_barrio_id",
                        column: x => x.barrio_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "barrio",
                        principalColumn: "barrio_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_usuario_barrio_membresia_usuario_aprobado_por_usuario_id",
                        column: x => x.aprobado_por_usuario_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "usuario",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_usuario_barrio_membresia_usuario_usuario_id",
                        column: x => x.usuario_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "usuario",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "usuario_rol",
                schema: "reportes_tarija_5nf",
                columns: table => new
                {
                    usuario_id = table.Column<int>(type: "integer", nullable: false),
                    rol_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuario_rol", x => new { x.usuario_id, x.rol_id });
                    table.ForeignKey(
                        name: "FK_usuario_rol_rol_rol_id",
                        column: x => x.rol_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "rol",
                        principalColumn: "rol_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_usuario_rol_usuario_usuario_id",
                        column: x => x.usuario_id,
                        principalSchema: "reportes_tarija_5nf",
                        principalTable: "usuario",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "reportes_tarija_5nf",
                table: "categoria_reporte",
                columns: new[] { "categoria_id", "nombre" },
                values: new object[,]
                {
                    { 1, "Bacheo y Vialidad" },
                    { 2, "Alumbrado Público" },
                    { 3, "Agua Potable y Alcantarillado" },
                    { 4, "Áreas Verdes y Parques" },
                    { 5, "Recojo de Basura y Limpieza" },
                    { 6, "Seguridad Ciudadana" }
                });

            migrationBuilder.InsertData(
                schema: "reportes_tarija_5nf",
                table: "estado_reporte",
                columns: new[] { "estado_reporte_id", "color_hex", "nombre" },
                values: new object[,]
                {
                    { 1, "#EF4444", "PENDIENTE" },
                    { 2, "#F97316", "AVALADO_BARRIO" },
                    { 3, "#EAB308", "EN_REVISION_POA" },
                    { 4, "#3B82F6", "PROYECTO_APROBADO" },
                    { 5, "#22C55E", "RESUELTO" }
                });

            migrationBuilder.InsertData(
                schema: "reportes_tarija_5nf",
                table: "rol",
                columns: new[] { "rol_id", "nombre" },
                values: new object[,]
                {
                    { 1, "ADMINISTRADOR" },
                    { 2, "PRESIDENTE_BARRIO" },
                    { 3, "VECINO" },
                    { 4, "TECNICO_ALCALDIA" },
                    { 5, "PLANIFICADOR_POA" },
                    { 6, "ADQUISICIONES_ALCALDIA" },
                    { 7, "JEFE_PROYECTO" },
                    { 8, "AUTORIDAD_MUNICIPAL" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_barrio_codigo_presidente_codigo_id",
                schema: "reportes_tarija_5nf",
                table: "barrio_codigo_presidente",
                column: "codigo_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_barrio_codigo_presidente_usuario_presidente_id",
                schema: "reportes_tarija_5nf",
                table: "barrio_codigo_presidente",
                column: "usuario_presidente_id");

            migrationBuilder.CreateIndex(
                name: "IX_categoria_reporte_nombre",
                schema: "reportes_tarija_5nf",
                table: "categoria_reporte",
                column: "nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_codigo_presidente_codigo_unico",
                schema: "reportes_tarija_5nf",
                table: "codigo_presidente",
                column: "codigo_unico",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_contratacion_tipo_solicitud_id",
                schema: "reportes_tarija_5nf",
                table: "contratacion_tipo",
                column: "solicitud_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_contratacion_tipo_tipo_contratacion_id",
                schema: "reportes_tarija_5nf",
                table: "contratacion_tipo",
                column: "tipo_contratacion_id");

            migrationBuilder.CreateIndex(
                name: "IX_correo_email",
                schema: "reportes_tarija_5nf",
                table: "correo",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_distrito_nombre",
                schema: "reportes_tarija_5nf",
                table: "distrito",
                column: "nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_distrito_barrio_barrio_id",
                schema: "reportes_tarija_5nf",
                table: "distrito_barrio",
                column: "barrio_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_estado_reporte_nombre",
                schema: "reportes_tarija_5nf",
                table: "estado_reporte",
                column: "nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_cronograma_fechas",
                schema: "reportes_tarija_5nf",
                table: "hito_cronograma",
                columns: new[] { "fecha_inicio", "fecha_fin" });

            migrationBuilder.CreateIndex(
                name: "IX_partida_codigo_partida",
                schema: "reportes_tarija_5nf",
                table: "partida",
                column: "codigo_partida",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_persona_ci",
                schema: "reportes_tarija_5nf",
                table: "persona",
                column: "ci",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_persona_correo_correo_id",
                schema: "reportes_tarija_5nf",
                table: "persona_correo",
                column: "correo_id");

            migrationBuilder.CreateIndex(
                name: "IX_persona_direccion_direccion_id",
                schema: "reportes_tarija_5nf",
                table: "persona_direccion",
                column: "direccion_id");

            migrationBuilder.CreateIndex(
                name: "IX_persona_telefono_telefono_id",
                schema: "reportes_tarija_5nf",
                table: "persona_telefono",
                column: "telefono_id");

            migrationBuilder.CreateIndex(
                name: "IX_persona_usuario_usuario_id",
                schema: "reportes_tarija_5nf",
                table: "persona_usuario",
                column: "usuario_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_poa_gestion",
                schema: "reportes_tarija_5nf",
                table: "poa",
                column: "gestion",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_poa_partida_partida_id",
                schema: "reportes_tarija_5nf",
                table: "poa_partida",
                column: "partida_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_proyecto_codigo_proyecto",
                schema: "reportes_tarija_5nf",
                table: "proyecto",
                column: "codigo_proyecto",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_proyecto_contratacion_solicitud_id",
                schema: "reportes_tarija_5nf",
                table: "proyecto_contratacion",
                column: "solicitud_id");

            migrationBuilder.CreateIndex(
                name: "IX_proyecto_cronograma_hito_hito_id",
                schema: "reportes_tarija_5nf",
                table: "proyecto_cronograma_hito",
                column: "hito_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_proyecto_cronograma_hito_usuario_responsable_id",
                schema: "reportes_tarija_5nf",
                table: "proyecto_cronograma_hito",
                column: "usuario_responsable_id");

            migrationBuilder.CreateIndex(
                name: "IX_proyecto_partida_presupuesto_partida_id",
                schema: "reportes_tarija_5nf",
                table: "proyecto_partida_presupuesto",
                column: "partida_id");

            migrationBuilder.CreateIndex(
                name: "IX_proyecto_reporte_reporte_id",
                schema: "reportes_tarija_5nf",
                table: "proyecto_reporte",
                column: "reporte_id");

            migrationBuilder.CreateIndex(
                name: "idx_reporte_coordenadas",
                schema: "reportes_tarija_5nf",
                table: "reporte",
                columns: new[] { "latitud", "longitud" });

            migrationBuilder.CreateIndex(
                name: "IX_reporte_categoria_categoria_id",
                schema: "reportes_tarija_5nf",
                table: "reporte_categoria",
                column: "categoria_id");

            migrationBuilder.CreateIndex(
                name: "IX_reporte_evidencia_evidencia_id",
                schema: "reportes_tarija_5nf",
                table: "reporte_evidencia",
                column: "evidencia_id");

            migrationBuilder.CreateIndex(
                name: "idx_reporte_historial_fecha",
                schema: "reportes_tarija_5nf",
                table: "reporte_historial_estado",
                columns: new[] { "reporte_id", "fecha_cambio" });

            migrationBuilder.CreateIndex(
                name: "IX_reporte_historial_estado_estado_reporte_id",
                schema: "reportes_tarija_5nf",
                table: "reporte_historial_estado",
                column: "estado_reporte_id");

            migrationBuilder.CreateIndex(
                name: "IX_reporte_historial_estado_usuario_responsable_id",
                schema: "reportes_tarija_5nf",
                table: "reporte_historial_estado",
                column: "usuario_responsable_id");

            migrationBuilder.CreateIndex(
                name: "IX_reporte_ubicacion_barrio_barrio_id",
                schema: "reportes_tarija_5nf",
                table: "reporte_ubicacion_barrio",
                column: "barrio_id");

            migrationBuilder.CreateIndex(
                name: "IX_reporte_ubicacion_barrio_reporte_id",
                schema: "reportes_tarija_5nf",
                table: "reporte_ubicacion_barrio",
                column: "reporte_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_reporte_ubicacion_barrio_usuario_autor_id",
                schema: "reportes_tarija_5nf",
                table: "reporte_ubicacion_barrio",
                column: "usuario_autor_id");

            migrationBuilder.CreateIndex(
                name: "IX_rol_nombre",
                schema: "reportes_tarija_5nf",
                table: "rol",
                column: "nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_solicitud_contratacion_codigo_tramite",
                schema: "reportes_tarija_5nf",
                table: "solicitud_contratacion",
                column: "codigo_tramite",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_telefono_numero",
                schema: "reportes_tarija_5nf",
                table: "telefono",
                column: "numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tipo_contratacion_nombre",
                schema: "reportes_tarija_5nf",
                table: "tipo_contratacion",
                column: "nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_usuario_username",
                schema: "reportes_tarija_5nf",
                table: "usuario",
                column: "username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_membresia_barrio_estado",
                schema: "reportes_tarija_5nf",
                table: "usuario_barrio_membresia",
                columns: new[] { "barrio_id", "estado_aprobacion" });

            migrationBuilder.CreateIndex(
                name: "IX_usuario_barrio_membresia_aprobado_por_usuario_id",
                schema: "reportes_tarija_5nf",
                table: "usuario_barrio_membresia",
                column: "aprobado_por_usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_usuario_rol_rol_id",
                schema: "reportes_tarija_5nf",
                table: "usuario_rol",
                column: "rol_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "barrio_codigo_presidente",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "contratacion_tipo",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "distrito_barrio",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "persona_correo",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "persona_direccion",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "persona_telefono",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "persona_usuario",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "poa_partida",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "proyecto_contratacion",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "proyecto_cronograma_hito",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "proyecto_partida_presupuesto",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "proyecto_reporte",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "reporte_categoria",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "reporte_evidencia",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "reporte_historial_estado",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "reporte_ubicacion_barrio",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "usuario_barrio_membresia",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "usuario_rol",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "codigo_presidente",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "tipo_contratacion",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "distrito",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "correo",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "direccion",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "telefono",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "persona",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "poa",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "solicitud_contratacion",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "hito_cronograma",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "partida",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "proyecto",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "categoria_reporte",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "evidencia",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "estado_reporte",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "reporte",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "barrio",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "rol",
                schema: "reportes_tarija_5nf");

            migrationBuilder.DropTable(
                name: "usuario",
                schema: "reportes_tarija_5nf");

            migrationBuilder.CreateTable(
                name: "Prueba",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prueba", x => x.Id);
                });
        }
    }
}
