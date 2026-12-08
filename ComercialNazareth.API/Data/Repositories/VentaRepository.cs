using Microsoft.Data.SqlClient;
using ComercialNazareth.API.Data.Interfaces;
using ComercialNazareth.API.DTOs;
using System.Data;

namespace ComercialNazareth.API.Data.Repositories
{
    public class VentaRepository : IVentaRepository
    {
        private readonly string _cadenaConexion;

        public VentaRepository(
            IConfiguration configuration)
        {
            _cadenaConexion =
                configuration.GetConnectionString("CadenaSQL")
                ?? throw new InvalidOperationException(
                    "No se encontró la cadena de conexión CadenaSQL."
                );
        }


        // =====================================================
        // LISTAR VENTAS
        // =====================================================

        public async Task<List<VentaDto>> ListarVentasAsync(
            string? busqueda,
            int pagina,
            int cantidadPorPagina)
        {
            List<VentaDto> lista = new();

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Venta_Listar",
                    cn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.Add(
                new SqlParameter(
                    "@Busqueda",
                    SqlDbType.VarChar,
                    150
                )
                {
                    Value =
                        string.IsNullOrWhiteSpace(busqueda)
                            ? DBNull.Value
                            : busqueda
                }
            );

            cmd.Parameters.Add(
                "@Pagina",
                SqlDbType.Int
            ).Value = pagina;

            cmd.Parameters.Add(
                "@CantidadPorPagina",
                SqlDbType.Int
            ).Value = cantidadPorPagina;

            await cn.OpenAsync();

            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                int columnaDocumento =
                    dr.GetOrdinal("NumeroDocumento");

                lista.Add(
                    new VentaDto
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

                        NumeroDocumento =
                            dr.IsDBNull(columnaDocumento)
                                ? null
                                : dr.GetString(
                                    columnaDocumento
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

            return lista;
        }


        // =====================================================
        // CONTAR VENTAS
        // =====================================================

        public async Task<int> ContarVentasAsync(
            string? busqueda)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Venta_Contar",
                    cn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.Add(
                new SqlParameter(
                    "@Busqueda",
                    SqlDbType.VarChar,
                    150
                )
                {
                    Value =
                        string.IsNullOrWhiteSpace(busqueda)
                            ? DBNull.Value
                            : busqueda
                }
            );

            await cn.OpenAsync();

            object? resultado =
                await cmd.ExecuteScalarAsync();

            return Convert.ToInt32(resultado);
        }


        // =====================================================
        // BUSCAR PRODUCTOS PARA LA VENTA
        // =====================================================

        public async Task<List<VentaProductoDto>>
            BuscarProductosAsync(
                string? busqueda)
        {
            List<VentaProductoDto> productos = new();

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Venta_BuscarProductos",
                    cn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.Add(
                new SqlParameter(
                    "@Busqueda",
                    SqlDbType.VarChar,
                    150
                )
                {
                    Value =
                        string.IsNullOrWhiteSpace(busqueda)
                            ? DBNull.Value
                            : busqueda
                }
            );

            await cn.OpenAsync();

            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                int columnaImagen =
                    dr.GetOrdinal("Imagen");

                productos.Add(
                    new VentaProductoDto
                    {
                        IdProducto =
                            dr.GetInt32(
                                dr.GetOrdinal(
                                    "IdProducto"
                                )
                            ),

                        Nombre =
                            dr.GetString(
                                dr.GetOrdinal(
                                    "Nombre"
                                )
                            ),

                        Categoria =
                            dr.GetString(
                                dr.GetOrdinal(
                                    "Categoria"
                                )
                            ),

                        Marca =
                            dr.GetString(
                                dr.GetOrdinal(
                                    "Marca"
                                )
                            ),

                        Precio =
                            dr.GetDecimal(
                                dr.GetOrdinal(
                                    "Precio"
                                )
                            ),

                        Stock =
                            dr.GetInt32(
                                dr.GetOrdinal(
                                    "Stock"
                                )
                            ),

                        StockMinimo =
                            dr.GetInt32(
                                dr.GetOrdinal(
                                    "StockMinimo"
                                )
                            ),

                        Imagen =
                            dr.IsDBNull(columnaImagen)
                                ? null
                                : dr.GetString(
                                    columnaImagen
                                )
                    }
                );
            }

            return productos;
        }


        // =====================================================
        // OBTENER DETALLE DE VENTA
        // =====================================================

        public async Task<VentaDetalleDto?>
            ObtenerVentaPorIdAsync(
                int id)
        {
            VentaDetalleDto? venta = null;

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Venta_ObtenerPorId",
                    cn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdVenta",
                SqlDbType.Int
            ).Value = id;

            await cn.OpenAsync();

            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();


            // =================================================
            // CABECERA
            // =================================================

