using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using BichoVirtual.Api;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace BichoVirtual.Testes;

/// <summary>
/// Testes de integração: sobem a API de verdade em memória e fazem
/// requisições HTTP reais contra ela, com um banco SQLite temporário.
/// </summary>
public sealed class ApiTestes : IClassFixture<ApiTestes.Fabrica>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _cliente;

    public ApiTestes(Fabrica fabrica) => _cliente = fabrica.CreateClient();

    [Fact]
    public async Task Fluxo_completo_adotar_agir_e_remover()
    {
        var criacao = await _cliente.PostAsJsonAsync("/bichinhos",
            new AdotarRequisicao("Bolinha", Especie.Coelho), Json);
        Assert.Equal(HttpStatusCode.Created, criacao.StatusCode);

        var criado = await criacao.Content.ReadFromJsonAsync<BichinhoResposta>(Json);
        Assert.NotNull(criado);
        Assert.Equal("Bolinha", criado.Nome);

        var acao = await _cliente.PostAsync($"/bichinhos/{criado.Id}/acoes/Brincar", null);
        Assert.Equal(HttpStatusCode.OK, acao.StatusCode);
        var corpo = await acao.Content.ReadFromJsonAsync<AcaoResposta>(Json);
        Assert.Equal(100, corpo!.Bichinho.Felicidade);

        var remocao = await _cliente.DeleteAsync($"/bichinhos/{criado.Id}");
        Assert.Equal(HttpStatusCode.NoContent, remocao.StatusCode);

        var busca = await _cliente.GetAsync($"/bichinhos/{criado.Id}");
        Assert.Equal(HttpStatusCode.NotFound, busca.StatusCode);
    }

    [Fact]
    public async Task Nome_invalido_retorna_400()
    {
        var resposta = await _cliente.PostAsJsonAsync("/bichinhos",
            new AdotarRequisicao("X", Especie.Gato), Json);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    [Fact]
    public async Task Acao_bloqueada_pela_regra_retorna_422()
    {
        var criacao = await _cliente.PostAsJsonAsync("/bichinhos",
            new AdotarRequisicao("Toddy", Especie.Cachorro), Json);
        var criado = await criacao.Content.ReadFromJsonAsync<BichinhoResposta>(Json);

        var resposta = await _cliente.PostAsync($"/bichinhos/{criado!.Id}/acoes/Medicar", null);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, resposta.StatusCode);
    }

    [Fact]
    public async Task Acao_em_bichinho_inexistente_retorna_404()
    {
        var resposta = await _cliente.PostAsync($"/bichinhos/{Guid.NewGuid()}/acoes/Brincar", null);

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    public sealed class Fabrica : WebApplicationFactory<Program>
    {
        private readonly string _banco = Path.Combine(Path.GetTempPath(), $"bicho-{Guid.NewGuid()}.db");

        protected override void ConfigureWebHost(IWebHostBuilder builder) =>
            builder.UseSetting("ConnectionStrings:BichoVirtual", $"Data Source={_banco}");

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            if (File.Exists(_banco)) File.Delete(_banco);
        }
    }
}
