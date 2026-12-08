using ComercialNazareth.ViewModels;

namespace ComercialNazareth.Services
{
    public interface IReniecService
    {
        Task<PersonaReniecViewModel?> BuscarPorDniAsync(string dni);
    }
}