            if (await dr.ReadAsync())
            {
                int columnaIdCliente =
                    dr.GetOrdinal("IdCliente");

                int columnaTipoDocumento =
                    dr.GetOrdinal("TipoDocumento");

                int columnaNumeroDocumento =
                    dr.GetOrdinal("NumeroDocumento");

                int columnaNombres =
                    dr.GetOrdinal("Nombres");

                int columnaApellidos =
                    dr.GetOrdinal("Apellidos");

                venta = new VentaDetalleDto
                {
                    IdVenta =
                        dr.GetInt32(
                            dr.GetOrdinal("IdVenta")
                        ),

                    FechaVenta =
                        dr.GetDateTime(
                            dr.GetOrdinal("FechaVenta")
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
                        ),

                    IdCliente =
                        dr.IsDBNull(
                            columnaIdCliente
                        )
                            ? null
                            : dr.GetInt32(
                                columnaIdCliente
                            ),

                    TipoDocumento =
                        dr.IsDBNull(
                            columnaTipoDocumento
                        )
                            ? null
                            : dr.GetString(
                                columnaTipoDocumento
                            ),

                    NumeroDocumento =
                        dr.IsDBNull(
                            columnaNumeroDocumento
                        )
                            ? null
                            : dr.GetString(
                                columnaNumeroDocumento
                            ),

                    Cliente =
                        dr.IsDBNull(columnaNombres)
                        ||
                        dr.IsDBNull(columnaApellidos)
                            ? "Público general"
                            : $"{dr.GetString(columnaNombres)} " +
                              $"{dr.GetString(columnaApellidos)}",

                    IdUsuario =
                        dr.GetInt32(
                            dr.GetOrdinal("IdUsuario")
                        ),

                    Usuario =
                        dr.GetString(
                            dr.GetOrdinal("Usuario")
                        )
                };
            }

            if (venta == null)
            {
                return null;
            }


            // =================================================
            // SEGUNDO RESULTADO DEL SP
            // =================================================

            if (await dr.NextResultAsync())
            {
                while (await dr.ReadAsync())
                {
                    venta.Detalles.Add(
                        new VentaDetalleProductoDto
                        {
                            IdDetalleVenta =
                                dr.GetInt32(
                                    dr.GetOrdinal(
                                        "IdDetalleVenta"
                                    )
                                ),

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

                            Cantidad =
                                dr.GetInt32(
                                    dr.GetOrdinal(
                                        "Cantidad"
                                    )
                                ),

                            PrecioUnitario =
                                dr.GetDecimal(
                                    dr.GetOrdinal(
                                        "PrecioUnitario"
                                    )
                                ),

                            Subtotal =
                                dr.GetDecimal(
                                    dr.GetOrdinal(
                                        "Subtotal"
                                    )
                                )
                        }
                    );
                }
            }

            return venta;
        }


        // =====================================================
        // REGISTRAR VENTA CON TRANSACCIÓN
        // =====================================================

