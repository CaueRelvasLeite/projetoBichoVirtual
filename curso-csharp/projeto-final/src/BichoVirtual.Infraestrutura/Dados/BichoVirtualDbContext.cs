using BichoVirtual.Dominio;
using Microsoft.EntityFrameworkCore;

namespace BichoVirtual.Infraestrutura.Dados;

/// <summary>Contexto do Entity Framework Core: a "ponte" entre objetos e tabelas.</summary>
public sealed class BichoVirtualDbContext(DbContextOptions<BichoVirtualDbContext> options)
    : DbContext(options)
{
    public DbSet<Bichinho> Bichinhos => Set<Bichinho>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var bichinho = modelBuilder.Entity<Bichinho>();

        bichinho.ToTable("Bichinhos");
        bichinho.HasKey(b => b.Id);
        bichinho.Property(b => b.Id).ValueGeneratedNever();
        bichinho.Property(b => b.Nome)
            .HasMaxLength(Bichinho.TamanhoMaximoNome)
            .IsRequired();
        bichinho.Property(b => b.Especie)
            .HasConversion<string>()
            .HasMaxLength(20);

        // Propriedades calculadas não viram colunas.
        bichinho.Ignore(b => b.Humor);
        bichinho.Ignore(b => b.EstaVivo);
    }
}
