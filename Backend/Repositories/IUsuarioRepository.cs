using Backend.Models;

namespace Backend.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> BuscarPorEmailAsync(string email);
    Task AdicionarAsync(Usuario usuario);
}