        public async Task<int> RegistrarVentaAsync(
            VentaCreateDto dto,
            int idUsuario)
        {
            if (dto.Detalles == null ||
                dto.Detalles.Count == 0)
            {
                throw new InvalidOperationException(
                    "La venta debe contener al menos un producto."
                );
            }

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await cn.OpenAsync();

            await using SqlTransaction transaction =
                (SqlTransaction)await cn.BeginTransactionAsync();

            try
            {
                decimal total = 0;

                List<(
                    int IdProducto,
                    int Cantidad,
                    decimal PrecioUnitario,
                    decimal Subtotal
                )> detallesCalculados = new();


                // =================================================
                // 1. VALIDAR PRODUCTOS Y CALCULAR TOTAL
                // =================================================

                foreach (var detalle in dto.Detalles)
                {
                    await using SqlCommand cmdProducto =
                        new SqlCommand(
                            "usp_Venta_ObtenerProducto",
                            cn,
                            transaction
                        );

                    cmdProducto.CommandType =
                        CommandType.StoredProcedure;

                    cmdProducto.Parameters.Add(
                        "@IdProducto",
                        SqlDbType.Int
                    ).Value = detalle.IdProducto;

                    await using SqlDataReader dr =
                        await cmdProducto.ExecuteReaderAsync();

                    if (!await dr.ReadAsync())
                    {
                        throw new InvalidOperationException(
                            $"El producto con ID {detalle.IdProducto} no existe."
                        );
                    }

                    string nombreProducto =
                        dr.GetString(
                            dr.GetOrdinal("Nombre")
                        );

                    decimal precioReal =
                        dr.GetDecimal(
                            dr.GetOrdinal("Precio")
                        );

                    int stockReal =
                        dr.GetInt32(
                            dr.GetOrdinal("Stock")
                        );

                    bool estado =
                        dr.GetBoolean(
                            dr.GetOrdinal("Estado")
                        );

                    await dr.CloseAsync();

                    if (!estado)
                    {
                        throw new InvalidOperationException(
                            $"El producto {nombreProducto} se encuentra inactivo."
                        );
                    }

                    if (detalle.Cantidad <= 0)
                    {
                        throw new InvalidOperationException(
                            $"La cantidad del producto {nombreProducto} no es válida."
                        );
                    }

                    if (stockReal < detalle.Cantidad)
                    {
                        throw new InvalidOperationException(
                            $"Stock insuficiente para {nombreProducto}. " +
                            $"Stock disponible: {stockReal}."
                        );
                    }

                    decimal subtotal =
                        precioReal * detalle.Cantidad;

                    total += subtotal;

                    detallesCalculados.Add(
                        (
                            detalle.IdProducto,
                            detalle.Cantidad,
                            precioReal,
                            subtotal
                        )
                    );
                }


                // =================================================
                // 2. REGISTRAR CABECERA
                // =================================================

                await using SqlCommand cmdVenta =
                    new SqlCommand(
                        "usp_Venta_Registrar",
                        cn,
                        transaction
                    );

                cmdVenta.CommandType =
                    CommandType.StoredProcedure;

                cmdVenta.Parameters.Add(
                    "@IdCliente",
                    SqlDbType.Int
                ).Value =
                    dto.IdCliente.HasValue
                        ? dto.IdCliente.Value
                        : DBNull.Value;

                cmdVenta.Parameters.Add(
                    "@IdUsuario",
                    SqlDbType.Int
                ).Value = idUsuario;

                cmdVenta.Parameters.Add(
                    "@MetodoPago",
                    SqlDbType.VarChar,
                    30
                ).Value = dto.MetodoPago;

                SqlParameter parametroTotal =
                    cmdVenta.Parameters.Add(
                        "@Total",
                        SqlDbType.Decimal
                    );

                parametroTotal.Precision = 10;
                parametroTotal.Scale = 2;
                parametroTotal.Value = total;

                SqlParameter parametroIdVenta =
                    cmdVenta.Parameters.Add(
                        "@IdVenta",
                        SqlDbType.Int
                    );

                parametroIdVenta.Direction =
                    ParameterDirection.Output;

                await cmdVenta.ExecuteNonQueryAsync();

                int idVenta =
                    Convert.ToInt32(
                        parametroIdVenta.Value
                    );


                // =================================================
                // 3. REGISTRAR DETALLES
                // =================================================

                foreach (var detalle in detallesCalculados)
                {
                    await using SqlCommand cmdDetalle =
                        new SqlCommand(
                            "usp_DetalleVenta_Registrar",
                            cn,
                            transaction
                        );

                    cmdDetalle.CommandType =
                        CommandType.StoredProcedure;

                    cmdDetalle.Parameters.Add(
                        "@IdVenta",
                        SqlDbType.Int
                    ).Value = idVenta;

                    cmdDetalle.Parameters.Add(
                        "@IdProducto",
                        SqlDbType.Int
                    ).Value = detalle.IdProducto;

                    cmdDetalle.Parameters.Add(
                        "@Cantidad",
                        SqlDbType.Int
                    ).Value = detalle.Cantidad;

                    SqlParameter parametroPrecio =
                        cmdDetalle.Parameters.Add(
                            "@PrecioUnitario",
                            SqlDbType.Decimal
                        );

                    parametroPrecio.Precision = 10;
                    parametroPrecio.Scale = 2;
                    parametroPrecio.Value =
                        detalle.PrecioUnitario;

                    SqlParameter parametroSubtotal =
                        cmdDetalle.Parameters.Add(
                            "@Subtotal",
                            SqlDbType.Decimal
                        );

                    parametroSubtotal.Precision = 10;
                    parametroSubtotal.Scale = 2;
                    parametroSubtotal.Value =
                        detalle.Subtotal;

                    await cmdDetalle.ExecuteNonQueryAsync();


                    // =================================================
                    // 4. DESCONTAR STOCK
                    // =================================================

                    await using SqlCommand cmdStock =
                        new SqlCommand(
                            "usp_Producto_DescontarStock",
                            cn,
                            transaction
                        );

                    cmdStock.CommandType =
                        CommandType.StoredProcedure;

                    cmdStock.Parameters.Add(
                        "@IdProducto",
                        SqlDbType.Int
                    ).Value = detalle.IdProducto;

                    cmdStock.Parameters.Add(
                        "@Cantidad",
                        SqlDbType.Int
                    ).Value = detalle.Cantidad;

                    int filasAfectadas =
                        await cmdStock.ExecuteNonQueryAsync();

                    if (filasAfectadas == 0)
                    {
                        throw new InvalidOperationException(
                            $"No se pudo descontar el stock " +
                            $"del producto con ID {detalle.IdProducto}."
                        );
                    }
                }


                // =================================================
                // 5. CONFIRMAR
                // =================================================

                await transaction.CommitAsync();

                return idVenta;
            }
            catch
            {
                await transaction.RollbackAsync();

                throw;
            }
        }
    }
}