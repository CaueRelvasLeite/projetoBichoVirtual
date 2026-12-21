using System.Collections.Concurrent;
using BichoVirtual.Dominio;

namespace BichoVirtual.Infraestrutura.Memoria;

/// <summary>Repositório em memória: útil para testes e protótipos.</summary>
public sealed class MemoriaBichinhoRepositorio : IBichinhoRepositorio
{
    private readonly ConcurrentDictionary<Guid, BichinhoDados> _itens = new();

    public Task<Bichinho?> ObterAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(_itens.TryGetValue(id, out var dados) ? Bichinho.Restaurar(dados) : null);

    public Task<IReadOnlyList<Bichinho>> ListarAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Bichinho>>(_itens.Values.Select(Bichinho.Restaurar).ToList());

    public Task AdicionarAsync(Bichinho bichinho, CancellationToken ct = default)
    {
        if (!_itens.TryAdd(bichinho.Id, bichinho.ParaDados()))
            throw new InvalidOperationException($"Já existe um bichinho com o id {bichinho.Id}.");
        return Task.CompletedTask;
    }

    public Task AtualizarAsync(Bichinho bichinho, CancellationToken ct = default)
    {
        _itens[bichinho.Id] = bichinho.ParaDados();
        return Task.CompletedTask;
    }

    public Task<bool> RemoverAsync(Guid id, CancellationToken ct = default) =>
        Task.FromResult(_itens.TryRemove(id, out _));
}
