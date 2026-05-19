namespace Backend.Models;

public class EquipamentoHistorico
{
    public Guid Id { get; set; }

    public Guid EquipamentoId { get; set; }

    public string Acao { get; set; } = string.Empty;
    // Ex: "STATUS_ALTERADO", "RESPONSAVEL_TROCADO"

    public string? ValorAnterior { get; set; }
    public string? ValorNovo { get; set; }

    public DateTime DataAlteracao { get; set; } = DateTime.UtcNow;

    public string? Usuario { get; set; } // email ou nome do usuário
}