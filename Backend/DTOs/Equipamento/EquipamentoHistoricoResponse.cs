namespace Backend.DTOs.Equipamento;

public class EquipamentoHistoricoResponse
{
    public string Acao { get; set; } = string.Empty;
    public string? ValorAnterior { get; set; }
    public string? ValorNovo { get; set; }
    public string? Usuario { get; set; }
    public DateTime DataAlteracao { get; set; }
}