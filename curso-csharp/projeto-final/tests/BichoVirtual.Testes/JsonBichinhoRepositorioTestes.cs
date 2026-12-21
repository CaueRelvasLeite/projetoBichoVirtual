using BichoVirtual.Infraestrutura.Json;

namespace BichoVirtual.Testes;

public sealed class JsonBichinhoRepositorioTestes : IDisposable
{
    private readonly string _arquivo = Path.Combine(Path.GetTempPath(), $"bichos-{Guid.NewGuid()}.json");

    [Fact]
    public async Task Salva_e_carrega_do_disco()
    {
        var repo = new JsonBichinhoRepositorio(_arquivo);
        var b = new Bichinho("Faísca", Especie.Dragao, DateTimeOffset.UtcNow);
        b.Brincar();

        await repo.AdicionarAsync(b);

        // Uma nova instância lê o arquivo do zero.
        var outroRepo = new JsonBichinhoRepositorio(_arquivo);
        var carregado = await outroRepo.ObterAsync(b.Id);

        Assert.NotNull(carregado);
        Assert.Equal(b.ParaDados(), carregado.ParaDados());
        Assert.Contains("\"Dragao\"", await File.ReadAllTextAsync(_arquivo)); // enum como texto
    }

    [Fact]
    public async Task Arquivo_inexistente_retorna_lista_vazia()
    {
        var repo = new JsonBichinhoRepositorio(_arquivo);
        Assert.Empty(await repo.ListarAsync());
    }

    public void Dispose()
    {
        if (File.Exists(_arquivo)) File.Delete(_arquivo);
    }
}
