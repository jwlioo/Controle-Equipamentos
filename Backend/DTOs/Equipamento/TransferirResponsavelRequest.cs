using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs.Equipamento;

public class TransferirResponsavelRequest
{
    [Required]
    public string Responsavel { get; set; } = string.Empty;
}