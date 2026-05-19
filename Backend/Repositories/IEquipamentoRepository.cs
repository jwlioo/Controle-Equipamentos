using Backend.Models;

namespace Backend.Repositories;

public interface IEquipamentoRepository
{
    Task<List<Equipamento>> ListarAsync();

    Task<Equipamento?> BuscarPorIdAsync(Guid id);

    Task<Equipamento?> BuscarPorNumeroSerieAsync(string numeroSerie);

    Task CriarAsync(Equipamento equipamento);

    Task AtualizarAsync(Equipamento equipamento);

    Task RemoverAsync(Equipamento equipamento);

    Task SalvarAlteracoesAsync();
}