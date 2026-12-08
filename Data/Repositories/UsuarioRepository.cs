using Microsoft.Data.SqlClient;
using ComercialNazareth.Data.Interfaces;
using ComercialNazareth.Models;
using System.Data;

namespace ComercialNazareth.Data.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly string _cadenaConexion;

        public UsuarioRepository(IConfiguration configuration)
        {
            _cadenaConexion =
                configuration.GetConnectionString("CadenaSQL")
                ?? throw new InvalidOperationException(
                    "No se encontró la cadena de conexión CadenaSQL."
                );
        }

        // ==========================================
        // OBTENER POR EMAIL
        // ==========================================

        public async Task<Usuario?> ObtenerPorEmailAsync(string email)
        {
            Usuario? usuario = null;

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Usuario_ObtenerPorEmail",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@Email",
                SqlDbType.VarChar,
                150
            ).Value = email.Trim();

            await cn.OpenAsync();

            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();

            if (await dr.ReadAsync())
            {
                usuario = MapearUsuario(dr);
            }

            return usuario;
        }

        // ==========================================
        // OBTENER POR ID
        // ==========================================

        public async Task<Usuario?> ObtenerPorIdAsync(int idUsuario)
        {
            Usuario? usuario = null;

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Usuario_ObtenerPorId",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdUsuario",
                SqlDbType.Int
            ).Value = idUsuario;

            await cn.OpenAsync();

            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();

            if (await dr.ReadAsync())
            {
                usuario = MapearUsuario(dr);
            }

            return usuario;
        }

        // ==========================================
        // LISTAR
        // ==========================================

        public async Task<List<Usuario>> ListarAsync()
        {
            List<Usuario> lista = new List<Usuario>();

            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Usuario_Listar",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            await cn.OpenAsync();

            await using SqlDataReader dr =
                await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                lista.Add(MapearUsuario(dr));
            }

            return lista;
        }

        // ==========================================
        // REGISTRAR
        // ==========================================

        public async Task<int> RegistrarAsync(Usuario usuario)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Usuario_Registrar",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@Nombres",
                SqlDbType.VarChar,
                100
            ).Value = usuario.Nombres.Trim();

            cmd.Parameters.Add(
                "@Apellidos",
                SqlDbType.VarChar,
                100
            ).Value = usuario.Apellidos.Trim();

            cmd.Parameters.Add(
                "@Email",
                SqlDbType.VarChar,
                150
            ).Value = usuario.Email.Trim();

            cmd.Parameters.Add(
                "@PasswordHash",
                SqlDbType.VarChar,
                500
            ).Value = usuario.PasswordHash;

            cmd.Parameters.Add(
                "@IdRol",
                SqlDbType.Int
            ).Value = usuario.IdRol;

            await cn.OpenAsync();

            object? resultado =
                await cmd.ExecuteScalarAsync();

            return Convert.ToInt32(resultado);
        }

        // ==========================================
        // ACTUALIZAR
        // ==========================================

        public async Task<bool> ActualizarAsync(Usuario usuario)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Usuario_Actualizar",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdUsuario",
                SqlDbType.Int
            ).Value = usuario.IdUsuario;

            cmd.Parameters.Add(
                "@Nombres",
                SqlDbType.VarChar,
                100
            ).Value = usuario.Nombres.Trim();

            cmd.Parameters.Add(
                "@Apellidos",
                SqlDbType.VarChar,
                100
            ).Value = usuario.Apellidos.Trim();

            cmd.Parameters.Add(
                "@Email",
                SqlDbType.VarChar,
                150
            ).Value = usuario.Email.Trim();

            cmd.Parameters.Add(
                "@PasswordHash",
                SqlDbType.VarChar,
                500
            ).Value = string.IsNullOrWhiteSpace(usuario.PasswordHash)
                ? DBNull.Value
                : usuario.PasswordHash;

            cmd.Parameters.Add(
                "@IdRol",
                SqlDbType.Int
            ).Value = usuario.IdRol;

            cmd.Parameters.Add(
                "@Estado",
                SqlDbType.Bit
            ).Value = usuario.Estado;

            await cn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
            return true;
        }

        // ==========================================
        // DESACTIVAR
        // ==========================================

        public async Task<int> DesactivarUsuarioAsync(int id)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Usuario_Desactivar",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdUsuario",
                SqlDbType.Int
            ).Value = id;

            await cn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
            return 1;
        }

        // ==========================================
        // REACTIVAR
        // ==========================================

        public async Task<int> ReactivarUsuarioAsync(int id)
        {
            await using SqlConnection cn =
                new SqlConnection(_cadenaConexion);

            await using SqlCommand cmd =
                new SqlCommand(
                    "usp_Usuario_Reactivar",
                    cn
                );

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdUsuario",
                SqlDbType.Int
            ).Value = id;

            await cn.OpenAsync();

            await cmd.ExecuteNonQueryAsync();
            return 1;
        }

        // ==========================================
        // MAPEAR USUARIO
        // ==========================================

        private static Usuario MapearUsuario(
            SqlDataReader dr)
        {
            int columnaFechaActualizacion =
                dr.GetOrdinal("FechaActualizacion");

            return new Usuario
            {
                IdUsuario =
                    dr.GetInt32(
                        dr.GetOrdinal("IdUsuario")
                    ),

                Nombres =
                    dr.GetString(
                        dr.GetOrdinal("Nombres")
                    ),

                Apellidos =
                    dr.GetString(
                        dr.GetOrdinal("Apellidos")
                    ),

                Email =
                    dr.GetString(
                        dr.GetOrdinal("Email")
                    ),

                PasswordHash =
                    dr.GetString(
                        dr.GetOrdinal("PasswordHash")
                    ),

                IdRol =
                    dr.GetInt32(
                        dr.GetOrdinal("IdRol")
                    ),

                NombreRol =
                    dr.GetString(
                        dr.GetOrdinal("NombreRol")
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
                    dr.IsDBNull(
                        columnaFechaActualizacion
                    )
                        ? null
                        : dr.GetDateTime(
                            columnaFechaActualizacion
                        )
            };
        }
    }
}
