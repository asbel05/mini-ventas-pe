using Microsoft.Data.SqlClient;
using MiniVentas.Models;
using MiniVentas.Models.Enums;
using System.Data;

namespace MiniVentas.Data
{
    public class TiendaDao
    {
        private readonly ConexionBD _conexion;

        public TiendaDao(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public async Task<List<Tienda>> Listar(string? busqueda = null, bool? soloActivos = null)
        {
            var lista = new List<Tienda>();
            using var connection = _conexion.ObtenerConexion();
            using var command = new SqlCommand("ventas.sp_ListarTiendas", connection);

            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@busqueda", SqlDbType.NVarChar, 120).Value =
                string.IsNullOrWhiteSpace(busqueda) ? DBNull.Value : busqueda.Trim();
            command.Parameters.Add("@solo_activos", SqlDbType.Bit).Value =
                soloActivos.HasValue ? soloActivos.Value : DBNull.Value;

            await connection.OpenAsync();
            using var dr = await command.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                lista.Add(new Tienda
                {
                    TiendaId = (int)dr["tienda_id"],
                    Codigo = (string)dr["codigo"],
                    Nombre = (string)dr["nombre"],
                    Direccion = (string)dr["direccion"],
                    Telefono = dr["telefono"] != DBNull.Value ? (string)dr["telefono"] : null,
                    Activo = (bool)dr["activo"],
                    SerieBoleta = dr["serie_boleta"] != DBNull.Value ? (string)dr["serie_boleta"] : null,
                    SerieFactura = dr["serie_factura"] != DBNull.Value ? (string)dr["serie_factura"] : null,
                    TotalVendedores = (int)dr["total_vendedores"]
                });
            }

            return lista;
        }

        public async Task<Tienda?> ObtenerPorId(int tiendaId)
        {
            using var connection = _conexion.ObtenerConexion();
            using var command = new SqlCommand("ventas.sp_ObtenerTiendaPorId", connection);

            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@tienda_id", SqlDbType.Int).Value = tiendaId;

            await connection.OpenAsync();
            using var dr = await command.ExecuteReaderAsync();

            if (!await dr.ReadAsync())
                return null;

            return new Tienda
            {
                TiendaId = (int)dr["tienda_id"],
                Codigo = (string)dr["codigo"],
                Nombre = (string)dr["nombre"],
                Direccion = (string)dr["direccion"],
                Telefono = dr["telefono"] != DBNull.Value ? (string)dr["telefono"] : null,
                Activo = (bool)dr["activo"],
                SerieBoleta = dr["serie_boleta"] != DBNull.Value ? (string)dr["serie_boleta"] : null,
                CorrelativoBoleta = (int)dr["correlativo_boleta"],
                SerieFactura = dr["serie_factura"] != DBNull.Value ? (string)dr["serie_factura"] : null,
                CorrelativoFactura = (int)dr["correlativo_factura"],
                TotalVendedores = (int)dr["total_vendedores"]
            };
        }

        public async Task<(string SerieBoleta, string SerieFactura)> SugerirProximasSeries()
        {
            using var connection = _conexion.ObtenerConexion();
            using var command = new SqlCommand("ventas.sp_SugerirProximasSeries", connection);
            command.CommandType = CommandType.StoredProcedure;

            await connection.OpenAsync();
            using var dr = await command.ExecuteReaderAsync();

            if (await dr.ReadAsync())
            {
                return ((string)dr["serie_boleta"], (string)dr["serie_factura"]);
            }

            return ("B001", "F001");
        }

