using Backend.Data;
using Backend.Models;
using Microsoft.EntityFrameworkCore;


namespace Backend.Repositories;

public class EquipamentoRepository : IEquipamentoRepository
{
    private readonly AppDbContext _context;

    public EquipamentoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Equipamento>> ListarAsync()
    {
        return await _context.Equipamentos.ToListAsync();
    }

    public async Task<Equipamento?> BuscarPorIdAsync(Guid id)
    {
        return await _context.Equipamentos
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Equipamento?> BuscarPorNumeroSerieAsync(string numeroSerie)
    {
        return await _context.Equipamentos
            .FirstOrDefaultAsync(x => x.NumeroSerie == numeroSerie);
    }

    public async Task CriarAsync(Equipamento equipamento)
    {
        await _context.Equipamentos.AddAsync(equipamento);
    }

    public Task AtualizarAsync(Equipamento equipamento)
    {
        _context.Equipamentos.Update(equipamento);

        return Task.CompletedTask;
    }

    public Task RemoverAsync(Equipamento equipamento)
    {
        _context.Equipamentos.Remove(equipamento);

        return Task.CompletedTask;
    }

    public async Task SalvarAlteracoesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<List<EquipamentoHistorico>> ObterPorEquipamentoIdAsync(Guid equipamentoId)
    {
        return await _context.EquipamentoHistoricos
            .Where(x => x.EquipamentoId == equipamentoId)
            .ToListAsync();
    }
}