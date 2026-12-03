USE MiniVentas;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = N'inventario')
    EXEC('CREATE SCHEMA inventario AUTHORIZATION dbo;');
GO

IF OBJECT_ID(N'inventario.TIPO_MOVIMIENTO', N'U') IS NULL
BEGIN
    CREATE TABLE inventario.TIPO_MOVIMIENTO (
        tipo_movimiento_id TINYINT NOT NULL,
        codigo VARCHAR(24) NOT NULL,
        nombre NVARCHAR(80) NOT NULL,
        signo SMALLINT NOT NULL,
        CONSTRAINT PK_TIPO_MOVIMIENTO PRIMARY KEY (tipo_movimiento_id),
        CONSTRAINT UQ_TIPO_MOVIMIENTO_codigo UNIQUE (codigo),
        CONSTRAINT CK_TIPO_MOVIMIENTO_signo CHECK (signo IN (1, -1))
    );
END
GO

IF OBJECT_ID(N'inventario.STOCK_TIENDA', N'U') IS NULL
BEGIN
    CREATE TABLE inventario.STOCK_TIENDA (
        stock_tienda_id INT IDENTITY(1,1) NOT NULL,
        tienda_id INT NOT NULL,
        producto_id INT NOT NULL,
        stock_actual DECIMAL(12,3) NOT NULL CONSTRAINT DF_STOCK_TIENDA_stock_actual DEFAULT (0),
        stock_minimo DECIMAL(12,3) NOT NULL CONSTRAINT DF_STOCK_TIENDA_stock_minimo DEFAULT (5),
        actualizado_en DATETIME2 NOT NULL CONSTRAINT DF_STOCK_TIENDA_actualizado_en DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_STOCK_TIENDA PRIMARY KEY (stock_tienda_id),
        CONSTRAINT UQ_STOCK_TIENDA_tienda_producto UNIQUE (tienda_id, producto_id),
        CONSTRAINT FK_STOCK_TIENDA_TIENDA FOREIGN KEY (tienda_id) REFERENCES ventas.TIENDA(tienda_id),
        CONSTRAINT FK_STOCK_TIENDA_PRODUCTO FOREIGN KEY (producto_id) REFERENCES inventario.PRODUCTO(producto_id),
        CONSTRAINT CK_STOCK_TIENDA_stock_actual CHECK (stock_actual >= 0),
        CONSTRAINT CK_STOCK_TIENDA_stock_minimo CHECK (stock_minimo >= 0)
    );
END
GO

IF OBJECT_ID(N'inventario.MOVIMIENTO_STOCK', N'U') IS NULL
BEGIN
    CREATE TABLE inventario.MOVIMIENTO_STOCK (
        movimiento_stock_id INT IDENTITY(1,1) NOT NULL,
        tienda_id INT NOT NULL,
        producto_id INT NOT NULL,
        tipo_movimiento_id TINYINT NOT NULL,
        cantidad_delta DECIMAL(12,3) NOT NULL,
        stock_anterior DECIMAL(12,3) NOT NULL,
        stock_posterior DECIMAL(12,3) NOT NULL,
        pedido_id INT NULL,
        referencia VARCHAR(60) NULL,
        observacion NVARCHAR(200) NULL,
        usuario_id INT NULL,
        registrado_en DATETIME2 NOT NULL CONSTRAINT DF_MOVIMIENTO_STOCK_registrado_en DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_MOVIMIENTO_STOCK PRIMARY KEY (movimiento_stock_id),
        CONSTRAINT FK_MOVIMIENTO_STOCK_TIENDA FOREIGN KEY (tienda_id) REFERENCES ventas.TIENDA(tienda_id),
        CONSTRAINT FK_MOVIMIENTO_STOCK_PRODUCTO FOREIGN KEY (producto_id) REFERENCES inventario.PRODUCTO(producto_id),
        CONSTRAINT FK_MOVIMIENTO_STOCK_TIPO FOREIGN KEY (tipo_movimiento_id) REFERENCES inventario.TIPO_MOVIMIENTO(tipo_movimiento_id),
        CONSTRAINT FK_MOVIMIENTO_STOCK_PEDIDO FOREIGN KEY (pedido_id) REFERENCES ventas.PEDIDO(pedido_id),
        CONSTRAINT FK_MOVIMIENTO_STOCK_USUARIO FOREIGN KEY (usuario_id) REFERENCES seguridad.USUARIO(usuario_id),
        CONSTRAINT CK_MOVIMIENTO_STOCK_delta CHECK (cantidad_delta <> 0),
        CONSTRAINT CK_MOVIMIENTO_STOCK_anterior CHECK (stock_anterior >= 0),
        CONSTRAINT CK_MOVIMIENTO_STOCK_posterior CHECK (stock_posterior >= 0)
    );
END
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_MOVIMIENTO_STOCK_tienda_producto_fecha'
      AND object_id = OBJECT_ID(N'inventario.MOVIMIENTO_STOCK')
)
BEGIN
    CREATE INDEX IX_MOVIMIENTO_STOCK_tienda_producto_fecha
        ON inventario.MOVIMIENTO_STOCK (tienda_id, producto_id, registrado_en DESC, movimiento_stock_id DESC);
