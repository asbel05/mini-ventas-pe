USE MiniVentas;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = N'inventario')
    EXEC('CREATE SCHEMA inventario AUTHORIZATION dbo;');
GO

IF OBJECT_ID(N'ventas.CATEGORIA', N'U') IS NOT NULL
   AND OBJECT_ID(N'inventario.CATEGORIA', N'U') IS NULL
    ALTER SCHEMA inventario TRANSFER ventas.CATEGORIA;
GO

IF OBJECT_ID(N'ventas.PRODUCTO', N'U') IS NOT NULL
   AND OBJECT_ID(N'inventario.PRODUCTO', N'U') IS NULL
    ALTER SCHEMA inventario TRANSFER ventas.PRODUCTO;
GO

IF OBJECT_ID(N'ventas.PRODUCTO_PRECIO_HISTORIAL', N'U') IS NOT NULL
   AND OBJECT_ID(N'inventario.PRODUCTO_PRECIO_HISTORIAL', N'U') IS NULL
    ALTER SCHEMA inventario TRANSFER ventas.PRODUCTO_PRECIO_HISTORIAL;
GO

DROP PROCEDURE IF EXISTS ventas.sp_ListarProductos;
DROP PROCEDURE IF EXISTS ventas.sp_ObtenerProductoPorId;
DROP PROCEDURE IF EXISTS ventas.sp_CrearProducto;
DROP PROCEDURE IF EXISTS ventas.sp_ActualizarProducto;
DROP PROCEDURE IF EXISTS ventas.sp_ActualizarPrecioProducto;
DROP PROCEDURE IF EXISTS ventas.sp_CambiarEstadoProducto;
DROP PROCEDURE IF EXISTS ventas.sp_ListarHistorialPreciosProducto;
DROP PROCEDURE IF EXISTS ventas.sp_ListarCategorias;
DROP PROCEDURE IF EXISTS ventas.sp_CrearCategoria;
DROP PROCEDURE IF EXISTS ventas.sp_CambiarEstadoCategoria;
GO
