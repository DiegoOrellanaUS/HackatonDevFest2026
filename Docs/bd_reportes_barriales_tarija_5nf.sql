-- ============================================================================
-- SCRIPT SQL (POSTGRESQL) - MODELO RELACIONAL EN QUINTA FORMA NORMAL (5NF / PJNF)
-- PROYECTO: SISTEMA DE REPORTES BARRIALES Y GESTIÓN POA - TARIJA
-- ARQUITECTURA: 19 TABLAS ENTIDAD (ATRIBUTOS PROPIOS) + 18 TABLAS RELACIÓN
-- ============================================================================

-- Opcional: crear esquema dedicado
CREATE SCHEMA IF NOT EXISTS reportes_tarija_5nf;
SET search_path TO reportes_tarija_5nf, public;

-- ============================================================================
-- 1. TABLAS ENTIDAD (SOLO ATRIBUTOS INTRÍNSECOS / PROPIOS)
-- ============================================================================

CREATE TABLE persona (
    persona_id SERIAL PRIMARY KEY,
    ci VARCHAR(20) NOT NULL UNIQUE,
    nombres VARCHAR(100) NOT NULL,
    apellidos VARCHAR(100) NOT NULL,
    fecha_nacimiento DATE
);

CREATE TABLE telefono (
    telefono_id SERIAL PRIMARY KEY,
    codigo_pais VARCHAR(10) NOT NULL DEFAULT '+591',
    numero VARCHAR(25) NOT NULL UNIQUE
);

CREATE TABLE correo (
    correo_id SERIAL PRIMARY KEY,
    email VARCHAR(150) NOT NULL UNIQUE
);

CREATE TABLE direccion (
    direccion_id SERIAL PRIMARY KEY,
    calle_avenida VARCHAR(150) NOT NULL,
    numero_puerta VARCHAR(20),
    referencia VARCHAR(255)
);

