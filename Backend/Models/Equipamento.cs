using System.ComponentModel.DataAnnotations;

namespace Backend.Models;

public class Equipamento
{
    public Guid Id { get; set; }

    [Required]
    public string Nome { get; set; } = string.Empty;

    [Required]
    public string Tipo { get; set; } = string.Empty;

    [Required]
    public string Modelo { get; set; } = string.Empty;

    [Required]
    public string Fabricante { get; set; } = string.Empty;

    [Required]
    public string NumeroSerie { get; set; } = string.Empty;

    public StatusEquipamento Status { get; set; }

    public string? ResponsavelAtual { get; set; }

    public DateTime DataAquisicao { get; set; }

    public DateTime? DataGarantiaExpiracao { get; set; }

    public DateTime? ProximaManutencao { get; set; }

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}