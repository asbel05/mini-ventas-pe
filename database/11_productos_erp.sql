USE MiniVentas;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'inventario.CATEGORIA', N'U') IS NULL
BEGIN
    CREATE TABLE inventario.CATEGORIA (
        categoria_id INT IDENTITY(1,1) NOT NULL,
        codigo VARCHAR(24) NOT NULL,
        nombre NVARCHAR(80) NOT NULL,
        activo BIT NOT NULL CONSTRAINT DF_CATEGORIA_activo DEFAULT (1),
        CONSTRAINT PK_CATEGORIA PRIMARY KEY (categoria_id),
        CONSTRAINT UQ_CATEGORIA_codigo UNIQUE (codigo),
        CONSTRAINT UQ_CATEGORIA_nombre UNIQUE (nombre)
    );
END
GO

IF COL_LENGTH(N'inventario.PRODUCTO', N'categoria_id') IS NULL
    ALTER TABLE inventario.PRODUCTO ADD categoria_id INT NULL;

IF COL_LENGTH(N'inventario.PRODUCTO', N'codigo_barras') IS NULL
    ALTER TABLE inventario.PRODUCTO ADD codigo_barras VARCHAR(32) NULL;

IF COL_LENGTH(N'inventario.PRODUCTO', N'marca') IS NULL
    ALTER TABLE inventario.PRODUCTO ADD marca NVARCHAR(60) NULL;

IF COL_LENGTH(N'inventario.PRODUCTO', N'unidad_medida') IS NULL
    ALTER TABLE inventario.PRODUCTO ADD unidad_medida VARCHAR(5) NOT NULL CONSTRAINT DF_PRODUCTO_unidad_medida DEFAULT ('NIU');

IF COL_LENGTH(N'inventario.PRODUCTO', N'tipo_afectacion_igv') IS NULL
    ALTER TABLE inventario.PRODUCTO ADD tipo_afectacion_igv CHAR(2) NOT NULL CONSTRAINT DF_PRODUCTO_tipo_afectacion_igv DEFAULT ('10');

IF COL_LENGTH(N'inventario.PRODUCTO', N'precio_costo') IS NULL
    ALTER TABLE inventario.PRODUCTO ADD precio_costo DECIMAL(12,2) NULL;

IF COL_LENGTH(N'inventario.PRODUCTO', N'controla_stock') IS NULL
    ALTER TABLE inventario.PRODUCTO ADD controla_stock BIT NOT NULL CONSTRAINT DF_PRODUCTO_controla_stock DEFAULT (1);
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_PRODUCTO_CATEGORIA' AND parent_object_id = OBJECT_ID(N'inventario.PRODUCTO'))
    ALTER TABLE inventario.PRODUCTO ADD CONSTRAINT FK_PRODUCTO_CATEGORIA FOREIGN KEY (categoria_id) REFERENCES inventario.CATEGORIA(categoria_id);

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_PRODUCTO_precio_costo' AND parent_object_id = OBJECT_ID(N'inventario.PRODUCTO'))
    ALTER TABLE inventario.PRODUCTO ADD CONSTRAINT CK_PRODUCTO_precio_costo CHECK (precio_costo IS NULL OR precio_costo >= 0);

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_PRODUCTO_unidad_medida' AND parent_object_id = OBJECT_ID(N'inventario.PRODUCTO'))
    ALTER TABLE inventario.PRODUCTO ADD CONSTRAINT CK_PRODUCTO_unidad_medida CHECK (unidad_medida IN ('NIU', 'ZZ', 'BX', 'KGM', 'LTR', 'MTR', 'PK'));

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_PRODUCTO_tipo_afectacion_igv' AND parent_object_id = OBJECT_ID(N'inventario.PRODUCTO'))
    ALTER TABLE inventario.PRODUCTO ADD CONSTRAINT CK_PRODUCTO_tipo_afectacion_igv CHECK (tipo_afectacion_igv IN ('10', '20', '30'));

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_PRODUCTO_servicio_sin_stock' AND parent_object_id = OBJECT_ID(N'inventario.PRODUCTO'))
    ALTER TABLE inventario.PRODUCTO ADD CONSTRAINT CK_PRODUCTO_servicio_sin_stock CHECK (unidad_medida <> 'ZZ' OR controla_stock = 0);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_PRODUCTO_codigo_barras' AND object_id = OBJECT_ID(N'inventario.PRODUCTO'))
    CREATE UNIQUE INDEX UX_PRODUCTO_codigo_barras ON inventario.PRODUCTO (codigo_barras) WHERE codigo_barras IS NOT NULL;
