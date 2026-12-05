CREATE DATABASE ControlProduccionDB;
GO

USE ControlProduccionDB;
GO

-- ==========================================================
-- 1. TABLAS DE CATÁLOGOS, SEGURIDAD Y ASIGNACIONES
-- ==========================================================

CREATE TABLE roles (
    id_rol INT IDENTITY(1,1) PRIMARY KEY,
    nombre_rol VARCHAR(30) NOT NULL UNIQUE,
    descripcion VARCHAR(150) NULL
);

INSERT INTO roles (nombre_rol, descripcion) VALUES
('Operador', 'Captura producción horaria en su celda asignada'),
('Lider', 'Supervisa celdas, registra paros y cubre líneas prestadas'),
('Supervisor', 'Gestiona turnos, estándares y valida reportes'),
('Gerente', 'Acceso global de consulta y métricas ejecutivas de planta'),
('Admin', 'Administración total de usuarios, líneas y configuración');

CREATE TABLE usuarios (
    id_usuario INT IDENTITY(1,1) PRIMARY KEY,
    id_rol INT NOT NULL FOREIGN KEY REFERENCES roles(id_rol),
    nombre VARCHAR(100) NOT NULL,
    numero_empleado VARCHAR(20) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    fecha_creacion DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE lineas_produccion (
    id_linea INT IDENTITY(1,1) PRIMARY KEY,
    nombre_linea VARCHAR(100) NOT NULL UNIQUE,
    meta_estandar_hora INT NOT NULL CHECK (meta_estandar_hora > 0),
    activa BIT NOT NULL DEFAULT 1,
    ultima_actualizacion_meta DATETIME NOT NULL DEFAULT GETDATE()
);

-- Soporta asignaciones fijas (es_prestamo = 0) y líderes prestados con fecha de vencimiento (es_prestamo = 1)
CREATE TABLE usuarios_linea_produccion (
    id_asignacion INT IDENTITY(1,1) PRIMARY KEY,
    id_usuario INT NOT NULL FOREIGN KEY REFERENCES usuarios(id_usuario),
    id_linea INT NOT NULL FOREIGN KEY REFERENCES lineas_produccion(id_linea),
    es_prestamo BIT NOT NULL DEFAULT 0,
    fecha_inicio DATETIME NOT NULL DEFAULT GETDATE(),
    fecha_fin DATETIME NULL,
    activo BIT NOT NULL DEFAULT 1
);

CREATE TABLE celdas (
    id_celda INT IDENTITY(1,1) PRIMARY KEY,
    id_linea INT NOT NULL FOREIGN KEY REFERENCES lineas_produccion(id_linea),
    nombre_celda VARCHAR(100) NOT NULL,
    activa BIT NOT NULL DEFAULT 1
);

-- ==========================================================
-- 2. TABLAS OPERATIVAS (HORA POR HORA Y TIEMPOS MUERTOS)
-- ==========================================================

CREATE TABLE registros_hora (
    id_registro INT IDENTITY(1,1) PRIMARY KEY,
    id_celda INT NOT NULL FOREIGN KEY REFERENCES celdas(id_celda),
    id_usuario INT NOT NULL FOREIGN KEY REFERENCES usuarios(id_usuario),
    fecha DATE NOT NULL,
    turno VARCHAR(20) NOT NULL,
    bloque_horario VARCHAR(20) NOT NULL, -- Ej: '07:00 - 08:00'
    cantidad_esperada INT NOT NULL,      -- Congela el estándar vigente en esa hora
    minutos_tiempo_muerto INT NOT NULL DEFAULT 0 CHECK (minutos_tiempo_muerto BETWEEN 0 AND 60),
    meta_ajustada DECIMAL(10,2) NOT NULL,
    cantidad_real INT NOT NULL CHECK (cantidad_real >= 0),
    piezas_calidad INT NOT NULL DEFAULT 0 CHECK (piezas_calidad >= 0),
    porcentaje_eficiencia DECIMAL(5,2) NOT NULL,
    seguridad_ok BIT NOT NULL DEFAULT 1, -- 1 = Palomita (✓), 0 = Tacha (✗)
    calidad_ok BIT NOT NULL DEFAULT 1,   -- 1 = Palomita (✓), 0 = Tacha (✗)
    observaciones_sq VARCHAR(250) NULL,
    fecha_registro DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT UQ_Celda_Fecha_Turno_Hora UNIQUE (id_celda, fecha, turno, bloque_horario)
);

CREATE TABLE detalle_tiempos_muertos (
    id_paro INT IDENTITY(1,1) PRIMARY KEY,
    id_registro INT NOT NULL FOREIGN KEY REFERENCES registros_hora(id_registro) ON DELETE CASCADE,
    id_usuario INT NOT NULL FOREIGN KEY REFERENCES usuarios(id_usuario),
    motivo VARCHAR(100) NOT NULL,
    minutos INT NOT NULL CHECK (minutos BETWEEN 1 AND 60),
    fecha_registro DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- ==========================================================
-- 3. PROCEDIMIENTOS ALMACENADOS (LÓGICA DE NEGOCIO)
-- ==========================================================

-- SP 1: Actualizar el estándar de una línea (solo aplica a registros futuros)
CREATE PROCEDURE sp_ActualizarEstandarLinea
    @id_linea INT,
    @nueva_meta_hora INT,
    @id_usuario INT
AS
BEGIN
    SET NOCOUNT ON;
    
    IF NOT EXISTS (
        SELECT 1 FROM usuarios u 
        INNER JOIN roles r ON u.id_rol = r.id_rol 
        WHERE u.id_usuario = @id_usuario 
          AND r.nombre_rol IN ('Supervisor', 'Gerente', 'Admin') 
          AND u.activo = 1
    )
    BEGIN
        THROW 50001, 'Solo Supervisores, Gerentes o Administradores pueden cambiar el estándar de la línea.', 1;
    END

    UPDATE lineas_produccion
    SET meta_estandar_hora = @nueva_meta_hora,
        ultima_actualizacion_meta = GETDATE()
    WHERE id_linea = @id_linea;
END;
GO

-- SP 2: Asignar líder prestado a otra línea con fecha de vencimiento
CREATE PROCEDURE sp_AsignarLiderPrestado
    @id_usuario INT,
    @id_linea INT,
    @fecha_fin DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO usuarios_linea_produccion (id_usuario, id_linea, es_prestamo, fecha_inicio, fecha_fin, activo)
    VALUES (@id_usuario, @id_linea, 1, GETDATE(), @fecha_fin, 1);
END;
GO

-- SP 3: Guardar o actualizar registro hora por hora (UPSERT con cálculo de eficiencia y piezas de calidad)
CREATE PROCEDURE sp_GuardarRegistroHora
    @id_celda INT,
    @id_usuario INT,
    @fecha DATE,
    @turno VARCHAR(20),
    @bloque_horario VARCHAR(20),
    @cantidad_real INT,
    @piezas_calidad INT = 0,
    @minutos_tiempo_muerto INT = 0,
    @seguridad_ok BIT = 1,
    @calidad_ok BIT = 1,
    @observaciones_sq VARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @id_linea INT, @meta_estandar INT, @rol_usuario VARCHAR(30);
    DECLARE @meta_ajustada DECIMAL(10,2), @porcentaje DECIMAL(5,2);

    -- Obtener línea y estándar vigente
    SELECT @id_linea = l.id_linea, @meta_estandar = l.meta_estandar_hora
    FROM celdas c
    INNER JOIN lineas_produccion l ON c.id_linea = l.id_linea
    WHERE c.id_celda = @id_celda;

    -- Obtener rol del usuario
    SELECT @rol_usuario = r.nombre_rol
    FROM usuarios u
    INNER JOIN roles r ON u.id_rol = r.id_rol
    WHERE u.id_usuario = @id_usuario AND u.activo = 1;

    -- Validar acceso (Titular, Préstamo vigente o Rol Administrativo/Supervisión)
    IF @rol_usuario NOT IN ('Supervisor', 'Gerente', 'Admin')
    BEGIN
        IF NOT EXISTS (
            SELECT 1 FROM usuarios_linea_produccion
            WHERE id_usuario = @id_usuario 
              AND id_linea = @id_linea 
              AND activo = 1
              AND (fecha_fin IS NULL OR fecha_fin >= GETDATE())
        )
        BEGIN
            THROW 50002, 'El usuario no tiene asignación titular ni préstamo vigente en esta línea.', 1;
        END
    END

    -- Calcular meta ajustada y porcentaje de eficiencia
    SET @meta_ajustada = @meta_estandar * ((60.0 - @minutos_tiempo_muerto) / 60.0);
    
    IF @meta_ajustada > 0
        SET @porcentaje = ((@cantidad_real + @piezas_calidad) / @meta_ajustada) * 100.0;
    ELSE
        SET @porcentaje = 100.0;

    -- Insertar o actualizar bloque horario
    IF EXISTS (
        SELECT 1 FROM registros_hora 
        WHERE id_celda = @id_celda AND fecha = @fecha AND turno = @turno AND bloque_horario = @bloque_horario
    )
    BEGIN
        UPDATE registros_hora
        SET id_usuario = @id_usuario,
            minutos_tiempo_muerto = @minutos_tiempo_muerto,
            meta_ajustada = cantidad_esperada * ((60.0 - @minutos_tiempo_muerto) / 60.0),
            cantidad_real = @cantidad_real,
            piezas_calidad = @piezas_calidad,
            porcentaje_eficiencia = CASE 
                WHEN (cantidad_esperada * ((60.0 - @minutos_tiempo_muerto) / 60.0)) > 0 
                THEN ((@cantidad_real + @piezas_calidad) / (cantidad_esperada * ((60.0 - @minutos_tiempo_muerto) / 60.0))) * 100.0 
                ELSE 100.0 END,
            seguridad_ok = @seguridad_ok,
            calidad_ok = @calidad_ok,
            observaciones_sq = @observaciones_sq,
            fecha_registro = GETDATE()
        WHERE id_celda = @id_celda AND fecha = @fecha AND turno = @turno AND bloque_horario = @bloque_horario;
    END
    ELSE
    BEGIN
        INSERT INTO registros_hora (
            id_celda, id_usuario, fecha, turno, bloque_horario, 
            cantidad_esperada, minutos_tiempo_muerto, meta_ajustada, 
            cantidad_real, piezas_calidad, porcentaje_eficiencia, seguridad_ok, calidad_ok, observaciones_sq
        )
        VALUES (
            @id_celda, @id_usuario, @fecha, @turno, @bloque_horario,
            @meta_estandar, @minutos_tiempo_muerto, @meta_ajustada,
            @cantidad_real, @piezas_calidad, @porcentaje, @seguridad_ok, @calidad_ok, @observaciones_sq
        );
    END
END;
GO

-- SP 4: Registrar motivo de tiempo muerto y recalcular la hora automáticamente
CREATE PROCEDURE sp_RegistrarParoYRecalcular
    @id_registro INT,
    @id_usuario INT,
    @motivo VARCHAR(100),
    @minutos INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @total_minutos INT;

    BEGIN TRANSACTION;
    BEGIN TRY
        INSERT INTO detalle_tiempos_muertos (id_registro, id_usuario, motivo, minutos)
        VALUES (@id_registro, @id_usuario, @motivo, @minutos);

        SELECT @total_minutos = SUM(minutos) 
        FROM detalle_tiempos_muertos 
        WHERE id_registro = @id_registro;

        IF @total_minutos > 60
        BEGIN
            THROW 50003, 'La suma de tiempos muertos en una hora no puede exceder 60 minutos.', 1;
        END

        UPDATE registros_hora
        SET minutos_tiempo_muerto = @total_minutos,
            meta_ajustada = cantidad_esperada * ((60.0 - @total_minutos) / 60.0),
            porcentaje_eficiencia = CASE 
                WHEN (cantidad_esperada * ((60.0 - @total_minutos) / 60.0)) > 0 
                THEN ((cantidad_real + piezas_calidad) / (cantidad_esperada * ((60.0 - @total_minutos) / 60.0))) * 100.0 
                ELSE 100.0 END
        WHERE id_registro = @id_registro;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- SP 5: Consulta principal para la Tabla del Dashboard (Detalle por Celda + Consolidado por Línea)
CREATE PROCEDURE sp_ObtenerTablaDashboard
    @id_linea INT,
    @fecha DATE,
    @turno VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    -- ResultSet 1: Detalle por celda hora por hora con acumulados
    SELECT 
        r.id_registro,
        c.id_celda,
        c.nombre_celda,
        r.bloque_horario,
        r.cantidad_esperada,
        r.minutos_tiempo_muerto,
        r.meta_ajustada,
        r.cantidad_real,
        r.piezas_calidad,
        SUM(r.cantidad_real) OVER (
            PARTITION BY c.id_celda, r.fecha, r.turno 
            ORDER BY r.bloque_horario
        ) AS acumulado_buenas,
        SUM(r.piezas_calidad) OVER (
            PARTITION BY c.id_celda, r.fecha, r.turno 
            ORDER BY r.bloque_horario
        ) AS acumulado_calidad,
        r.porcentaje_eficiencia,
        r.seguridad_ok,
        r.calidad_ok,
        r.observaciones_sq,
        u.nombre AS registrado_por
    FROM registros_hora r
    INNER JOIN celdas c ON r.id_celda = c.id_celda
    INNER JOIN usuarios u ON r.id_usuario = u.id_usuario
    WHERE c.id_linea = @id_linea 
      AND r.fecha = @fecha 
      AND r.turno = @turno
    ORDER BY r.bloque_horario, c.nombre_celda;

    -- ResultSet 2: Resumen consolidado de toda la Línea por cada hora
    SELECT 
        r.bloque_horario,
        SUM(r.cantidad_esperada) AS total_esperado_linea,
        SUM(r.minutos_tiempo_muerto) AS total_minutos_paro_linea,
        SUM(r.meta_ajustada) AS total_meta_ajustada_linea,
        SUM(r.cantidad_real) AS total_real_linea,
        SUM(r.piezas_calidad) AS total_calidad_linea,
        SUM(SUM(r.cantidad_real)) OVER (ORDER BY r.bloque_horario) AS acumulado_buenas_linea,
        CAST(
            CASE WHEN SUM(r.meta_ajustada) > 0 
                 THEN ((SUM(r.cantidad_real) + SUM(r.piezas_calidad)) / SUM(r.meta_ajustada)) * 100.0 
                 ELSE 100.0 END 
        AS DECIMAL(5,2)) AS porcentaje_eficiencia_linea,
        MIN(CAST(r.seguridad_ok AS INT)) AS seguridad_linea_ok,
        MIN(CAST(r.calidad_ok AS INT)) AS calidad_linea_ok
    FROM registros_hora r
    INNER JOIN celdas c ON r.id_celda = c.id_celda
    WHERE c.id_linea = @id_linea 
      AND r.fecha = @fecha 
      AND r.turno = @turno
    GROUP BY r.bloque_horario
    ORDER BY r.bloque_horario;
END;
GO