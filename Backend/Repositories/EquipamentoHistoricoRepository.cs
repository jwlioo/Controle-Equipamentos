using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.Models;

namespace Backend.Repositories;

public class EquipamentoHistoricoRepository : IEquipamentoHistoricoRepository
{
    private readonly AppDbContext _context;

    public EquipamentoHistoricoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(EquipamentoHistorico historico)
    {
        _context.EquipamentoHistoricos.Add(historico);
        await _context.SaveChangesAsync();
    }

    public async Task<List<EquipamentoHistorico>> ObterPorEquipamentoIdAsync(Guid equipamentoId)
    {
        return await _context.EquipamentoHistoricos
            .Where(x => x.EquipamentoId == equipamentoId)
            .OrderByDescending(x => x.DataAlteracao)
            .ToListAsync();
    }
}