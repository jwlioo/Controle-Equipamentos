using Backend.Models;

namespace Backend.Repositories;

public interface IEquipamentoHistoricoRepository
{
    Task AdicionarAsync(EquipamentoHistorico historico);

    Task<List<EquipamentoHistorico>> ObterPorEquipamentoIdAsync(Guid equipamentoId);
}