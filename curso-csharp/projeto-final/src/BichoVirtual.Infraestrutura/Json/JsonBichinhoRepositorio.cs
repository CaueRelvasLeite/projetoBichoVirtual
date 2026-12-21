using System.Text.Json;
using System.Text.Json.Serialization;
using BichoVirtual.Dominio;

namespace BichoVirtual.Infraestrutura.Json;

/// <summary>
/// Repositório que guarda todos os bichinhos num arquivo JSON.
/// Ideal para o app de console: simples e sem banco de dados.
/// </summary>
public sealed class JsonBichinhoRepositorio(string caminhoArquivo) : IBichinhoRepositorio
{
    private static readonly JsonSerializerOptions Opcoes = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    // Garante que só uma operação por vez mexa no arquivo.
    private readonly SemaphoreSlim _trava = new(1, 1);

    public async Task<Bichinho?> ObterAsync(Guid id, CancellationToken ct = default)
    {
        var todos = await LerAsync(ct);
        var dados = todos.FirstOrDefault(d => d.Id == id);
        return dados is null ? null : Bichinho.Restaurar(dados);
    }

    public async Task<IReadOnlyList<Bichinho>> ListarAsync(CancellationToken ct = default)
    {
        var todos = await LerAsync(ct);
        return todos.Select(Bichinho.Restaurar).ToList();
    }

    public Task AdicionarAsync(Bichinho bichinho, CancellationToken ct = default) =>
        ModificarAsync(lista =>
        {
            if (lista.Any(d => d.Id == bichinho.Id))
                throw new InvalidOperationException($"Já existe um bichinho com o id {bichinho.Id}.");
            lista.Add(bichinho.ParaDados());
            return true;
        }, ct);

    public Task AtualizarAsync(Bichinho bichinho, CancellationToken ct = default) =>
        ModificarAsync(lista =>
        {
            var indice = lista.FindIndex(d => d.Id == bichinho.Id);
            if (indice < 0) throw new KeyNotFoundException($"Bichinho {bichinho.Id} não encontrado.");
            lista[indice] = bichinho.ParaDados();
            return true;
        }, ct);

    public Task<bool> RemoverAsync(Guid id, CancellationToken ct = default) =>
        ModificarAsync(lista => lista.RemoveAll(d => d.Id == id) > 0, ct);

    private async Task<T> ModificarAsync<T>(Func<List<BichinhoDados>, T> alteracao, CancellationToken ct)
    {
        await _trava.WaitAsync(ct);
        try
        {
            var lista = await LerSemTravaAsync(ct);
            var retorno = alteracao(lista);
            await EscreverAsync(lista, ct);
            return retorno;
        }
        finally
        {
            _trava.Release();
        }
    }

    private async Task<List<BichinhoDados>> LerAsync(CancellationToken ct)
    {
        await _trava.WaitAsync(ct);
        try { return await LerSemTravaAsync(ct); }
        finally { _trava.Release(); }
    }

    private async Task<List<BichinhoDados>> LerSemTravaAsync(CancellationToken ct)
    {
        if (!File.Exists(caminhoArquivo)) return [];

        await using var fluxo = File.OpenRead(caminhoArquivo);
        return await JsonSerializer.DeserializeAsync<List<BichinhoDados>>(fluxo, Opcoes, ct) ?? [];
    }

    private async Task EscreverAsync(List<BichinhoDados> lista, CancellationToken ct)
    {
        var pasta = Path.GetDirectoryName(Path.GetFullPath(caminhoArquivo));
        if (!string.IsNullOrEmpty(pasta)) Directory.CreateDirectory(pasta);

        // Escreve num arquivo temporário e depois troca: se o programa cair
        // no meio da escrita, o arquivo original não fica corrompido.
        var temporario = caminhoArquivo + ".tmp";
        await using (var fluxo = File.Create(temporario))
        {
            await JsonSerializer.SerializeAsync(fluxo, lista, Opcoes, ct);
        }
        File.Move(temporario, caminhoArquivo, overwrite: true);
    }
}
