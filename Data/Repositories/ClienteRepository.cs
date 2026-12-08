using Microsoft.Data.SqlClient;
using ComercialNazareth.Data.Interfaces;
using ComercialNazareth.ViewModels;
using System.Data;

namespace ComercialNazareth.Data.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly string _cadenaConexion;

        public ClienteRepository(
            IConfiguration configuration)
        {
            _cadenaConexion =
                configuration.GetConnectionString("CadenaSQL")
                ?? throw new InvalidOperationException(
                    "No se encontró la cadena de conexión CadenaSQL."
                );
        }

        
        // LISTAR
       

        public async Task<List<ClienteViewModel>> ListarClientesAsync(
            string? busqueda,
            bool? estado,
            int pagina,
            int cantidadPorPagina)
        {
            List<ClienteViewModel> lista = new();

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Cliente_Listar",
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

            int columnaId =
                dr.GetOrdinal("IdCliente");

            int columnaTipoDocumento =
                dr.GetOrdinal("TipoDocumento");

            int columnaNumeroDocumento =
                dr.GetOrdinal("NumeroDocumento");

            int columnaNombres =
                dr.GetOrdinal("Nombres");

            int columnaApellidos =
                dr.GetOrdinal("Apellidos");

            int columnaTelefono =
                dr.GetOrdinal("Telefono");

            int columnaEmail =
                dr.GetOrdinal("Email");

            int columnaDireccion =
                dr.GetOrdinal("Direccion");

            int columnaEstado =
                dr.GetOrdinal("Estado");

            int columnaFechaCreacion =
                dr.GetOrdinal("FechaCreacion");

            int columnaFechaActualizacion =
                dr.GetOrdinal("FechaActualizacion");

            while (await dr.ReadAsync())
            {
                lista.Add(new ClienteViewModel
                {
                    IdCliente =
                        dr.GetInt32(columnaId),

                    TipoDocumento =
                        dr.GetString(columnaTipoDocumento),

                    NumeroDocumento =
                        dr.GetString(columnaNumeroDocumento),

                    Nombres =
                        dr.GetString(columnaNombres),

                    Apellidos =
                        dr.GetString(columnaApellidos),

                    Telefono =
                        dr.IsDBNull(columnaTelefono)
                            ? null
                            : dr.GetString(columnaTelefono),

                    Email =
                        dr.IsDBNull(columnaEmail)
                            ? null
                            : dr.GetString(columnaEmail),

                    Direccion =
                        dr.IsDBNull(columnaDireccion)
                            ? null
                            : dr.GetString(columnaDireccion),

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


        public async Task<int> ContarClientesAsync(
            string? busqueda,
            bool? estado)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Cliente_Contar",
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
        
        public async Task<int> RegistrarClienteAsync(
            ClienteCreateViewModel viewModel)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Cliente_Registrar",
                    cn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@TipoDocumento",
                SqlDbType.VarChar,
                10
            ).Value = viewModel.TipoDocumento.Trim();

            cmd.Parameters.Add(
                "@NumeroDocumento",
                SqlDbType.VarChar,
                20
            ).Value = viewModel.NumeroDocumento.Trim();

            cmd.Parameters.Add(
                "@Nombres",
                SqlDbType.VarChar,
                100
            ).Value = viewModel.Nombres.Trim();

            cmd.Parameters.Add(
                "@Apellidos",
                SqlDbType.VarChar,
                100
            ).Value = viewModel.Apellidos.Trim();

            cmd.Parameters.Add(
                "@Telefono",
                SqlDbType.VarChar,
                20
            ).Value =
                string.IsNullOrWhiteSpace(viewModel.Telefono)
                    ? DBNull.Value
                    : viewModel.Telefono.Trim();

            cmd.Parameters.Add(
                "@Email",
                SqlDbType.VarChar,
                150
            ).Value =
                string.IsNullOrWhiteSpace(viewModel.Email)
                    ? DBNull.Value
                    : viewModel.Email.Trim();

            cmd.Parameters.Add(
                "@Direccion",
                SqlDbType.VarChar,
                250
            ).Value =
                string.IsNullOrWhiteSpace(viewModel.Direccion)
                    ? DBNull.Value
                    : viewModel.Direccion.Trim();

            await cn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
            return 1;
        }

        // OBTENER POR ID
        // Details + Delete
      

        public async Task<ClienteViewModel?>
            ObtenerClientePorIdAsync(int id)
        {
            ClienteViewModel? cliente = null;

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Cliente_ObtenerPorId",
                    cn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdCliente",
                SqlDbType.Int
            ).Value = id;

            await cn.OpenAsync();

            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();

            if (await dr.ReadAsync())
            {
                int columnaTelefono =
                    dr.GetOrdinal("Telefono");

                int columnaEmail =
                    dr.GetOrdinal("Email");

                int columnaDireccion =
                    dr.GetOrdinal("Direccion");

                int columnaFechaActualizacion =
                    dr.GetOrdinal("FechaActualizacion");

                cliente = new ClienteViewModel
                {
                    IdCliente =
                        dr.GetInt32(
                            dr.GetOrdinal("IdCliente")
                        ),

                    TipoDocumento =
                        dr.GetString(
                            dr.GetOrdinal("TipoDocumento")
                        ),

                    NumeroDocumento =
                        dr.GetString(
                            dr.GetOrdinal("NumeroDocumento")
                        ),

                    Nombres =
                        dr.GetString(
                            dr.GetOrdinal("Nombres")
                        ),

                    Apellidos =
                        dr.GetString(
                            dr.GetOrdinal("Apellidos")
                        ),

                    Telefono =
                        dr.IsDBNull(columnaTelefono)
                            ? null
                            : dr.GetString(columnaTelefono),

                    Email =
                        dr.IsDBNull(columnaEmail)
                            ? null
                            : dr.GetString(columnaEmail),

                    Direccion =
                        dr.IsDBNull(columnaDireccion)
                            ? null
                            : dr.GetString(columnaDireccion),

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

            return cliente;
        }

       
        // OBTENER PARA EDITAR
     
        public async Task<ClienteEditViewModel?>
            ObtenerClienteParaEditarAsync(int id)
        {
            ClienteEditViewModel? cliente = null;

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Cliente_ObtenerPorId",
                    cn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdCliente",
                SqlDbType.Int
            ).Value = id;

            await cn.OpenAsync();

            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();

            if (await dr.ReadAsync())
            {
                int columnaTelefono =
                    dr.GetOrdinal("Telefono");

                int columnaEmail =
                    dr.GetOrdinal("Email");

                int columnaDireccion =
                    dr.GetOrdinal("Direccion");

                cliente = new ClienteEditViewModel
                {
                    IdCliente =
                        dr.GetInt32(
                            dr.GetOrdinal("IdCliente")
                        ),

                    TipoDocumento =
                        dr.GetString(
                            dr.GetOrdinal("TipoDocumento")
                        ),

                    NumeroDocumento =
                        dr.GetString(
                            dr.GetOrdinal("NumeroDocumento")
                        ),

                    Nombres =
                        dr.GetString(
                            dr.GetOrdinal("Nombres")
                        ),

                    Apellidos =
                        dr.GetString(
                            dr.GetOrdinal("Apellidos")
                        ),

                    Telefono =
                        dr.IsDBNull(columnaTelefono)
                            ? null
                            : dr.GetString(columnaTelefono),

                    Email =
                        dr.IsDBNull(columnaEmail)
                            ? null
                            : dr.GetString(columnaEmail),

                    Direccion =
                        dr.IsDBNull(columnaDireccion)
                            ? null
                            : dr.GetString(columnaDireccion),

                    Estado =
                        dr.GetBoolean(
                            dr.GetOrdinal("Estado")
                        )
                };
            }

            return cliente;
        }


        // ACTUALIZAR


        public async Task<bool> ActualizarClienteAsync(
    ClienteEditViewModel viewModel)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Cliente_Actualizar",
                    cn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdCliente",
                SqlDbType.Int
            ).Value = viewModel.IdCliente;

            cmd.Parameters.Add(
                "@TipoDocumento",
                SqlDbType.VarChar,
                10
            ).Value = viewModel.TipoDocumento.Trim();

            cmd.Parameters.Add(
                "@NumeroDocumento",
                SqlDbType.VarChar,
                20
            ).Value = viewModel.NumeroDocumento.Trim();

            cmd.Parameters.Add(
                "@Nombres",
                SqlDbType.VarChar,
                100
            ).Value = viewModel.Nombres.Trim();

            cmd.Parameters.Add(
                "@Apellidos",
                SqlDbType.VarChar,
                100
            ).Value = viewModel.Apellidos.Trim();

            cmd.Parameters.Add(
                "@Telefono",
                SqlDbType.VarChar,
                20
            ).Value =
                string.IsNullOrWhiteSpace(viewModel.Telefono)
                    ? DBNull.Value
                    : viewModel.Telefono.Trim();

            cmd.Parameters.Add(
                "@Email",
                SqlDbType.VarChar,
                150
            ).Value =
                string.IsNullOrWhiteSpace(viewModel.Email)
                    ? DBNull.Value
                    : viewModel.Email.Trim();

            cmd.Parameters.Add(
                "@Direccion",
                SqlDbType.VarChar,
                250
            ).Value =
                string.IsNullOrWhiteSpace(viewModel.Direccion)
                    ? DBNull.Value
                    : viewModel.Direccion.Trim();

            cmd.Parameters.Add(
                "@Estado",
                SqlDbType.Bit
            ).Value = viewModel.Estado;

            await cn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
            return true;
        }


        // ELIMINACIÓN LÓGICA


        public async Task<int> EliminarClienteLogicoAsync(
            int id)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Cliente_EliminarLogico",
                    cn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdCliente",
                SqlDbType.Int
            ).Value = id;

            await cn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
            return 1;
        }

       
        // REACTIVAR
    

        public async Task<int> ReactivarClienteAsync(
            int id)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Cliente_Reactivar",
                    cn
                );

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdCliente",
                SqlDbType.Int
            ).Value = id;

            await cn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
            return 1;
        }


        public async Task<ClienteViewModel?>
    BuscarClientePorDocumentoAsync(string numeroDocumento)
        {
            ClienteViewModel? cliente = null;

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Cliente_BuscarPorDocumento",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@NumeroDocumento",
                SqlDbType.VarChar,
                20
            ).Value = numeroDocumento.Trim();

            await cn.OpenAsync();

            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();

            if (await dr.ReadAsync())
            {
                int columnaTelefono =
                    dr.GetOrdinal("Telefono");

                int columnaEmail =
                    dr.GetOrdinal("Email");

                int columnaDireccion =
                    dr.GetOrdinal("Direccion");

                int columnaFechaActualizacion =
                    dr.GetOrdinal("FechaActualizacion");

                cliente = new ClienteViewModel
                {
                    IdCliente =
                        dr.GetInt32(
                            dr.GetOrdinal("IdCliente")
                        ),

                    TipoDocumento =
                        dr.GetString(
                            dr.GetOrdinal("TipoDocumento")
                        ),

                    NumeroDocumento =
                        dr.GetString(
                            dr.GetOrdinal("NumeroDocumento")
                        ),

                    Nombres =
                        dr.GetString(
                            dr.GetOrdinal("Nombres")
                        ),

                    Apellidos =
                        dr.GetString(
                            dr.GetOrdinal("Apellidos")
                        ),

                    Telefono =
                        dr.IsDBNull(columnaTelefono)
                            ? null
                            : dr.GetString(columnaTelefono),

                    Email =
                        dr.IsDBNull(columnaEmail)
                            ? null
                            : dr.GetString(columnaEmail),

                    Direccion =
                        dr.IsDBNull(columnaDireccion)
                            ? null
                            : dr.GetString(columnaDireccion),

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

            return cliente;
        }
    }
}
