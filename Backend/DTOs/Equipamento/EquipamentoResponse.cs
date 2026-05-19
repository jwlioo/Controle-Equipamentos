using Backend.Models;

namespace Backend.DTOs.Equipamento;

public class EquipamentoResponse
{
    public Guid Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Tipo { get; set; } = string.Empty;

    public string Modelo { get; set; } = string.Empty;

    public string Fabricante { get; set; } = string.Empty;

    public string NumeroSerie { get; set; } = string.Empty;

    public StatusEquipamento Status { get; set; }

    public string? ResponsavelAtual { get; set; }

    public DateTime DataAquisicao { get; set; }

    public DateTime? DataGarantiaExpiracao { get; set; }

    public DateTime? ProximaManutencao { get; set; }

    public int? GarantiaExpirandoEmDias { get; set; }
}