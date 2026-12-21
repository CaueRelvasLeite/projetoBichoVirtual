namespace BichoVirtual.Testes;

public class BichinhoTestes
{
    private static readonly DateTimeOffset Inicio = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    private static Bichinho NovoBichinho() => new("Rex", Especie.Cachorro, Inicio);

    [Fact]
    public void Novo_bichinho_comeca_saudavel_e_feliz()
    {
        var rex = NovoBichinho();

        Assert.True(rex.EstaVivo);
        Assert.Equal(100, rex.Saude);
        Assert.Equal(Humor.Feliz, rex.Humor);
        Assert.False(rex.Dormindo);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("A")]
    [InlineData("Um nome grande demais para um bichinho")]
    public void Nome_invalido_lanca_excecao(string nome)
    {
        Assert.Throws<ArgumentException>(() => new Bichinho(nome, Especie.Gato, Inicio));
    }

    [Fact]
    public void Nome_e_salvo_sem_espacos_nas_pontas()
    {
        var b = new Bichinho("  Mimi  ", Especie.Gato, Inicio);
        Assert.Equal("Mimi", b.Nome);
    }

    [Fact]
    public void Alimentar_aumenta_saciedade_sem_passar_de_100()
    {
        var rex = NovoBichinho();

        var resultado = rex.Alimentar(Comida.Racao);

        Assert.True(resultado.Sucesso);
        Assert.Equal(100, rex.Saciedade); // 80 + 35 => limitado a 100
    }

    [Fact]
    public void Bichinho_cheio_recusa_comida()
    {
        var rex = NovoBichinho();
        rex.Alimentar(Comida.Racao);

        var resultado = rex.Alimentar(Comida.Racao);

        Assert.False(resultado.Sucesso);
        Assert.Contains("cheio", resultado.Mensagem);
    }

    [Fact]
    public void Brincar_gasta_energia_e_aumenta_felicidade()
    {
        var rex = NovoBichinho();

        var resultado = rex.Brincar();

        Assert.True(resultado.Sucesso);
        Assert.Equal(100, rex.Felicidade);
        Assert.Equal(65, rex.Energia);
        Assert.Equal(70, rex.Higiene);
    }

    [Fact]
    public void Nao_brinca_quando_esta_cansado()
    {
        var rex = NovoBichinho();
        for (var i = 0; i < 5; i++) rex.Brincar(); // 80 -> 5 de energia (5ª falha)

        var resultado = rex.Brincar();

        Assert.False(resultado.Sucesso);
        Assert.Contains("cansado", resultado.Mensagem);
    }

    [Fact]
    public void Dormindo_nao_aceita_outras_acoes()
    {
        var rex = NovoBichinho();
        Assert.True(rex.Dormir().Sucesso);

        Assert.False(rex.Alimentar(Comida.Petisco).Sucesso);
        Assert.False(rex.Brincar().Sucesso);
        Assert.False(rex.DarBanho().Sucesso);
        Assert.True(rex.Acordar().Sucesso);
    }

    [Fact]
    public void Tempo_passando_diminui_atributos()
    {
        var rex = NovoBichinho();

        rex.PassarTempo(TimeSpan.FromHours(2));

        Assert.Equal(60, rex.Saciedade, precision: 6);
        Assert.Equal(70, rex.Higiene, precision: 6);
        Assert.Equal(68, rex.Felicidade, precision: 6);
        Assert.Equal(64, rex.Energia, precision: 6);
        Assert.Equal(TimeSpan.FromHours(2), rex.Idade);
    }

    [Fact]
    public void Dormir_recupera_energia_e_acorda_sozinho()
    {
        var rex = NovoBichinho();
        rex.Dormir();

        // 80 de energia + 25/h => chega a 100 em ~48 min e acorda.
        // Nos 12 min restantes, acordado, gasta um pouquinho.
        rex.PassarTempo(TimeSpan.FromHours(1));

        Assert.False(rex.Dormindo);
        Assert.InRange(rex.Energia, 98, 99);
    }

    [Fact]
    public void Abandono_prolongado_mata_o_bichinho_e_dispara_evento()
    {
        var rex = NovoBichinho();
        BichinhoMorreuEventArgs? evento = null;
        rex.Morreu += (_, e) => evento = e;

        rex.PassarTempo(TimeSpan.FromDays(3));

        Assert.False(rex.EstaVivo);
        Assert.Equal(Humor.Morto, rex.Humor);
        Assert.NotNull(evento);
        Assert.Equal("Rex", evento.Nome);
        Assert.True(evento.Idade < TimeSpan.FromDays(3)); // morreu antes do fim
        Assert.False(rex.Brincar().Sucesso);
    }

    [Fact]
    public void AtualizarAte_ignora_datas_no_passado()
    {
        var rex = NovoBichinho();

        rex.AtualizarAte(Inicio.AddHours(-5));

        Assert.Equal(TimeSpan.Zero, rex.Idade);
    }

    [Fact]
    public void Snapshot_ida_e_volta_preserva_estado()
    {
        var rex = NovoBichinho();
        rex.Brincar();
        rex.PassarTempo(TimeSpan.FromMinutes(90));

        var copia = Bichinho.Restaurar(rex.ParaDados());

        Assert.Equal(rex.ParaDados(), copia.ParaDados()); // igualdade de record
    }

    [Theory]
    [InlineData(Acao.Alimentar, false)] // saciedade 80 < 95 => come
    [InlineData(Acao.Medicar, true)]    // saúde 100 => não precisa
    [InlineData(Acao.Acordar, true)]    // já acordado
    public void Executar_por_enum_respeita_regras(Acao acao, bool deveFalhar)
    {
        var rex = NovoBichinho();
        Assert.Equal(!deveFalhar, rex.Executar(acao).Sucesso);
    }
}
