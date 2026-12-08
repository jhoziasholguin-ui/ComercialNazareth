using ComercialNazareth.Models;

namespace ComercialNazareth.Data.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> ObtenerPorEmailAsync(
            string email
        );

        Task<Usuario?> ObtenerPorIdAsync(int idUsuario);

        Task<List<Usuario>> ListarAsync();

        Task<int> RegistrarAsync(Usuario usuario);

        Task<bool> ActualizarAsync(Usuario usuario);

        Task<int> DesactivarUsuarioAsync(int id);

        Task<int> ReactivarUsuarioAsync(int id);
    }
}