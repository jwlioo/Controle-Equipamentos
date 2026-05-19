using Backend.DTOs.Equipamento;
using Backend.Models;
using Backend.Repositories;

namespace Backend.Services;

public class EquipamentoService : IEquipamentoService
{
    private readonly IEquipamentoRepository _repository;
    private readonly IEquipamentoHistoricoRepository _histRepo;
    private readonly IHttpContextAccessor _http;

    public EquipamentoService(
        IEquipamentoRepository repository,
        IEquipamentoHistoricoRepository histRepo,
        IHttpContextAccessor http)
    {
        _repository = repository;
        _histRepo = histRepo;
        _http = http;
    }

    // =========================
    // USUÁRIO LOGADO
    // =========================
    private string UsuarioLogado()
    {
        return _http.HttpContext?.User?.Identity?.Name ?? "anon";
    }

    // =========================
    // LISTAR (FILTROS + PAGINAÇÃO)
    // =========================
    public async Task<PagedResult<EquipamentoResponse>> ListarAsync(FiltroEquipamentoRequest request)
    {
        var equipamentos = await _repository.ListarAsync();

        // FILTROS
        if (!string.IsNullOrEmpty(request.Tipo))
            equipamentos = equipamentos.Where(x => x.Tipo == request.Tipo).ToList();

        if (request.Status.HasValue)
            equipamentos = equipamentos.Where(x => x.Status == request.Status).ToList();

        if (!string.IsNullOrEmpty(request.Responsavel))
            equipamentos = equipamentos.Where(x => x.ResponsavelAtual == request.Responsavel).ToList();

        var total = equipamentos.Count;

        var items = equipamentos
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(MapearResponse)
            .ToList();

        return new PagedResult<EquipamentoResponse>
        {
            Items = items,
            TotalItems = total,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }

    // =========================
    // BUSCAR POR ID
    // =========================
    public async Task<EquipamentoResponse?> BuscarPorIdAsync(Guid id)
    {
        var equipamento = await _repository.BuscarPorIdAsync(id);

        if (equipamento == null)
            return null;

        return MapearResponse(equipamento);
    }

    // =========================
    // CRIAR
    // =========================
    public async Task<EquipamentoResponse> CriarAsync(CriarEquipamentoRequest request)
    {
        var existe = await _repository.BuscarPorNumeroSerieAsync(request.NumeroSerie);

        if (existe != null)
            throw new InvalidOperationException("Número de série já cadastrado");

        var equipamento = new Equipamento
        {
            Id = Guid.NewGuid(),
            Nome = request.Nome,
            Tipo = request.Tipo,
            Modelo = request.Modelo,
            Fabricante = request.Fabricante,
            NumeroSerie = request.NumeroSerie,
            ResponsavelAtual = request.ResponsavelAtual,
            DataAquisicao = request.DataAquisicao,
            DataGarantiaExpiracao = request.DataGarantiaExpiracao,
            ProximaManutencao = request.ProximaManutencao,
            Status = StatusEquipamento.Ativo,
            CriadoEm = DateTime.UtcNow
        };

        await _repository.CriarAsync(equipamento);

        await _histRepo.AdicionarAsync(new EquipamentoHistorico
        {
            Id = Guid.NewGuid(),
            EquipamentoId = equipamento.Id,
            Acao = "CRIADO",
            ValorNovo = equipamento.Nome,
            Usuario = UsuarioLogado(),
            DataAlteracao = DateTime.UtcNow
        });

        await _repository.SalvarAlteracoesAsync();

        return MapearResponse(equipamento);
    }

    // =========================
    // ATUALIZAR
    // =========================
    public async Task<EquipamentoResponse?> AtualizarAsync(Guid id, AtualizarEquipamentoRequest request)
    {
        var equipamento = await _repository.BuscarPorIdAsync(id);

        if (equipamento == null)
            return null;

        equipamento.Nome = request.Nome;
        equipamento.Tipo = request.Tipo;
        equipamento.Modelo = request.Modelo;
        equipamento.Fabricante = request.Fabricante;
        equipamento.ResponsavelAtual = request.ResponsavelAtual;
        equipamento.DataAquisicao = request.DataAquisicao;
        equipamento.DataGarantiaExpiracao = request.DataGarantiaExpiracao;
        equipamento.ProximaManutencao = request.ProximaManutencao;

        await _repository.AtualizarAsync(equipamento);
        await _repository.SalvarAlteracoesAsync();

        return MapearResponse(equipamento);
    }

    // =========================
    // STATUS
    // =========================
    public async Task<bool> AtualizarStatusAsync(Guid id, AtualizarStatusRequest request)
    {
        var equipamento = await _repository.BuscarPorIdAsync(id);

        if (equipamento == null)
            return false;

        var anterior = equipamento.Status;

        if (!TransicaoValida(anterior, request.NovoStatus))
        {
            throw new InvalidOperationException(
                $"Transição inválida de {anterior} para {request.NovoStatus}"
            );
        }

        equipamento.Status = request.NovoStatus;

        if (request.NovoStatus == StatusEquipamento.Descartado)
            equipamento.ResponsavelAtual = null;

        await _repository.AtualizarAsync(equipamento);

        await _histRepo.AdicionarAsync(new EquipamentoHistorico
        {
            Id = Guid.NewGuid(),
            EquipamentoId = equipamento.Id,
            Acao = "STATUS_ALTERADO",
            ValorAnterior = anterior.ToString(),
            ValorNovo = request.NovoStatus.ToString(),
            Usuario = UsuarioLogado(),
            DataAlteracao = DateTime.UtcNow
        });

        await _repository.SalvarAlteracoesAsync();

        return true;
    }

    // =========================
    // RESPONSÁVEL
    // =========================
    public async Task<bool> TransferirResponsavelAsync(Guid id, TransferirResponsavelRequest request)
    {
        var equipamento = await _repository.BuscarPorIdAsync(id);

        if (equipamento == null)
            return false;

        if (equipamento.Status == StatusEquipamento.Descartado)
        {
            throw new InvalidOperationException(
                "Equipamento descartado não pode ter responsável"
            );
        }

        var anterior = equipamento.ResponsavelAtual;

        equipamento.ResponsavelAtual = request.Responsavel;

        await _repository.AtualizarAsync(equipamento);

        await _histRepo.AdicionarAsync(new EquipamentoHistorico
        {
            Id = Guid.NewGuid(),
            EquipamentoId = equipamento.Id,
            Acao = "RESPONSAVEL_TROCADO",
            ValorAnterior = anterior,
            ValorNovo = request.Responsavel,
            Usuario = UsuarioLogado(),
            DataAlteracao = DateTime.UtcNow
        });

        await _repository.SalvarAlteracoesAsync();

        return true;
    }

    // =========================
    // REMOVER
    // =========================
    public async Task<bool> RemoverAsync(Guid id)
    {
        var equipamento = await _repository.BuscarPorIdAsync(id);

        if (equipamento == null)
            return false;

        await _repository.RemoverAsync(equipamento);
        await _repository.SalvarAlteracoesAsync();

        return true;
    }

    // =========================
    // GARANTIA
    // =========================
    public async Task<List<EquipamentoResponse>> GarantiaExpirandoAsync()
    {
        var equipamentos = await _repository.ListarAsync();

        return equipamentos
            .Where(x =>
                x.DataGarantiaExpiracao.HasValue &&
                x.DataGarantiaExpiracao.Value <= DateTime.UtcNow.AddDays(30))
            .Select(MapearResponse)
            .ToList();
    }

    // =========================
    // REGRAS DE TRANSIÇÃO
    // =========================
    private bool TransicaoValida(StatusEquipamento atual, StatusEquipamento novo)
    {
        // Permite registros antigos/populados incorretamente
        if ((int)atual == 0)
            return true;

        return atual switch
        {
            StatusEquipamento.Ativo =>
                novo == StatusEquipamento.EmManutencao ||
                novo == StatusEquipamento.Inativo ||
                novo == StatusEquipamento.Descartado,

            StatusEquipamento.EmManutencao =>
                novo == StatusEquipamento.Ativo ||
                novo == StatusEquipamento.Descartado,

            StatusEquipamento.Inativo =>
                novo == StatusEquipamento.Ativo ||
                novo == StatusEquipamento.Descartado,

            StatusEquipamento.Descartado => false,

            _ => false
        };
    }

    // =========================
    // MAPEAMENTO
    // =========================
    private EquipamentoResponse MapearResponse(Equipamento equipamento)
    {
        int? garantiaDias = null;

        if (equipamento.DataGarantiaExpiracao.HasValue)
        {
            garantiaDias =
                (equipamento.DataGarantiaExpiracao.Value - DateTime.UtcNow).Days;
        }

        return new EquipamentoResponse
        {
            Id = equipamento.Id,
            Nome = equipamento.Nome,
            Tipo = equipamento.Tipo,
            Modelo = equipamento.Modelo,
            Fabricante = equipamento.Fabricante,
            NumeroSerie = equipamento.NumeroSerie,
            Status = equipamento.Status,
            ResponsavelAtual = equipamento.ResponsavelAtual,
            DataAquisicao = equipamento.DataAquisicao,
            DataGarantiaExpiracao = equipamento.DataGarantiaExpiracao,
            ProximaManutencao = equipamento.ProximaManutencao,
            GarantiaExpirandoEmDias = garantiaDias
        };
    }

    // =========================
    // HISTÓRICO
    // =========================
    public async Task<List<EquipamentoHistoricoResponse>> ObterHistoricoAsync(Guid id)
    {
        var historico = await _histRepo.ObterPorEquipamentoIdAsync(id);

        return historico
            .OrderByDescending(x => x.DataAlteracao)
            .Select(x => new EquipamentoHistoricoResponse
            {
                Acao = x.Acao,
                ValorAnterior = x.ValorAnterior,
                ValorNovo = x.ValorNovo,
                Usuario = x.Usuario,
                DataAlteracao = x.DataAlteracao
            })
            .ToList();
    }
}