using BichoVirtual.Dominio;
using Microsoft.EntityFrameworkCore;

namespace BichoVirtual.Infraestrutura.Dados;

/// <summary>Repositório usando Entity Framework Core (SQLite, SQL Server, PostgreSQL...).</summary>
public sealed class EfBichinhoRepositorio(BichoVirtualDbContext contexto) : IBichinhoRepositorio
{
    public Task<Bichinho?> ObterAsync(Guid id, CancellationToken ct = default) =>
        contexto.Bichinhos.FirstOrDefaultAsync(b => b.Id == id, ct);

    public async Task<IReadOnlyList<Bichinho>> ListarAsync(CancellationToken ct = default) =>
        await contexto.Bichinhos.OrderBy(b => b.Nome).ToListAsync(ct);

    public async Task AdicionarAsync(Bichinho bichinho, CancellationToken ct = default)
    {
        contexto.Bichinhos.Add(bichinho);
        await contexto.SaveChangesAsync(ct);
    }

    public async Task AtualizarAsync(Bichinho bichinho, CancellationToken ct = default)
    {
        // Se a entidade veio deste contexto ela já está sendo rastreada;
        // caso contrário, anexamos e marcamos como modificada.
        if (contexto.Entry(bichinho).State == EntityState.Detached)
            contexto.Bichinhos.Update(bichinho);

        await contexto.SaveChangesAsync(ct);
    }

    public async Task<bool> RemoverAsync(Guid id, CancellationToken ct = default) =>
        await contexto.Bichinhos.Where(b => b.Id == id).ExecuteDeleteAsync(ct) > 0;
}