GO

IF OBJECT_ID(N'inventario.PRODUCTO_PRECIO_HISTORIAL', N'U') IS NULL
BEGIN
    CREATE TABLE inventario.PRODUCTO_PRECIO_HISTORIAL (
        historial_precio_id INT IDENTITY(1,1) NOT NULL,
        producto_id INT NOT NULL,
        precio_anterior DECIMAL(12,2) NOT NULL,
        precio_nuevo DECIMAL(12,2) NOT NULL,
        costo_anterior DECIMAL(12,2) NULL,
        costo_nuevo DECIMAL(12,2) NULL,
        usuario_id INT NULL,
        motivo NVARCHAR(160) NULL,
        cambiado_en DATETIME2 NOT NULL CONSTRAINT DF_PRODUCTO_PRECIO_HISTORIAL_cambiado_en DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_PRODUCTO_PRECIO_HISTORIAL PRIMARY KEY (historial_precio_id),
        CONSTRAINT FK_PRODUCTO_PRECIO_HISTORIAL_PRODUCTO FOREIGN KEY (producto_id) REFERENCES inventario.PRODUCTO(producto_id),
        CONSTRAINT FK_PRODUCTO_PRECIO_HISTORIAL_USUARIO FOREIGN KEY (usuario_id) REFERENCES seguridad.USUARIO(usuario_id)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PRODUCTO_PRECIO_HISTORIAL_producto_fecha' AND object_id = OBJECT_ID(N'inventario.PRODUCTO_PRECIO_HISTORIAL'))
    CREATE INDEX IX_PRODUCTO_PRECIO_HISTORIAL_producto_fecha ON inventario.PRODUCTO_PRECIO_HISTORIAL (producto_id, cambiado_en DESC);
GO

IF COL_LENGTH(N'ventas.PEDIDO_DETALLE', N'unidad_medida') IS NULL
    ALTER TABLE ventas.PEDIDO_DETALLE ADD unidad_medida VARCHAR(5) NOT NULL CONSTRAINT DF_PEDIDO_DETALLE_unidad_medida DEFAULT ('NIU');

IF COL_LENGTH(N'ventas.PEDIDO_DETALLE', N'tipo_afectacion_igv') IS NULL
    ALTER TABLE ventas.PEDIDO_DETALLE ADD tipo_afectacion_igv CHAR(2) NOT NULL CONSTRAINT DF_PEDIDO_DETALLE_tipo_afectacion_igv DEFAULT ('10');
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_PEDIDO_DETALLE_unidad_medida' AND parent_object_id = OBJECT_ID(N'ventas.PEDIDO_DETALLE'))
    ALTER TABLE ventas.PEDIDO_DETALLE ADD CONSTRAINT CK_PEDIDO_DETALLE_unidad_medida CHECK (unidad_medida IN ('NIU', 'ZZ', 'BX', 'KGM', 'LTR', 'MTR', 'PK'));

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_PEDIDO_DETALLE_tipo_afectacion_igv' AND parent_object_id = OBJECT_ID(N'ventas.PEDIDO_DETALLE'))
    ALTER TABLE ventas.PEDIDO_DETALLE ADD CONSTRAINT CK_PEDIDO_DETALLE_tipo_afectacion_igv CHECK (tipo_afectacion_igv IN ('10', '20', '30'));
GO

IF NOT EXISTS (SELECT 1 FROM inventario.CATEGORIA WHERE codigo = 'POLOS')
    INSERT INTO inventario.CATEGORIA (codigo, nombre, activo) VALUES ('POLOS', N'Polos', 1);

IF NOT EXISTS (SELECT 1 FROM inventario.CATEGORIA WHERE codigo = 'CAMISAS')
    INSERT INTO inventario.CATEGORIA (codigo, nombre, activo) VALUES ('CAMISAS', N'Camisas', 1);

IF NOT EXISTS (SELECT 1 FROM inventario.CATEGORIA WHERE codigo = 'PANTALONES')
    INSERT INTO inventario.CATEGORIA (codigo, nombre, activo) VALUES ('PANTALONES', N'Pantalones y Jeans', 1);

IF NOT EXISTS (SELECT 1 FROM inventario.CATEGORIA WHERE codigo = 'ABRIGOS')
    INSERT INTO inventario.CATEGORIA (codigo, nombre, activo) VALUES ('ABRIGOS', N'Poleras y Casacas', 1);

IF NOT EXISTS (SELECT 1 FROM inventario.CATEGORIA WHERE codigo = 'CALZADO')
    INSERT INTO inventario.CATEGORIA (codigo, nombre, activo) VALUES ('CALZADO', N'Calzado', 1);

IF NOT EXISTS (SELECT 1 FROM inventario.CATEGORIA WHERE codigo = 'ACCESORIOS')
    INSERT INTO inventario.CATEGORIA (codigo, nombre, activo) VALUES ('ACCESORIOS', N'Accesorios y Mochilas', 1);

IF NOT EXISTS (SELECT 1 FROM inventario.CATEGORIA WHERE codigo = 'SERVICIOS')
    INSERT INTO inventario.CATEGORIA (codigo, nombre, activo) VALUES ('SERVICIOS', N'Servicios y Entregas', 1);
GO

DECLARE @catPolos INT = (SELECT categoria_id FROM inventario.CATEGORIA WHERE codigo = 'POLOS');
DECLARE @catCamisas INT = (SELECT categoria_id FROM inventario.CATEGORIA WHERE codigo = 'CAMISAS');
DECLARE @catPantalones INT = (SELECT categoria_id FROM inventario.CATEGORIA WHERE codigo = 'PANTALONES');
DECLARE @catAbrigos INT = (SELECT categoria_id FROM inventario.CATEGORIA WHERE codigo = 'ABRIGOS');
DECLARE @catCalzado INT = (SELECT categoria_id FROM inventario.CATEGORIA WHERE codigo = 'CALZADO');
DECLARE @catAccesorios INT = (SELECT categoria_id FROM inventario.CATEGORIA WHERE codigo = 'ACCESORIOS');
DECLARE @catServicios INT = (SELECT categoria_id FROM inventario.CATEGORIA WHERE codigo = 'SERVICIOS');

UPDATE p
SET
    p.categoria_id = CASE
        WHEN p.sku LIKE 'POL-HOD-%' OR p.sku LIKE 'POL-CRW-%' OR p.sku LIKE 'CAS-%' OR p.sku LIKE 'CHQ-%' OR p.sku LIKE 'SWT-%' THEN @catAbrigos
        WHEN p.sku LIKE 'POL-%' THEN @catPolos
        WHEN p.sku LIKE 'CAM-%' THEN @catCamisas
        WHEN p.sku LIKE 'JEA-%' OR p.sku LIKE 'PAN-%' OR p.sku LIKE 'BER-%' THEN @catPantalones
        WHEN p.sku LIKE 'ZAP-%' OR p.sku LIKE 'BOT-%' OR p.sku LIKE 'MOC-CAS-%' THEN @catCalzado
        WHEN p.sku LIKE 'SRV-%' THEN @catServicios
        ELSE @catAccesorios
    END,
    p.marca = CASE
        WHEN p.marca IS NOT NULL THEN p.marca
        WHEN p.sku LIKE 'POL-HOD-%' OR p.sku LIKE 'POL-CRW-%' OR p.sku LIKE 'CAS-%' OR p.sku LIKE 'CHQ-%' OR p.sku LIKE 'SWT-%' THEN N'NORDIC WEAR'
        WHEN p.sku LIKE 'POL-%' THEN N'KUNA BASICS'
        WHEN p.sku LIKE 'CAM-%' THEN N'ATELIER LIMA'
        WHEN p.sku LIKE 'JEA-%' OR p.sku LIKE 'PAN-%' OR p.sku LIKE 'BER-%' THEN N'ANDES DENIM'
        WHEN p.sku LIKE 'ZAP-%' OR p.sku LIKE 'BOT-%' OR p.sku LIKE 'MOC-CAS-%' THEN N'URBANO FOOTWEAR'
        WHEN p.sku LIKE 'SRV-%' THEN N'MINIVENTAS'
        ELSE N'KUNA STUDIO'
    END,
    p.codigo_barras = CASE
        WHEN p.codigo_barras IS NOT NULL OR p.sku LIKE 'SRV-%' THEN p.codigo_barras
        ELSE '77510000' + RIGHT('0000' + CAST(p.producto_id AS VARCHAR(4)), 4) + CAST(((p.producto_id * 7) % 10) AS CHAR(1))
    END,
    p.unidad_medida = CASE
        WHEN p.sku = 'MED-ALG-PK3-U' THEN 'PK'
        ELSE p.unidad_medida
    END,
    p.precio_costo = COALESCE(
        p.precio_costo,
        CAST(ROUND(
            CASE
                WHEN p.sku LIKE 'ZAP-%' OR p.sku LIKE 'BOT-%' OR p.sku LIKE 'MOC-CAS-%' THEN p.precio_venta * 0.62
                WHEN p.sku LIKE 'CAS-%' OR p.sku LIKE 'CHQ-%' THEN p.precio_venta * 0.60
                WHEN p.sku LIKE 'GOR-%' OR p.sku LIKE 'MED-%' OR p.sku LIKE 'LEN-%' OR p.sku LIKE 'BIL-%' OR p.sku LIKE 'CIN-%' THEN p.precio_venta * 0.50
                ELSE p.precio_venta * 0.56
            END, 2) AS DECIMAL(12,2))
    )
FROM inventario.PRODUCTO p
WHERE p.categoria_id IS NULL
   OR p.marca IS NULL
   OR p.precio_costo IS NULL
   OR (p.codigo_barras IS NULL AND p.sku NOT LIKE 'SRV-%');

IF NOT EXISTS (SELECT 1 FROM inventario.PRODUCTO WHERE sku = 'SRV-ENV-LIMA')
    INSERT INTO inventario.PRODUCTO (sku, nombre, precio_venta, activo, categoria_id, codigo_barras, marca, unidad_medida, tipo_afectacion_igv, precio_costo, controla_stock)
    VALUES ('SRV-ENV-LIMA', N'Servicio de Delivery Express Lima', 15.00, 1, @catServicios, NULL, N'MINIVENTAS', 'ZZ', '10', 8.00, 0);

IF NOT EXISTS (SELECT 1 FROM inventario.PRODUCTO WHERE sku = 'SRV-BOR-EMP')
    INSERT INTO inventario.PRODUCTO (sku, nombre, precio_venta, activo, categoria_id, codigo_barras, marca, unidad_medida, tipo_afectacion_igv, precio_costo, controla_stock)
    VALUES ('SRV-BOR-EMP', N'Servicio de Bordado Personalizado', 12.00, 1, @catServicios, NULL, N'ATELIER LIMA', 'ZZ', '10', 4.00, 0);

IF NOT EXISTS (SELECT 1 FROM inventario.PRODUCTO WHERE sku = 'ACC-CAT-MOD')
    INSERT INTO inventario.PRODUCTO (sku, nombre, precio_venta, activo, categoria_id, codigo_barras, marca, unidad_medida, tipo_afectacion_igv, precio_costo, controla_stock)
    VALUES ('ACC-CAT-MOD', N'Libro Lookbook Moda Urbana Temporada', 25.00, 1, @catAccesorios, '7751000090014', N'EDICIONES LIMA', 'NIU', '10', 14.00, 1);
ELSE
    UPDATE inventario.PRODUCTO
    SET tipo_afectacion_igv = '10'
    WHERE sku = 'ACC-CAT-MOD' AND tipo_afectacion_igv <> '10';
GO

IF NOT EXISTS (SELECT 1 FROM inventario.PRODUCTO_PRECIO_HISTORIAL)
BEGIN
    DECLARE @adminId INT = (SELECT TOP 1 usuario_id FROM seguridad.USUARIO ORDER BY usuario_id ASC);
    DECLARE @p1 INT = (SELECT producto_id FROM inventario.PRODUCTO WHERE sku = 'POL-PIQ-BL-M');
    DECLARE @p2 INT = (SELECT producto_id FROM inventario.PRODUCTO WHERE sku = 'JEA-SLM-AZ-32');

    IF @p1 IS NOT NULL
        INSERT INTO inventario.PRODUCTO_PRECIO_HISTORIAL (producto_id, precio_anterior, precio_nuevo, costo_anterior, costo_nuevo, usuario_id, motivo, cambiado_en)
        VALUES (@p1, 54.90, 59.90, 31.00, 33.54, @adminId, N'Actualización de lista temporada', DATEADD(DAY, -7, SYSUTCDATETIME()));

    IF @p2 IS NOT NULL
        INSERT INTO inventario.PRODUCTO_PRECIO_HISTORIAL (producto_id, precio_anterior, precio_nuevo, costo_anterior, costo_nuevo, usuario_id, motivo, cambiado_en)
        VALUES (@p2, 139.00, 149.00, 79.00, 83.44, @adminId, N'Ajuste por reposición de lote', DATEADD(DAY, -3, SYSUTCDATETIME()));
END
GO
