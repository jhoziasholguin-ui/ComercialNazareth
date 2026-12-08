using Microsoft.Data.SqlClient;
using ComercialNazareth.Data.Interfaces;
using ComercialNazareth.ViewModels;
using System.Data;

namespace ComercialNazareth.Data.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly string _cadenaConexion;

        public CategoriaRepository(IConfiguration configuration)
        {
            _cadenaConexion =
                configuration.GetConnectionString("CadenaSQL")
                ?? throw new InvalidOperationException(
                    "No se encontró la cadena de conexión CadenaSQL."
                );
        }

        // =====================================================
        // LISTAR CATEGORÍAS
        // =====================================================

        public async Task<List<CategoriaViewModel>>
            ListarCategoriasAsync(
                string? busqueda,
                bool? estado,
                int pagina,
                int cantidadPorPagina)
        {
            List<CategoriaViewModel> lista = new();

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Categoria_Listar",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                new SqlParameter(
                    "@Busqueda",
                    SqlDbType.VarChar,
                    100
                )
                {
                    Value = string.IsNullOrWhiteSpace(busqueda)
                        ? DBNull.Value
                        : busqueda
                }
            );

            cmd.Parameters.Add(
                new SqlParameter(
                    "@Estado",
                    SqlDbType.Bit
                )
                {
                    Value = estado.HasValue
                        ? estado.Value
                        : DBNull.Value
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

            int columnaIdCategoria =
                dr.GetOrdinal("IdCategoria");

            int columnaNombre =
                dr.GetOrdinal("Nombre");

            int columnaEstado =
                dr.GetOrdinal("Estado");

            int columnaFechaCreacion =
                dr.GetOrdinal("FechaCreacion");

            int columnaFechaActualizacion =
                dr.GetOrdinal("FechaActualizacion");

            while (await dr.ReadAsync())
            {
                lista.Add(
                    new CategoriaViewModel
                    {
                        IdCategoria =
                            dr.GetInt32(
                                columnaIdCategoria
                            ),

                        Nombre =
                            dr.GetString(
                                columnaNombre
                            ),

                        Estado =
                            dr.GetBoolean(
                                columnaEstado
                            ),

                        FechaCreacion =
                            dr.GetDateTime(
                                columnaFechaCreacion
                            ),

                        FechaActualizacion =
                            dr.IsDBNull(
                                columnaFechaActualizacion
                            )
                                ? null
                                : dr.GetDateTime(
                                    columnaFechaActualizacion
                                )
                    }
                );
            }

            return lista;
        }

        // =====================================================
        // CONTAR CATEGORÍAS
        // =====================================================

        public async Task<int> ContarCategoriasAsync(
            string? busqueda,
            bool? estado)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Categoria_Contar",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                new SqlParameter(
                    "@Busqueda",
                    SqlDbType.VarChar,
                    100
                )
                {
                    Value = string.IsNullOrWhiteSpace(busqueda)
                        ? DBNull.Value
                        : busqueda
                }
            );

            cmd.Parameters.Add(
                new SqlParameter(
                    "@Estado",
                    SqlDbType.Bit
                )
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

        // =====================================================
        // REGISTRAR CATEGORÍA
        // =====================================================

        public async Task<int> RegistrarCategoriaAsync(
            CategoriaCreateViewModel viewModel)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Categoria_Registrar",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@Nombre",
                SqlDbType.VarChar,
                100
            ).Value = viewModel.Nombre.Trim();

            await cn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
            return 1;
        }

        // =====================================================
        // OBTENER CATEGORÍA POR ID
        // Details + Delete
        // =====================================================

        public async Task<CategoriaViewModel?>
            ObtenerCategoriaPorIdAsync(int id)
        {
            CategoriaViewModel? categoria = null;

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Categoria_ObtenerPorId",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdCategoria",
                SqlDbType.Int
            ).Value = id;

            await cn.OpenAsync();

            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();

            if (await dr.ReadAsync())
            {
                int columnaIdCategoria =
                    dr.GetOrdinal("IdCategoria");

                int columnaNombre =
                    dr.GetOrdinal("Nombre");

                int columnaEstado =
                    dr.GetOrdinal("Estado");

                int columnaFechaCreacion =
                    dr.GetOrdinal("FechaCreacion");

                int columnaFechaActualizacion =
                    dr.GetOrdinal("FechaActualizacion");

                categoria = new CategoriaViewModel
                {
                    IdCategoria =
                        dr.GetInt32(
                            columnaIdCategoria
                        ),

                    Nombre =
                        dr.GetString(
                            columnaNombre
                        ),

                    Estado =
                        dr.GetBoolean(
                            columnaEstado
                        ),

                    FechaCreacion =
                        dr.GetDateTime(
                            columnaFechaCreacion
                        ),

                    FechaActualizacion =
                        dr.IsDBNull(
                            columnaFechaActualizacion
                        )
                            ? null
                            : dr.GetDateTime(
                                columnaFechaActualizacion
                            )
                };
            }

            return categoria;
        }

        // =====================================================
        // OBTENER CATEGORÍA PARA EDITAR
        // =====================================================

        public async Task<CategoriaEditViewModel?>
            ObtenerCategoriaParaEditarAsync(int id)
        {
            CategoriaEditViewModel? categoria = null;

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Categoria_ObtenerPorId",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdCategoria",
                SqlDbType.Int
            ).Value = id;

            await cn.OpenAsync();

            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();

            if (await dr.ReadAsync())
            {
                categoria =
                    new CategoriaEditViewModel
                    {
                        IdCategoria =
                            dr.GetInt32(
                                dr.GetOrdinal(
                                    "IdCategoria"
                                )
                            ),

                        Nombre =
                            dr.GetString(
                                dr.GetOrdinal(
                                    "Nombre"
                                )
                            ),

                        Estado =
                            dr.GetBoolean(
                                dr.GetOrdinal(
                                    "Estado"
                                )
                            )
                    };
            }

            return categoria;
        }

        // =====================================================
        // ACTUALIZAR CATEGORÍA
        // =====================================================

        public async Task<bool> ActualizarCategoriaAsync(
            CategoriaEditViewModel viewModel)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Categoria_Actualizar",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdCategoria",
                SqlDbType.Int
            ).Value = viewModel.IdCategoria;

            cmd.Parameters.Add(
                "@Nombre",
                SqlDbType.VarChar,
                100
            ).Value = viewModel.Nombre.Trim();

            cmd.Parameters.Add(
                "@Estado",
                SqlDbType.Bit
            ).Value = viewModel.Estado;

            await cn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
            return true;
        }

        // =====================================================
        // ELIMINACIÓN LÓGICA
        // =====================================================

        public async Task<int>
            EliminarCategoriaLogicoAsync(int id)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Categoria_EliminarLogico",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdCategoria",
                SqlDbType.Int
            ).Value = id;

            await cn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
            return 1;
        }

        // =====================================================
        // REACTIVAR CATEGORÍA
        // =====================================================

        public async Task<int>
            ReactivarCategoriaAsync(int id)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Categoria_Reactivar",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdCategoria",
                SqlDbType.Int
            ).Value = id;

            await cn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
            return 1;
        }
    }
}
