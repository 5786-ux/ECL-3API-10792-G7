using GestaoRequisicoes.Models;
using Microsoft.EntityFrameworkCore;

namespace GestaoRequisicoes.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Recurso> Recursos { get; set; }
    public DbSet<Requisitante> Requisitantes { get; set; }
    public DbSet<Requisicao> Requisicoes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Recurso>()
            .HasIndex(r => r.Codigo)
            .IsUnique();

        modelBuilder.Entity<Requisitante>()
            .HasIndex(r => r.Email)
            .IsUnique();

        modelBuilder.Entity<Requisicao>()
            .HasOne(r => r.Recurso)
            .WithMany()
            .HasForeignKey(r => r.RecursoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Requisicao>()
            .HasOne(r => r.Requisitante)
            .WithMany()
            .HasForeignKey(r => r.RequisitanteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}