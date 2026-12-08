using Microsoft.Data.SqlClient;
using ComercialNazareth.Data.Interfaces;
using ComercialNazareth.ViewModels;
using System.Data;

namespace ComercialNazareth.Data.Repositories
{
    public class ReporteRepository : IReporteRepository
    {
        private readonly string _cadenaConexion;

        public ReporteRepository(
            IConfiguration configuration)
        {
            _cadenaConexion =
                configuration.GetConnectionString("CadenaSQL")
                ?? throw new InvalidOperationException(
                    "No se encontró la cadena de conexión CadenaSQL."
                );
        }

        public async Task<ReporteVentasIndexViewModel>
            ObtenerVentasPorFechaAsync(
                DateTime desde,
                DateTime hasta,
                int pagina,
                int pageSize)
        {
            ReporteVentasIndexViewModel resultado =
                new();

            resultado.PaginaActual = pagina;
            resultado.PageSize = pageSize;
            resultado.Desde = desde;
            resultado.Hasta = hasta;


            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Reporte_VentasPorFecha",
                    cn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;


            // =========================================
            // PARÁMETROS
            // =========================================

            cmd.Parameters.Add(
                "@Desde",
                SqlDbType.Date
            ).Value = desde.Date;


            cmd.Parameters.Add(
                "@Hasta",
                SqlDbType.Date
            ).Value = hasta.Date;


            cmd.Parameters.Add(
                "@Pagina",
                SqlDbType.Int
            ).Value = pagina;


            cmd.Parameters.Add(
                "@PageSize",
                SqlDbType.Int
            ).Value = pageSize;


            await cn.OpenAsync();


            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();


            // =========================================
            // PRIMER RESULTADO
            // VENTAS DE LA PÁGINA
            // =========================================

            while (await dr.ReadAsync())
            {
                resultado.Ventas.Add(
                    new ReporteVentasViewModel
                    {
                        IdVenta =
                            dr.GetInt32(
                                dr.GetOrdinal(
                                    "IdVenta"
                                )
                            ),

                        FechaVenta =
                            dr.GetDateTime(
                                dr.GetOrdinal(
                                    "FechaVenta"
                                )
                            ),

                        Cliente =
                            dr.GetString(
                                dr.GetOrdinal(
                                    "Cliente"
                                )
                            ),

                        Usuario =
                            dr.GetString(
                                dr.GetOrdinal(
                                    "Usuario"
                                )
                            ),

                        MetodoPago =
                            dr.GetString(
                                dr.GetOrdinal(
                                    "MetodoPago"
                                )
                            ),

                        Total =
                            dr.GetDecimal(
                                dr.GetOrdinal(
                                    "Total"
                                )
                            ),

                        Estado =
                            dr.GetString(
                                dr.GetOrdinal(
                                    "Estado"
                                )
                            )
                    }
                );
            }


            // =========================================
            // SEGUNDO RESULTADO
            // RESUMEN DEL RANGO
            // =========================================

            if (await dr.NextResultAsync())
            {
                if (await dr.ReadAsync())
                {
                    resultado.TotalRegistros =
                        dr.GetInt32(
                            dr.GetOrdinal(
                                "TotalRegistros"
                            )
                        );

                    resultado.TotalVendido =
                        dr.GetDecimal(
                            dr.GetOrdinal(
                                "TotalVendido"
                            )
                        );
                }
            }


            // =========================================
            // CALCULAR TOTAL DE PÁGINAS
            // =========================================

            resultado.TotalPaginas =
                (int)Math.Ceiling(
                    (double)resultado.TotalRegistros
                    / pageSize
                );


            return resultado;
        }

        public async Task<List<ReporteProductosViewModel>>
    ObtenerProductosMasVendidosAsync()
        {
            List<ReporteProductosViewModel> productos = new();

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Reporte_ProductosMasVendidos",
                    cn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            await cn.OpenAsync();

            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                productos.Add(
                    new ReporteProductosViewModel
                    {
                        IdProducto =
                            dr.GetInt32(
                                dr.GetOrdinal(
                                    "IdProducto"
                                )
                            ),

                        Producto =
                            dr.GetString(
                                dr.GetOrdinal(
                                    "Producto"
                                )
                            ),

                        CantidadVendida =
                            dr.GetInt32(
                                dr.GetOrdinal(
                                    "CantidadVendida"
                                )
                            ),

                        TotalGenerado =
                            dr.GetDecimal(
                                dr.GetOrdinal(
                                    "TotalGenerado"
                                )
                            )
                    }
                );
            }

            return productos;
        }

        public async Task<List<ReporteMetodoPagoViewModel>>
    ObtenerVentasPorMetodoPagoAsync()
        {
            List<ReporteMetodoPagoViewModel> resultados = new();

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Reporte_VentasPorMetodoPago",
                    cn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            await cn.OpenAsync();

            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                resultados.Add(
                    new ReporteMetodoPagoViewModel
                    {
                        MetodoPago =
                            dr.GetString(
                                dr.GetOrdinal(
                                    "MetodoPago"
                                )
                            ),

                        CantidadVentas =
                            dr.GetInt32(
                                dr.GetOrdinal(
                                    "CantidadVentas"
                                )
                            ),

                        TotalGenerado =
                            dr.GetDecimal(
                                dr.GetOrdinal(
                                    "TotalGenerado"
                                )
                            )
                    }
                );
            }

            return resultados;
        }

        public async Task<List<ReporteVentasViewModel>>
    ObtenerTodasLasVentasPorFechaAsync(
        DateTime desde,
        DateTime hasta)
        {
            List<ReporteVentasViewModel> ventas = new();

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Reporte_VentasPorFecha_Excel",
                    cn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@Desde",
                SqlDbType.Date
            ).Value = desde.Date;

            cmd.Parameters.Add(
                "@Hasta",
                SqlDbType.Date
            ).Value = hasta.Date;

            await cn.OpenAsync();

            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                ventas.Add(
                    new ReporteVentasViewModel
                    {
                        IdVenta =
                            dr.GetInt32(
                                dr.GetOrdinal("IdVenta")
                            ),

                        FechaVenta =
                            dr.GetDateTime(
                                dr.GetOrdinal("FechaVenta")
                            ),

                        Cliente =
                            dr.GetString(
                                dr.GetOrdinal("Cliente")
                            ),

                        Usuario =
                            dr.GetString(
                                dr.GetOrdinal("Usuario")
                            ),

                        MetodoPago =
                            dr.GetString(
                                dr.GetOrdinal("MetodoPago")
                            ),

                        Total =
                            dr.GetDecimal(
                                dr.GetOrdinal("Total")
                            ),

                        Estado =
                            dr.GetString(
                                dr.GetOrdinal("Estado")
                            )
                    }
                );
            }

            return ventas;
        }



    }
}