        public async Task<ResultadoOperacionTienda> Crear(Tienda tienda)
        {
            try
            {
                using var connection = _conexion.ObtenerConexion();
                using var command = new SqlCommand("ventas.sp_CrearTienda", connection);

                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@codigo", SqlDbType.VarChar, 24).Value = tienda.Codigo.Trim();
                command.Parameters.Add("@nombre", SqlDbType.NVarChar, 120).Value = tienda.Nombre.Trim();
                command.Parameters.Add("@direccion", SqlDbType.NVarChar, 220).Value = tienda.Direccion.Trim();
                command.Parameters.Add("@telefono", SqlDbType.VarChar, 20).Value =
                    string.IsNullOrWhiteSpace(tienda.Telefono) ? DBNull.Value : tienda.Telefono.Trim();
                command.Parameters.Add("@serie_boleta", SqlDbType.Char, 4).Value = tienda.SerieBoleta!.Trim();
                command.Parameters.Add("@serie_factura", SqlDbType.Char, 4).Value = tienda.SerieFactura!.Trim();
                command.Parameters.Add("@activo", SqlDbType.Bit).Value = tienda.Activo;

                await connection.OpenAsync();
                await command.ExecuteScalarAsync();
                return ResultadoOperacionTienda.Exito;
            }
            catch (SqlException ex) when (ex.Number is CodigosErrorSql.RestriccionUnica or CodigosErrorSql.IndiceUnico)
            {
                if (ex.Message.Contains("UQ_SERIE_tipo_serie", StringComparison.OrdinalIgnoreCase))
                    return ResultadoOperacionTienda.SerieDuplicada;

                return ResultadoOperacionTienda.CodigoDuplicado;
            }
            catch (SqlException ex) when (ex.Number is 50002 or 50003)
            {
                return ResultadoOperacionTienda.SerieInvalida;
            }
        }

        public async Task<ResultadoOperacionTienda> Actualizar(Tienda tienda)
        {
            try
            {
                using var connection = _conexion.ObtenerConexion();
                using var command = new SqlCommand("ventas.sp_ActualizarTienda", connection);

                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@tienda_id", SqlDbType.Int).Value = tienda.TiendaId;
                command.Parameters.Add("@codigo", SqlDbType.VarChar, 24).Value = tienda.Codigo.Trim();
                command.Parameters.Add("@nombre", SqlDbType.NVarChar, 120).Value = tienda.Nombre.Trim();
                command.Parameters.Add("@direccion", SqlDbType.NVarChar, 220).Value = tienda.Direccion.Trim();
                command.Parameters.Add("@telefono", SqlDbType.VarChar, 20).Value =
                    string.IsNullOrWhiteSpace(tienda.Telefono) ? DBNull.Value : tienda.Telefono.Trim();
                command.Parameters.Add("@activo", SqlDbType.Bit).Value = tienda.Activo;

                await connection.OpenAsync();
                int resultado = Convert.ToInt32(await command.ExecuteScalarAsync());

                return resultado switch
                {
                    1 => ResultadoOperacionTienda.Exito,
                    -1 => ResultadoOperacionTienda.UltimaTiendaActiva,
                    _ => ResultadoOperacionTienda.NoEncontrado
                };
            }
            catch (SqlException ex) when (ex.Number is CodigosErrorSql.RestriccionUnica or CodigosErrorSql.IndiceUnico)
            {
                return ResultadoOperacionTienda.CodigoDuplicado;
            }
        }

        public async Task<ResultadoOperacionTienda> CambiarEstado(int tiendaId, bool activo)
        {
            using var connection = _conexion.ObtenerConexion();
            using var command = new SqlCommand("ventas.sp_CambiarEstadoTienda", connection);

            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@tienda_id", SqlDbType.Int).Value = tiendaId;
            command.Parameters.Add("@activo", SqlDbType.Bit).Value = activo;

            await connection.OpenAsync();
            int resultado = Convert.ToInt32(await command.ExecuteScalarAsync());

            return resultado switch
            {
                1 => ResultadoOperacionTienda.Exito,
                -1 => ResultadoOperacionTienda.UltimaTiendaActiva,
                _ => ResultadoOperacionTienda.NoEncontrado
            };
        }
    }
}