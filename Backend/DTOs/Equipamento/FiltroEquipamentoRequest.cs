using Backend.Models;

namespace Backend.DTOs.Equipamento;

public class FiltroEquipamentoRequest
{
    // filtros
    public string? Tipo { get; set; }

    public StatusEquipamento? Status { get; set; }

    public string? Responsavel { get; set; }

    // paginação
    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}