CREATE TABLE usuario (
    usuario_id SERIAL PRIMARY KEY,
    username VARCHAR(60) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    activo BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE rol (
    rol_id SERIAL PRIMARY KEY,
    nombre VARCHAR(60) NOT NULL UNIQUE
);

CREATE TABLE distrito (
    distrito_id SERIAL PRIMARY KEY,
    nombre VARCHAR(80) NOT NULL UNIQUE
);

CREATE TABLE barrio (
    barrio_id SERIAL PRIMARY KEY,
    nombre VARCHAR(120) NOT NULL,
    poligono_geojson TEXT
);

CREATE TABLE codigo_presidente (
    codigo_id SERIAL PRIMARY KEY,
    codigo_unico VARCHAR(50) NOT NULL UNIQUE,
    usado BOOLEAN NOT NULL DEFAULT FALSE,
    fecha_expiracion TIMESTAMP NOT NULL
);

CREATE TABLE codigo_acceso (
    codigo_acceso_id SERIAL PRIMARY KEY,
    codigo_unico VARCHAR(50) NOT NULL UNIQUE,
    rol_id INTEGER NOT NULL REFERENCES rol(rol_id) ON DELETE RESTRICT,
    usado BOOLEAN NOT NULL DEFAULT FALSE,
    fecha_expiracion TIMESTAMP NOT NULL,
    usuario_id INTEGER REFERENCES usuario(usuario_id) ON DELETE SET NULL
);

CREATE TABLE categoria_reporte (
    categoria_id SERIAL PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE estado_reporte (
    estado_reporte_id SERIAL PRIMARY KEY,
    nombre VARCHAR(60) NOT NULL UNIQUE,
    color_hex VARCHAR(7) NOT NULL CHECK (color_hex ~ '^#[0-9A-Fa-f]{6}$')
);

CREATE TABLE reporte (
    reporte_id SERIAL PRIMARY KEY,
    titulo VARCHAR(180) NOT NULL,
    descripcion TEXT NOT NULL,
    latitud DECIMAL(10, 7) NOT NULL,
    longitud DECIMAL(10, 7) NOT NULL,
    fecha_creacion TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE evidencia (
    evidencia_id SERIAL PRIMARY KEY,
    archivo_url TEXT NOT NULL,
    tipo_mime VARCHAR(50) NOT NULL
);

CREATE TABLE poa (
    poa_id SERIAL PRIMARY KEY,
    gestion INTEGER NOT NULL UNIQUE CHECK (gestion >= 2020),
    denominacion VARCHAR(200) NOT NULL
);

CREATE TABLE partida (
    partida_id SERIAL PRIMARY KEY,
    codigo_partida VARCHAR(50) NOT NULL UNIQUE,
    nombre_partida VARCHAR(180) NOT NULL,
    monto_techo DECIMAL(14, 2) NOT NULL CHECK (monto_techo >= 0)
);

CREATE TABLE tipo_contratacion (
    tipo_contratacion_id SERIAL PRIMARY KEY,
    nombre VARCHAR(120) NOT NULL UNIQUE,
    monto_minimo DECIMAL(14, 2) NOT NULL CHECK (monto_minimo >= 0),
    monto_maximo DECIMAL(14, 2) NOT NULL,
    plazo_dias INTEGER NOT NULL CHECK (plazo_dias > 0),
    CHECK (monto_maximo >= monto_minimo)
);

CREATE TABLE solicitud_contratacion (
    solicitud_id SERIAL PRIMARY KEY,
    codigo_tramite VARCHAR(60) NOT NULL UNIQUE,
    fecha_inicio DATE NOT NULL DEFAULT CURRENT_DATE,
    estado VARCHAR(50) NOT NULL DEFAULT 'INICIADA'
);

CREATE TABLE proyecto (
    proyecto_id SERIAL PRIMARY KEY,
    codigo_proyecto VARCHAR(60) NOT NULL UNIQUE,
    nombre VARCHAR(200) NOT NULL,
    estado VARCHAR(50) NOT NULL DEFAULT 'EN_FORMULACION',
    fecha_aprobacion DATE
);

CREATE TABLE hito_cronograma (
    hito_id SERIAL PRIMARY KEY,
    titulo_actividad VARCHAR(200) NOT NULL,
    fecha_inicio DATE NOT NULL,
    fecha_fin DATE NOT NULL,
    porcentaje_avance INTEGER NOT NULL DEFAULT 0 CHECK (porcentaje_avance BETWEEN 0 AND 100),
    CHECK (fecha_fin >= fecha_inicio)
);

-- ============================================================================
-- 2. TABLAS RELACIÓN (ASOCIATIVAS / PUENTE PARA CONSULTAS E INTEGRIDAD 5NF)
-- ============================================================================

CREATE TABLE persona_telefono (
    persona_id INTEGER NOT NULL REFERENCES persona(persona_id) ON DELETE CASCADE,
    telefono_id INTEGER NOT NULL REFERENCES telefono(telefono_id) ON DELETE CASCADE,
    es_principal BOOLEAN NOT NULL DEFAULT FALSE,
    PRIMARY KEY (persona_id, telefono_id)
);

CREATE TABLE persona_correo (
    persona_id INTEGER NOT NULL REFERENCES persona(persona_id) ON DELETE CASCADE,
    correo_id INTEGER NOT NULL REFERENCES correo(correo_id) ON DELETE CASCADE,
    es_principal BOOLEAN NOT NULL DEFAULT FALSE,
    PRIMARY KEY (persona_id, correo_id)
);

CREATE TABLE persona_direccion (
    persona_id INTEGER NOT NULL REFERENCES persona(persona_id) ON DELETE CASCADE,
    direccion_id INTEGER NOT NULL REFERENCES direccion(direccion_id) ON DELETE CASCADE,
    PRIMARY KEY (persona_id, direccion_id)
);

CREATE TABLE persona_usuario (
    persona_id INTEGER NOT NULL REFERENCES persona(persona_id) ON DELETE CASCADE,
    usuario_id INTEGER NOT NULL REFERENCES usuario(usuario_id) ON DELETE CASCADE,
    PRIMARY KEY (persona_id, usuario_id),
    UNIQUE (usuario_id)
);

CREATE TABLE usuario_rol (
    usuario_id INTEGER NOT NULL REFERENCES usuario(usuario_id) ON DELETE CASCADE,
    rol_id INTEGER NOT NULL REFERENCES rol(rol_id) ON DELETE RESTRICT,
    PRIMARY KEY (usuario_id, rol_id)
);

CREATE TABLE distrito_barrio (
    distrito_id INTEGER NOT NULL REFERENCES distrito(distrito_id) ON DELETE RESTRICT,
    barrio_id INTEGER NOT NULL REFERENCES barrio(barrio_id) ON DELETE CASCADE,
    PRIMARY KEY (distrito_id, barrio_id),
    UNIQUE (barrio_id)
);

CREATE TABLE barrio_codigo_presidente (
    barrio_id INTEGER NOT NULL REFERENCES barrio(barrio_id) ON DELETE CASCADE,
    codigo_id INTEGER NOT NULL REFERENCES codigo_presidente(codigo_id) ON DELETE CASCADE,
    usuario_presidente_id INTEGER REFERENCES usuario(usuario_id) ON DELETE SET NULL,
    PRIMARY KEY (barrio_id, codigo_id),
    UNIQUE (codigo_id)
);

CREATE TABLE usuario_barrio_membresia (
    usuario_id INTEGER NOT NULL REFERENCES usuario(usuario_id) ON DELETE CASCADE,
    barrio_id INTEGER NOT NULL REFERENCES barrio(barrio_id) ON DELETE CASCADE,
    estado_aprobacion VARCHAR(30) NOT NULL DEFAULT 'PENDIENTE'
        CHECK (estado_aprobacion IN ('PENDIENTE', 'APROBADO', 'RECHAZADO')),
    aprobado_por_usuario_id INTEGER REFERENCES usuario(usuario_id) ON DELETE SET NULL,
    fecha_aprobacion TIMESTAMP,
    PRIMARY KEY (usuario_id, barrio_id)
);

CREATE TABLE reporte_ubicacion_barrio (
    reporte_id INTEGER NOT NULL REFERENCES reporte(reporte_id) ON DELETE CASCADE,
    barrio_id INTEGER NOT NULL REFERENCES barrio(barrio_id) ON DELETE RESTRICT,
    usuario_autor_id INTEGER NOT NULL REFERENCES usuario(usuario_id) ON DELETE RESTRICT,
    PRIMARY KEY (reporte_id, barrio_id),
    UNIQUE (reporte_id)
);

CREATE TABLE reporte_categoria (
    reporte_id INTEGER NOT NULL REFERENCES reporte(reporte_id) ON DELETE CASCADE,
    categoria_id INTEGER NOT NULL REFERENCES categoria_reporte(categoria_id) ON DELETE RESTRICT,
    PRIMARY KEY (reporte_id, categoria_id)
);

CREATE TABLE reporte_historial_estado (
    reporte_id INTEGER NOT NULL REFERENCES reporte(reporte_id) ON DELETE CASCADE,
    estado_reporte_id INTEGER NOT NULL REFERENCES estado_reporte(estado_reporte_id) ON DELETE RESTRICT,
    fecha_cambio TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    usuario_responsable_id INTEGER NOT NULL REFERENCES usuario(usuario_id) ON DELETE RESTRICT,
    PRIMARY KEY (reporte_id, estado_reporte_id, fecha_cambio)
);

-- Ofertas de vecinos para reparar reportes; el CV se guarda fuera del directorio público.
CREATE TABLE licitacion (
    licitacion_id SERIAL PRIMARY KEY,
    reporte_id INTEGER NOT NULL REFERENCES reporte(reporte_id) ON DELETE CASCADE,
    usuario_id INTEGER NOT NULL REFERENCES usuario(usuario_id) ON DELETE RESTRICT,
    presupuesto NUMERIC(14,2) NOT NULL CHECK (presupuesto > 0),
    cv_archivo VARCHAR(200) NOT NULL,
    estado VARCHAR(20) NOT NULL DEFAULT 'PENDIENTE' CHECK (estado IN ('PENDIENTE', 'APROBADA', 'RECHAZADA', 'COMPLETADA')),
    fecha_creacion TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    fecha_decision TIMESTAMP WITHOUT TIME ZONE,
    UNIQUE (reporte_id, usuario_id)
);
CREATE UNIQUE INDEX ux_licitacion_reporte_aprobada ON licitacion (reporte_id) WHERE estado = 'APROBADA';

CREATE TABLE reporte_evidencia (
    reporte_id INTEGER NOT NULL REFERENCES reporte(reporte_id) ON DELETE CASCADE,
    evidencia_id INTEGER NOT NULL REFERENCES evidencia(evidencia_id) ON DELETE CASCADE,
    PRIMARY KEY (reporte_id, evidencia_id)
);

CREATE TABLE poa_partida (
    poa_id INTEGER NOT NULL REFERENCES poa(poa_id) ON DELETE CASCADE,
    partida_id INTEGER NOT NULL REFERENCES partida(partida_id) ON DELETE RESTRICT,
    PRIMARY KEY (poa_id, partida_id),
    UNIQUE (partida_id)
);

CREATE TABLE contratacion_tipo (
    solicitud_id INTEGER NOT NULL REFERENCES solicitud_contratacion(solicitud_id) ON DELETE CASCADE,
    tipo_contratacion_id INTEGER NOT NULL REFERENCES tipo_contratacion(tipo_contratacion_id) ON DELETE RESTRICT,
    PRIMARY KEY (solicitud_id, tipo_contratacion_id),
    UNIQUE (solicitud_id)
);

CREATE TABLE proyecto_reporte (
    proyecto_id INTEGER NOT NULL REFERENCES proyecto(proyecto_id) ON DELETE CASCADE,
    reporte_id INTEGER NOT NULL REFERENCES reporte(reporte_id) ON DELETE RESTRICT,
    PRIMARY KEY (proyecto_id, reporte_id)
);

CREATE TABLE proyecto_partida_presupuesto (
    proyecto_id INTEGER NOT NULL REFERENCES proyecto(proyecto_id) ON DELETE CASCADE,
    partida_id INTEGER NOT NULL REFERENCES partida(partida_id) ON DELETE RESTRICT,
    monto_asignado_bs DECIMAL(14, 2) NOT NULL CHECK (monto_asignado_bs > 0),
    PRIMARY KEY (proyecto_id, partida_id)
);

CREATE TABLE proyecto_contratacion (
    proyecto_id INTEGER NOT NULL REFERENCES proyecto(proyecto_id) ON DELETE CASCADE,
    solicitud_id INTEGER NOT NULL REFERENCES solicitud_contratacion(solicitud_id) ON DELETE RESTRICT,
    PRIMARY KEY (proyecto_id, solicitud_id)
);

CREATE TABLE proyecto_cronograma_hito (
    proyecto_id INTEGER NOT NULL REFERENCES proyecto(proyecto_id) ON DELETE CASCADE,
    hito_id INTEGER NOT NULL REFERENCES hito_cronograma(hito_id) ON DELETE CASCADE,
    usuario_responsable_id INTEGER NOT NULL REFERENCES usuario(usuario_id) ON DELETE RESTRICT,
    PRIMARY KEY (proyecto_id, hito_id),
    UNIQUE (hito_id)
);

-- ============================================================================
-- 3. ÍNDICES DE RENDIMIENTO PARA CONSULTAS DE MAPA, BARRIOS Y POA
-- ============================================================================

CREATE INDEX idx_reporte_coordenadas ON reporte (latitud, longitud);
CREATE INDEX idx_reporte_historial_fecha ON reporte_historial_estado (reporte_id, fecha_cambio DESC);
CREATE INDEX idx_membresia_barrio_estado ON usuario_barrio_membresia (barrio_id, estado_aprobacion);
CREATE INDEX idx_cronograma_fechas ON hito_cronograma (fecha_inicio, fecha_fin);

-- ============================================================================
-- 4. DATOS SEMILLA INICIALES (CATÁLOGOS BASE PARA TARIJA)
-- ============================================================================

INSERT INTO rol (nombre) VALUES
    ('ADMINISTRADOR'),
    ('PRESIDENTE_BARRIO'),
    ('VECINO'),
    ('TECNICO_ALCALDIA'),
    ('PLANIFICADOR_POA'),
    ('ADQUISICIONES_ALCALDIA'),
    ('JEFE_PROYECTO'),
    ('AUTORIDAD_MUNICIPAL');

INSERT INTO estado_reporte (nombre, color_hex) VALUES
    ('PENDIENTE', '#EF4444'),          -- Rojo
    ('AVALADO_BARRIO', '#F97316'),     -- Naranja
    ('EN_REVISION_POA', '#EAB308'),    -- Amarillo
    ('PROYECTO_APROBADO', '#3B82F6'),  -- Azul
    ('RESUELTO', '#22C55E'),           -- Verde
    ('RECHAZADO', '#9F1239'),
    ('VERIFICADO_ALCALDIA', '#0F766E');

INSERT INTO categoria_reporte (nombre) VALUES
    ('Bacheo y Vialidad'),
    ('Alumbrado Público'),
    ('Agua Potable y Alcantarillado'),
    ('Áreas Verdes y Parques'),
    ('Recojo de Basura y Limpieza'),
    ('Seguridad Ciudadana');

-- Zona piloto sin polígono oficial: se permite ubicar reportes hasta cargar límites validados.
INSERT INTO distrito (nombre) VALUES ('Distrito urbano de Tarija');
INSERT INTO barrio (nombre, poligono_geojson) VALUES ('Área piloto de Tarija', NULL);
INSERT INTO distrito_barrio (distrito_id, barrio_id)
SELECT d.distrito_id, b.barrio_id
FROM distrito d CROSS JOIN barrio b
WHERE d.nombre = 'Distrito urbano de Tarija'
  AND b.nombre = 'Área piloto de Tarija';

-- Invitación inicial de un solo uso para registrar al primer presidente de la zona piloto.
INSERT INTO codigo_presidente (codigo_id, codigo_unico, usado, fecha_expiracion)
VALUES (1, 'admin', FALSE, '2099-12-31 23:59:59');
INSERT INTO barrio_codigo_presidente (barrio_id, codigo_id, usuario_presidente_id)
VALUES (1, 1, NULL);
SELECT setval(pg_get_serial_sequence('codigo_presidente', 'codigo_id'), 2, FALSE);

-- Código inicial de un solo uso para la primera cuenta técnica de Alcaldía.
INSERT INTO codigo_acceso (codigo_acceso_id, codigo_unico, rol_id, usado, fecha_expiracion, usuario_id)
VALUES (1, 'alcaldia', (SELECT rol_id FROM rol WHERE nombre = 'TECNICO_ALCALDIA'), FALSE, '2099-12-31 23:59:59', NULL);
SELECT setval(pg_get_serial_sequence('codigo_acceso', 'codigo_acceso_id'), 2, FALSE);
