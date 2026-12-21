namespace BichoVirtual.Dominio.Servicos;

/// <summary>
/// Serviço de aplicação: orquestra repositório + relógio + regras do domínio.
/// Recebe as dependências pelo construtor (Injeção de Dependência), o que
/// permite trocar o relógio real por um falso nos testes.
/// </summary>
public sealed class CuidadorDeBichinhos(IBichinhoRepositorio repositorio, TimeProvider relogio)
{
    public async Task<Bichinho> AdotarAsync(string nome, Especie especie, CancellationToken ct = default)
    {
        var bichinho = new Bichinho(nome, especie, relogio.GetUtcNow());
        await repositorio.AdicionarAsync(bichinho, ct);
        return bichinho;
    }

    /// <summary>Busca o bichinho já com o tempo atualizado até "agora".</summary>
    public async Task<Bichinho?> ObterAsync(Guid id, CancellationToken ct = default)
    {
        var bichinho = await repositorio.ObterAsync(id, ct);
        if (bichinho is null) return null;

        bichinho.AtualizarAte(relogio.GetUtcNow());
        await repositorio.AtualizarAsync(bichinho, ct);
        return bichinho;
    }

    public async Task<IReadOnlyList<Bichinho>> ListarAsync(CancellationToken ct = default)
    {
        var agora = relogio.GetUtcNow();
        var todos = await repositorio.ListarAsync(ct);
        foreach (var bichinho in todos)
        {
            bichinho.AtualizarAte(agora);
            await repositorio.AtualizarAsync(bichinho, ct);
        }
        return todos;
    }

    /// <summary>Executa uma ação. Retorna null se o bichinho não existir.</summary>
    public async Task<(Bichinho Bichinho, Resultado Resultado)?> ExecutarAsync(
        Guid id, Acao acao, CancellationToken ct = default)
    {
        var bichinho = await ObterAsync(id, ct);
        if (bichinho is null) return null;

        var resultado = bichinho.Executar(acao);
        if (resultado.Sucesso) await repositorio.AtualizarAsync(bichinho, ct);
        return (bichinho, resultado);
    }

    public Task<bool> AbandonarAsync(Guid id, CancellationToken ct = default) =>
        repositorio.RemoverAsync(id, ct);
}