END
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_MOVIMIENTO_STOCK_pedido'
      AND object_id = OBJECT_ID(N'inventario.MOVIMIENTO_STOCK')
)
BEGIN
    CREATE INDEX IX_MOVIMIENTO_STOCK_pedido
        ON inventario.MOVIMIENTO_STOCK (pedido_id)
        WHERE pedido_id IS NOT NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM inventario.TIPO_MOVIMIENTO WHERE tipo_movimiento_id = 1)
    INSERT INTO inventario.TIPO_MOVIMIENTO (tipo_movimiento_id, codigo, nombre, signo) VALUES (1, 'INGRESO_INICIAL', N'Ingreso inicial', 1);

IF NOT EXISTS (SELECT 1 FROM inventario.TIPO_MOVIMIENTO WHERE tipo_movimiento_id = 2)
    INSERT INTO inventario.TIPO_MOVIMIENTO (tipo_movimiento_id, codigo, nombre, signo) VALUES (2, 'INGRESO_COMPRA', N'Ingreso por compra', 1);

IF NOT EXISTS (SELECT 1 FROM inventario.TIPO_MOVIMIENTO WHERE tipo_movimiento_id = 3)
    INSERT INTO inventario.TIPO_MOVIMIENTO (tipo_movimiento_id, codigo, nombre, signo) VALUES (3, 'SALIDA_VENTA', N'Salida por venta POS', -1);

IF NOT EXISTS (SELECT 1 FROM inventario.TIPO_MOVIMIENTO WHERE tipo_movimiento_id = 4)
    INSERT INTO inventario.TIPO_MOVIMIENTO (tipo_movimiento_id, codigo, nombre, signo) VALUES (4, 'AJUSTE_POSITIVO', N'Ajuste positivo', 1);

IF NOT EXISTS (SELECT 1 FROM inventario.TIPO_MOVIMIENTO WHERE tipo_movimiento_id = 5)
    INSERT INTO inventario.TIPO_MOVIMIENTO (tipo_movimiento_id, codigo, nombre, signo) VALUES (5, 'AJUSTE_NEGATIVO', N'Ajuste negativo', -1);

IF NOT EXISTS (SELECT 1 FROM inventario.TIPO_MOVIMIENTO WHERE tipo_movimiento_id = 6)
    INSERT INTO inventario.TIPO_MOVIMIENTO (tipo_movimiento_id, codigo, nombre, signo) VALUES (6, 'DEVOLUCION_ANULACION', N'Reingreso por anulación', 1);
GO

DECLARE @usuarioInicialId INT = (SELECT TOP 1 usuario_id FROM seguridad.USUARIO ORDER BY usuario_id ASC);

DECLARE @nuevosStocks TABLE (
    tienda_id INT NOT NULL,
    producto_id INT NOT NULL,
    stock_inicial DECIMAL(12,3) NOT NULL,
    stock_minimo DECIMAL(12,3) NOT NULL
);

INSERT INTO @nuevosStocks (tienda_id, producto_id, stock_inicial, stock_minimo)
SELECT
    t.tienda_id,
    p.producto_id,
    CAST(
        CASE
            WHEN p.producto_id % 19 = 0 AND t.tienda_id = 2 THEN 0
            WHEN p.producto_id % 13 = 0 THEN 3
            WHEN p.sku LIKE 'POL-%' THEN 18 + ((p.producto_id + t.tienda_id * 3) % 15)
            WHEN p.sku LIKE 'CAM-%' THEN 10 + ((p.producto_id + t.tienda_id * 5) % 12)
            WHEN p.sku LIKE 'ZAP-%' OR p.sku LIKE 'BOT-%' THEN 6 + ((p.producto_id + t.tienda_id * 2) % 9)
            ELSE 12 + ((p.producto_id + t.tienda_id * 4) % 18)
        END AS DECIMAL(12,3)) AS stock_inicial,
    CAST(CASE WHEN p.sku LIKE 'ZAP-%' OR p.sku LIKE 'BOT-%' OR p.sku LIKE 'CAS-%' THEN 4 ELSE 6 END AS DECIMAL(12,3)) AS stock_minimo
FROM ventas.TIENDA t
CROSS JOIN inventario.PRODUCTO p
WHERE t.activo = 1
  AND p.controla_stock = 1
  AND NOT EXISTS (
      SELECT 1
      FROM inventario.STOCK_TIENDA s
      WHERE s.tienda_id = t.tienda_id
        AND s.producto_id = p.producto_id
  );

IF EXISTS (SELECT 1 FROM @nuevosStocks)
BEGIN
    BEGIN TRAN;

    INSERT INTO inventario.STOCK_TIENDA (tienda_id, producto_id, stock_actual, stock_minimo)
    SELECT tienda_id, producto_id, stock_inicial, stock_minimo
    FROM @nuevosStocks;

    INSERT INTO inventario.MOVIMIENTO_STOCK (
        tienda_id,
        producto_id,
        tipo_movimiento_id,
        cantidad_delta,
        stock_anterior,
        stock_posterior,
        pedido_id,
        referencia,
        observacion,
        usuario_id
    )
    SELECT
        tienda_id,
        producto_id,
        1,
        stock_inicial,
        0,
        stock_inicial,
        NULL,
        'INV-INICIAL',
        N'Carga inicial de inventario por tienda',
        @usuarioInicialId
    FROM @nuevosStocks
    WHERE stock_inicial > 0;

    COMMIT TRAN;
END
GO
