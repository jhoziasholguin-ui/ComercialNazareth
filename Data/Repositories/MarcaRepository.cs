using Microsoft.Data.SqlClient;
using ComercialNazareth.Data.Interfaces;
using ComercialNazareth.ViewModels;
using System.Data;

namespace ComercialNazareth.Data.Repositories
{
    public class MarcaRepository : IMarcaRepository
    {
        private readonly string _cadenaConexion;

        public MarcaRepository(IConfiguration configuration)
        {
            _cadenaConexion =
                configuration.GetConnectionString("CadenaSQL")
                ?? throw new InvalidOperationException(
                    "No se encontró la cadena de conexión CadenaSQL."
                );
        }

       
        // LISTAR
        public async Task<List<MarcaViewModel>> ListarMarcasAsync(
            string? busqueda,
            bool? estado,
            int pagina,
            int cantidadPorPagina)
        {
            List<MarcaViewModel> lista = new();

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Marca_Listar",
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

            int columnaIdMarca =
                dr.GetOrdinal("IdMarca");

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
                lista.Add(new MarcaViewModel
                {
                    IdMarca =
                        dr.GetInt32(columnaIdMarca),

                    Nombre =
                        dr.GetString(columnaNombre),

                    Estado =
                        dr.GetBoolean(columnaEstado),

                    FechaCreacion =
                        dr.GetDateTime(columnaFechaCreacion),

                    FechaActualizacion =
                        dr.IsDBNull(columnaFechaActualizacion)
                            ? null
                            : dr.GetDateTime(
                                columnaFechaActualizacion
                            )
                });
            }

            return lista;
        }

        // CONTAR
   
        public async Task<int> ContarMarcasAsync(
            string? busqueda,
            bool? estado)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Marca_Contar",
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


        // REGISTRAR

        public async Task<int> RegistrarMarcaAsync(
            MarcaCreateViewModel viewModel)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Marca_Registrar",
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

        // OBTENER POR ID
        // Details + Delete

        public async Task<MarcaViewModel?>
            ObtenerMarcaPorIdAsync(int id)
        {
            MarcaViewModel? marca = null;

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Marca_ObtenerPorId",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdMarca",
                SqlDbType.Int
            ).Value = id;

            await cn.OpenAsync();

            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();

            if (await dr.ReadAsync())
            {
                int columnaFechaActualizacion =
                    dr.GetOrdinal("FechaActualizacion");

                marca = new MarcaViewModel
                {
                    IdMarca =
                        dr.GetInt32(
                            dr.GetOrdinal("IdMarca")
                        ),

                    Nombre =
                        dr.GetString(
                            dr.GetOrdinal("Nombre")
                        ),

                    Estado =
                        dr.GetBoolean(
                            dr.GetOrdinal("Estado")
                        ),

                    FechaCreacion =
                        dr.GetDateTime(
                            dr.GetOrdinal("FechaCreacion")
                        ),

                    FechaActualizacion =
                        dr.IsDBNull(columnaFechaActualizacion)
                            ? null
                            : dr.GetDateTime(
                                columnaFechaActualizacion
                            )
                };
            }

            return marca;
        }

        // OBTENER PARA EDITAR

        public async Task<MarcaEditViewModel?>
            ObtenerMarcaParaEditarAsync(int id)
        {
            MarcaEditViewModel? marca = null;

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Marca_ObtenerPorId",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdMarca",
                SqlDbType.Int
            ).Value = id;

            await cn.OpenAsync();

            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();

            if (await dr.ReadAsync())
            {
                marca = new MarcaEditViewModel
                {
                    IdMarca =
                        dr.GetInt32(
                            dr.GetOrdinal("IdMarca")
                        ),

                    Nombre =
                        dr.GetString(
                            dr.GetOrdinal("Nombre")
                        ),

                    Estado =
                        dr.GetBoolean(
                            dr.GetOrdinal("Estado")
                        )
                };
            }

            return marca;
        }

        
        // ACTUALIZAR
        public async Task<bool> ActualizarMarcaAsync(
            MarcaEditViewModel viewModel)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Marca_Actualizar",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdMarca",
                SqlDbType.Int
            ).Value = viewModel.IdMarca;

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

        
        // ELIMINACIÓN LÓGICA
  
        public async Task<int> EliminarMarcaLogicoAsync(
            int id)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Marca_EliminarLogico",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdMarca",
                SqlDbType.Int
            ).Value = id;

            await cn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
            return 1;
        }

        
        // REACTIVAR

        public async Task<int> ReactivarMarcaAsync(
            int id)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Marca_Reactivar",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdMarca",
                SqlDbType.Int
            ).Value = id;

            await cn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
            return 1;
        }
    }
}
