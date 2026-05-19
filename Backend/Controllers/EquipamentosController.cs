using Backend.DTOs.Equipamento;
using Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class EquipamentosController : ControllerBase
{
    private readonly IEquipamentoService _service;

    public EquipamentosController(IEquipamentoService service)
    {
        _service = service;
    }

    // ======================
    // LISTAR
    // ======================
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] FiltroEquipamentoRequest request)
    {
        var result = await _service.ListarAsync(request);
        return Ok(result);
    }

    // ======================
    // BUSCAR POR ID
    // ======================
    [HttpGet("{id}")]
    public async Task<IActionResult> BuscarPorId(Guid id)
    {
        var result = await _service.BuscarPorIdAsync(id);

        if (result == null)
            return NotFound(new { mensagem = "Equipamento não encontrado" });

        return Ok(result);
    }

    // ======================
    // CRIAR
    // ======================
    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarEquipamentoRequest request)
    {
        try
        {
            var result = await _service.CriarAsync(request);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
        catch (Exception)
        {
            return StatusCode(500, new
            {
                mensagem = "Erro interno"
            });
        }
    }

    // ======================
    // ATUALIZAR
    // ======================
    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(
        Guid id,
        [FromBody] AtualizarEquipamentoRequest request)
    {
        var result = await _service.AtualizarAsync(id, request);

        if (result == null)
            return NotFound(new { mensagem = "Equipamento não encontrado" });

        return Ok(result);
    }

    // ======================
    // STATUS
    // ======================
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> AtualizarStatus(
        Guid id,
        [FromBody] AtualizarStatusRequest request)
    {
        try
        {
            var result = await _service.AtualizarStatusAsync(id, request);

            if (!result)
            {
                return NotFound(new
                {
                    mensagem = "Equipamento não encontrado"
                });
            }

            return Ok(new
            {
                mensagem = "Status atualizado com sucesso"
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
        catch (Exception)
        {
            return StatusCode(500, new
            {
                mensagem = "Erro interno"
            });
        }
    }

    // ======================
    // RESPONSÁVEL
    // ======================
    [HttpPatch("{id}/responsavel")]
    public async Task<IActionResult> TransferirResponsavel(
        Guid id,
        [FromBody] TransferirResponsavelRequest request)
    {
        try
        {
            var result = await _service.TransferirResponsavelAsync(id, request);

            if (!result)
            {
                return NotFound(new
                {
                    mensagem = "Equipamento não encontrado"
                });
            }

            return Ok(new
            {
                mensagem = "Responsável atualizado com sucesso"
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
        catch (Exception)
        {
            return StatusCode(500, new
            {
                mensagem = "Erro interno"
            });
        }
    }

    // ======================
    // REMOVER
    // ======================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Remover(Guid id)
    {
        var result = await _service.RemoverAsync(id);

        if (!result)
            return NotFound(new { mensagem = "Equipamento não encontrado" });

        return NoContent();
    }

    // ======================
    // GARANTIA EXPIRANDO
    // ======================
    [HttpGet("garantia-expirando")]
    public async Task<IActionResult> GarantiaExpirando()
    {
        var result = await _service.GarantiaExpirandoAsync();
        return Ok(result);
    }

    // ======================
    // HISTÓRICO
    // ======================
    [HttpGet("{id}/historico")]
    public async Task<IActionResult> Historico(Guid id)
    {
        var result = await _service.ObterHistoricoAsync(id);
        return Ok(result);
    }
}