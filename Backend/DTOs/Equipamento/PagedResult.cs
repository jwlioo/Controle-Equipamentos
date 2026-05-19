namespace Backend.DTOs.Equipamento;

public class PagedResult<T>
{
    // =========================
    // DADOS
    // =========================
    public List<T> Items { get; set; } = new();

    // =========================
    // TOTAL DE REGISTROS
    // =========================
    public int TotalItems { get; set; }

    // =========================
    // PAGINA ATUAL
    // =========================
    public int Page { get; set; }

    // =========================
    // TAMANHO DA PÁGINA
    // =========================
    public int PageSize { get; set; }
}