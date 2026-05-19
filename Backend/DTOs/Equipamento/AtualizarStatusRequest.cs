using Backend.Models;

namespace Backend.DTOs.Equipamento;

public class AtualizarStatusRequest
{
    public StatusEquipamento NovoStatus { get; set; }
}