using Microsoft.Data.SqlClient;
using ComercialNazareth.Data.Interfaces;
using ComercialNazareth.Models;
using ComercialNazareth.ViewModels;
using System.Data;

namespace ComercialNazareth.Data.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly string _cadenaConexion;

        public ProductoRepository(IConfiguration configuration)
        {
            _cadenaConexion = configuration.GetConnectionString("CadenaSQL")!;
        }

        public async Task<List<ProductoListViewModel>> ListarProductosAsync(
                string? busqueda,
                bool? estado,
                int pagina,
                int cantidadPorPagina)
        {
            List<ProductoListViewModel> lista = new();

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand("usp_Producto_Listar", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                new SqlParameter("@Busqueda", SqlDbType.VarChar, 150)
                {
                    Value = string.IsNullOrWhiteSpace(busqueda)
                        ? DBNull.Value
                        : busqueda
                }
            );

            cmd.Parameters.Add(
                new SqlParameter("@Estado", SqlDbType.Bit)
                {
                    Value = estado.HasValue
                        ? estado.Value
                        : DBNull.Value
                }
            );

            cmd.Parameters.Add(
                new SqlParameter("@Pagina", SqlDbType.Int)
                {
                    Value = pagina
                }
            );

            cmd.Parameters.Add(
                new SqlParameter("@CantidadPorPagina", SqlDbType.Int)
                {
                    Value = cantidadPorPagina
                }
            );

            await cn.OpenAsync();

            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();

            int columnaId = dr.GetOrdinal("IdProducto");
            int columnaNombre = dr.GetOrdinal("Nombre");
            int columnaCategoria = dr.GetOrdinal("Categoria");
            int columnaMarca = dr.GetOrdinal("Marca");
            int columnaPrecio = dr.GetOrdinal("Precio");
            int columnaStock = dr.GetOrdinal("Stock");
            int columnaStockMinimo = dr.GetOrdinal("StockMinimo");
            int columnaFechaVencimiento = dr.GetOrdinal("FechaVencimiento");
            int columnaImagen = dr.GetOrdinal("Imagen");
            int columnaEstado = dr.GetOrdinal("Estado");

            while (await dr.ReadAsync())
            {
                lista.Add(new ProductoListViewModel
                {
                    IdProducto = dr.GetInt32(columnaId),

                    Nombre = dr.GetString(columnaNombre),

                    Categoria = dr.GetString(columnaCategoria),

                    Marca = dr.GetString(columnaMarca),

                    Precio = dr.GetDecimal(columnaPrecio),

                    Stock = dr.GetInt32(columnaStock),

                    StockMinimo = dr.GetInt32(columnaStockMinimo),

                    FechaVencimiento = dr.IsDBNull(columnaFechaVencimiento)
                        ? null : dr.GetDateTime(columnaFechaVencimiento),

                    Imagen = dr.IsDBNull(columnaImagen)
                        ? null
                        : dr.GetString(columnaImagen),

                    Estado = dr.GetBoolean(columnaEstado)
                });
            }

            return lista;
        }

        public async Task<int> ContarProductosAsync(
     string? busqueda,
     bool? estado)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand("usp_Producto_Contar", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                new SqlParameter("@Busqueda", SqlDbType.VarChar, 150)
                {
                    Value = string.IsNullOrWhiteSpace(busqueda)
                        ? DBNull.Value
                        : busqueda
                }
            );

            cmd.Parameters.Add(
                new SqlParameter("@Estado", SqlDbType.Bit)
                {
                    Value = estado.HasValue
                        ? estado.Value
                        : DBNull.Value
                }
            );

            await cn.OpenAsync();

            object? resultado =
                await cmd.ExecuteScalarAsync();

            return Convert.ToInt32(resultado);
        }

        public async Task<List<Categoria>> ListarCategoriasAsync()
        {
            List<Categoria> lista = new();

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            const string sql = """
        SELECT IdCategoria, Nombre
        FROM Categoria
        ORDER BY Nombre;
        """;

            await using SqlCommand cmd =
                new SqlCommand(sql, cn);

            await cn.OpenAsync();

            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();

            int columnaId = dr.GetOrdinal("IdCategoria");
            int columnaNombre = dr.GetOrdinal("Nombre");

            while (await dr.ReadAsync())
            {
                lista.Add(new Categoria
                {
                    IdCategoria = dr.GetInt32(columnaId),
                    Nombre = dr.GetString(columnaNombre)
                });
            }

            return lista;
        }
        public async Task<List<Marca>> ListarMarcasAsync()
        {
            List<Marca> lista = new();

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            const string sql = """
        SELECT IdMarca, Nombre
        FROM Marca
        ORDER BY Nombre;
        """;

            await using SqlCommand cmd =
                new SqlCommand(sql, cn);

            await cn.OpenAsync();

            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();

            int columnaId = dr.GetOrdinal("IdMarca");
            int columnaNombre = dr.GetOrdinal("Nombre");

            while (await dr.ReadAsync())
            {
                lista.Add(new Marca
                {
                    IdMarca = dr.GetInt32(columnaId),
                    Nombre = dr.GetString(columnaNombre)
                });
            }

            return lista;
        }

        public async Task<int> RegistrarProductoAsync(
    Producto producto)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand("usp_Producto_Registrar", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@Nombre",
                producto.Nombre
            );

            cmd.Parameters.AddWithValue(
                "@Descripcion",
                string.IsNullOrWhiteSpace(producto.Descripcion)
                    ? DBNull.Value
                    : producto.Descripcion
            );

            cmd.Parameters.AddWithValue(
                "@Precio",
                producto.Precio
            );

            cmd.Parameters.AddWithValue(
                "@Stock",
                producto.Stock
            );

            cmd.Parameters.AddWithValue(
                "@StockMinimo",
                producto.StockMinimo
            );

            cmd.Parameters.AddWithValue("@FechaVencimiento",
                (object?)producto.FechaVencimiento ?? DBNull.Value);

            cmd.Parameters.AddWithValue(
                "@Estado",
                producto.Estado
            );

            cmd.Parameters.AddWithValue(
                "@IdCategoria",
                producto.IdCategoria
            );

            cmd.Parameters.AddWithValue(
                "@IdMarca",
                producto.IdMarca
            );

            cmd.Parameters.AddWithValue(
                "@Imagen",
                string.IsNullOrWhiteSpace(producto.Imagen)
                    ? DBNull.Value
                    : producto.Imagen
            );

            await cn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
            return 1;
        }

        public async Task<ProductoViewModel?>
    ObtenerProductoPorIdAsync(int id)
        {
            ProductoViewModel? producto = null;

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Producto_ObtenerPorId",
                    cn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdProducto",
                SqlDbType.Int
            ).Value = id;

            await cn.OpenAsync();

            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();

            if (await dr.ReadAsync())
            {
                producto = new ProductoViewModel
                {
                    IdProducto =
                        dr.GetInt32(
                            dr.GetOrdinal("IdProducto")
                        ),

                    Nombre =
                        dr.GetString(
                            dr.GetOrdinal("Nombre")
                        ),

                    Descripcion =
                        dr.IsDBNull(
                            dr.GetOrdinal("Descripcion")
                        )
                            ? null
                            : dr.GetString(
                                dr.GetOrdinal("Descripcion")
                            ),

                    Precio =
                        dr.GetDecimal(
                            dr.GetOrdinal("Precio")
                        ),

                    Stock =
                        dr.GetInt32(
                            dr.GetOrdinal("Stock")
                        ),

                    StockMinimo =
                        dr.GetInt32(
                            dr.GetOrdinal("StockMinimo")
                        ),

                    FechaVencimiento = dr.IsDBNull(dr.GetOrdinal("FechaVencimiento"))
                        ? null : dr.GetDateTime(dr.GetOrdinal("FechaVencimiento")),

                    Estado =
                        dr.GetBoolean(
                            dr.GetOrdinal("Estado")
                        ),

                    Categoria =
                        dr.GetString(
                            dr.GetOrdinal("Categoria")
                        ),

                    Marca =
                        dr.GetString(
                            dr.GetOrdinal("Marca")
                        ),

                    Imagen =
                        dr.IsDBNull(
                            dr.GetOrdinal("Imagen")
                        )
                            ? null
                            : dr.GetString(
                                dr.GetOrdinal("Imagen")
                            ),

                    FechaCreacion =
                        dr.GetDateTime(
                            dr.GetOrdinal("FechaCreacion")
                        ),

                    FechaActualizacion =
                        dr.IsDBNull(
                            dr.GetOrdinal("FechaActualizacion")
                        )
                            ? null
                            : dr.GetDateTime(
                                dr.GetOrdinal("FechaActualizacion")
                            )
                };
            }

            return producto;
        }


        public async Task<ProductoEditViewModel?>ObtenerProductoParaEditarAsync(int id)
        {
            ProductoEditViewModel? producto = null;

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Producto_ObtenerPorId",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdProducto",
                SqlDbType.Int
            ).Value = id;

            await cn.OpenAsync();

            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();

            if (await dr.ReadAsync())
            {
                producto = new ProductoEditViewModel
                {
                    IdProducto =
                        dr.GetInt32(dr.GetOrdinal("IdProducto")),

                    Nombre =
                        dr.GetString(dr.GetOrdinal("Nombre")),

                    Descripcion =
                        dr.IsDBNull(dr.GetOrdinal("Descripcion"))
                            ? null
                            : dr.GetString(dr.GetOrdinal("Descripcion")),

                    Precio =
                        dr.GetDecimal(dr.GetOrdinal("Precio")),

                    Stock =
                        dr.GetInt32(dr.GetOrdinal("Stock")),

                    StockMinimo =
                        dr.GetInt32(dr.GetOrdinal("StockMinimo")),

                    FechaVencimiento = dr.IsDBNull(dr.GetOrdinal("FechaVencimiento"))
                        ? null : dr.GetDateTime(dr.GetOrdinal("FechaVencimiento")),

                    Estado =
                        dr.GetBoolean(dr.GetOrdinal("Estado")),

                    IdCategoria =
                        dr.GetInt32(dr.GetOrdinal("IdCategoria")),

                    IdMarca =
                        dr.GetInt32(dr.GetOrdinal("IdMarca")),

                    ImagenActual =
                        dr.IsDBNull(dr.GetOrdinal("Imagen"))
                            ? null
                            : dr.GetString(dr.GetOrdinal("Imagen"))
                };
            }

            return producto;
        }


        public async Task<bool> ActualizarProductoAsync(
    Producto producto)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Producto_Actualizar",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdProducto",
                SqlDbType.Int
            ).Value = producto.IdProducto;

            cmd.Parameters.Add(
                "@Nombre",
                SqlDbType.VarChar,
                150
            ).Value = producto.Nombre;

            cmd.Parameters.Add(
                "@Descripcion",
                SqlDbType.VarChar,
                300
            ).Value =
                string.IsNullOrWhiteSpace(producto.Descripcion)
                    ? DBNull.Value
                    : producto.Descripcion;

            cmd.Parameters.Add(
                "@Precio",
                SqlDbType.Decimal
            ).Value = producto.Precio;

            cmd.Parameters["@Precio"].Precision = 10;
            cmd.Parameters["@Precio"].Scale = 2;

            cmd.Parameters.Add(
                "@Stock",
                SqlDbType.Int
            ).Value = producto.Stock;

            cmd.Parameters.Add(
                "@StockMinimo",
                SqlDbType.Int
            ).Value = producto.StockMinimo;

            cmd.Parameters.Add("@FechaVencimiento", SqlDbType.Date).Value =
                (object?)producto.FechaVencimiento ?? DBNull.Value;

            cmd.Parameters.Add(
                "@Estado",
                SqlDbType.Bit
            ).Value = producto.Estado;

            cmd.Parameters.Add(
                "@IdCategoria",
                SqlDbType.Int
            ).Value = producto.IdCategoria;

            cmd.Parameters.Add(
                "@IdMarca",
                SqlDbType.Int
            ).Value = producto.IdMarca;

            cmd.Parameters.Add(
                "@Imagen",
                SqlDbType.VarChar,
                250
            ).Value =
                string.IsNullOrWhiteSpace(producto.Imagen)
                    ? DBNull.Value
                    : producto.Imagen;

            await cn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
            return true;
        }
       

        public async Task<int> EliminarProductoLogicoAsync(int id)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Producto_EliminarLogico",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdProducto",
                SqlDbType.Int
            ).Value = id;

            await cn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
            return 1;
        }
        public async Task<int> ReactivarProductoAsync(int id)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Producto_Reactivar",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdProducto",
                SqlDbType.Int
            ).Value = id;

            await cn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
            return 1;
        }
    }
}
