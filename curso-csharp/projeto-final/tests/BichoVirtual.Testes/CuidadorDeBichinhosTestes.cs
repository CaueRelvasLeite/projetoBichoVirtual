using BichoVirtual.Dominio.Servicos;
using BichoVirtual.Infraestrutura.Memoria;
using Microsoft.Extensions.Time.Testing;

namespace BichoVirtual.Testes;

public class CuidadorDeBichinhosTestes
{
    // FakeTimeProvider: um relógio que só anda quando mandamos.
    private readonly FakeTimeProvider _relogio = new(new DateTimeOffset(2026, 1, 1, 8, 0, 0, TimeSpan.Zero));
    private readonly MemoriaBichinhoRepositorio _repositorio = new();
    private readonly CuidadorDeBichinhos _cuidador;

    public CuidadorDeBichinhosTestes() => _cuidador = new CuidadorDeBichinhos(_repositorio, _relogio);

    [Fact]
    public async Task Adotar_salva_no_repositorio()
    {
        var mimi = await _cuidador.AdotarAsync("Mimi", Especie.Gato);

        var salvo = await _repositorio.ObterAsync(mimi.Id);
        Assert.NotNull(salvo);
        Assert.Equal("Mimi", salvo.Nome);
    }

    [Fact]
    public async Task Obter_aplica_o_tempo_que_passou_desde_a_ultima_visita()
    {
        var mimi = await _cuidador.AdotarAsync("Mimi", Especie.Gato);

        _relogio.Advance(TimeSpan.FromHours(3));
        var depois = await _cuidador.ObterAsync(mimi.Id);

        Assert.NotNull(depois);
        Assert.Equal(TimeSpan.FromHours(3), depois.Idade);
        Assert.Equal(50, depois.Saciedade, precision: 6);
    }

    [Fact]
    public async Task Executar_acao_persiste_resultado()
    {
        var mimi = await _cuidador.AdotarAsync("Mimi", Especie.Gato);

        var resposta = await _cuidador.ExecutarAsync(mimi.Id, Acao.Brincar);

        Assert.NotNull(resposta);
        Assert.True(resposta.Value.Resultado.Sucesso);
        var salvo = await _repositorio.ObterAsync(mimi.Id);
        Assert.Equal(100, salvo!.Felicidade);
    }

    [Fact]
    public async Task Executar_em_bichinho_inexistente_retorna_null()
    {
        Assert.Null(await _cuidador.ExecutarAsync(Guid.NewGuid(), Acao.Brincar));
    }

    [Fact]
    public async Task Abandonar_remove()
    {
        var mimi = await _cuidador.AdotarAsync("Mimi", Especie.Gato);

        Assert.True(await _cuidador.AbandonarAsync(mimi.Id));
        Assert.Empty(await _cuidador.ListarAsync());
    }
}
