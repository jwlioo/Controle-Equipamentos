using Backend.DTOs.Equipamento;
using Backend.Models;

namespace Backend.Services;

public interface IEquipamentoService
{
    // =========================
    // LISTAGEM COM FILTROS + PAGINAÇÃO
    // =========================
    Task<PagedResult<EquipamentoResponse>> ListarAsync(FiltroEquipamentoRequest request);

    // =========================
    // BUSCAR POR ID
    // =========================
    Task<EquipamentoResponse?> BuscarPorIdAsync(Guid id);

    // =========================
    // CRIAR
    // =========================
    Task<EquipamentoResponse> CriarAsync(CriarEquipamentoRequest request);

    // =========================
    // ATUALIZAR
    // =========================
    Task<EquipamentoResponse?> AtualizarAsync(Guid id, AtualizarEquipamentoRequest request);

    // =========================
    // STATUS
    // =========================
    Task<bool> AtualizarStatusAsync(Guid id, AtualizarStatusRequest request);

    // =========================
    // RESPONSÁVEL
    // =========================
    Task<bool> TransferirResponsavelAsync(Guid id, TransferirResponsavelRequest request);

    // =========================
    // REMOVER
    // =========================
    Task<bool> RemoverAsync(Guid id);

    // =========================
    // GARANTIA
    // =========================
    Task<List<EquipamentoResponse>> GarantiaExpirandoAsync();

    // =========================
    // HISTÓRICO
    // =========================
    Task<List<EquipamentoHistoricoResponse>> ObterHistoricoAsync(Guid id);
}