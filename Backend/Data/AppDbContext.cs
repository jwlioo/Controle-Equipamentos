using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Equipamento> Equipamentos { get; set; }
    public DbSet<EquipamentoHistorico> EquipamentoHistoricos { get; set; }
}