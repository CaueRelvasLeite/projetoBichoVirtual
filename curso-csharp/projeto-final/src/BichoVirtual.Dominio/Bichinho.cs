namespace BichoVirtual.Dominio;

/// <summary>
/// Entidade principal do jogo. Todos os atributos vão de 0 (péssimo) a 100 (ótimo).
/// Os setters são privados: a única forma de mudar o estado é pelas ações,
/// o que garante que as regras sempre sejam respeitadas (encapsulamento).
/// </summary>
public sealed class Bichinho
{
    public const double Minimo = 0;
    public const double Maximo = 100;
    public const int TamanhoMinimoNome = 2;
    public const int TamanhoMaximoNome = 20;

    // Taxas de variação por hora (quanto cada atributo cai/sobe com o tempo).
    private const double PerdaSaciedadePorHora = 10;
    private const double PerdaHigienePorHora = 5;
    private const double PerdaFelicidadePorHora = 6;
    private const double PerdaEnergiaPorHora = 8;
    private const double GanhoEnergiaDormindoPorHora = 25;
    private const double PerdaSaudeCriticaPorHora = 12;
    private const double GanhoSaudeBemCuidadoPorHora = 2;

    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public Especie Especie { get; private set; }
    public double Saciedade { get; private set; }
    public double Energia { get; private set; }
    public double Felicidade { get; private set; }
    public double Higiene { get; private set; }
    public double Saude { get; private set; }
    public bool Dormindo { get; private set; }
    public TimeSpan Idade { get; private set; }
    public DateTimeOffset NascidoEm { get; private set; }
    public DateTimeOffset UltimaAtualizacao { get; private set; }

    public bool EstaVivo => Saude > Minimo;

    /// <summary>Disparado uma única vez, quando a saúde chega a zero.</summary>
    public event EventHandler<BichinhoMorreuEventArgs>? Morreu;

    // Construtor vazio exigido pelo Entity Framework (privado: ninguém de fora usa).
    private Bichinho() { }

    public Bichinho(string nome, Especie especie, DateTimeOffset agora)
    {
        Nome = ValidarNome(nome);
        Especie = especie;
        Id = Guid.NewGuid();
        Saciedade = 80;
        Energia = 80;
        Felicidade = 80;
        Higiene = 80;
        Saude = Maximo;
        NascidoEm = agora;
        UltimaAtualizacao = agora;
    }

    public BichinhoDados ParaDados() => new(
        Id, Nome, Especie, Saciedade, Energia, Felicidade, Higiene, Saude,
        Dormindo, Idade, NascidoEm, UltimaAtualizacao);

    public static Bichinho Restaurar(BichinhoDados dados)
    {
        ArgumentNullException.ThrowIfNull(dados);
        return new Bichinho
        {
            Id = dados.Id,
            Nome = ValidarNome(dados.Nome),
            Especie = dados.Especie,
            Saciedade = Limitar(dados.Saciedade),
            Energia = Limitar(dados.Energia),
            Felicidade = Limitar(dados.Felicidade),
            Higiene = Limitar(dados.Higiene),
            Saude = Limitar(dados.Saude),
            Dormindo = dados.Dormindo,
            Idade = dados.Idade,
            NascidoEm = dados.NascidoEm,
            UltimaAtualizacao = dados.UltimaAtualizacao
        };
    }

    /// <summary>Humor derivado do estado atual (propriedade calculada).</summary>
    public Humor Humor => this switch
    {
        { EstaVivo: false } => Humor.Morto,
        { Saude: < 40 } => Humor.Doente,
        { Felicidade: < 25 } or { Saciedade: < 20 } => Humor.Triste,
        { Felicidade: < 50 } => Humor.Entediado,
        _ when Media >= 85 => Humor.Radiante,
        _ => Humor.Feliz
    };

    private double Media => (Saciedade + Energia + Felicidade + Higiene + Saude) / 5;

    public static string ValidarNome(string? nome)
    {
        var limpo = nome?.Trim() ?? string.Empty;
        if (limpo.Length is < TamanhoMinimoNome or > TamanhoMaximoNome)
        {
            throw new ArgumentException(
                $"O nome deve ter entre {TamanhoMinimoNome} e {TamanhoMaximoNome} caracteres.");
        }
        return limpo;
    }

    public void Renomear(string novoNome) => Nome = ValidarNome(novoNome);

    /// <summary>Executa uma ação a partir do enum (útil para menus e APIs).</summary>
    public Resultado Executar(Acao acao) => acao switch
    {
        Acao.Alimentar => Alimentar(Comida.Racao),
        Acao.Petiscar => Alimentar(Comida.Petisco),
        Acao.Brincar => Brincar(),
        Acao.DarBanho => DarBanho(),
        Acao.Dormir => Dormir(),
        Acao.Acordar => Acordar(),
        Acao.Medicar => Medicar(),
        _ => throw new ArgumentOutOfRangeException(nameof(acao), acao, "Ação desconhecida.")
    };

    public Resultado Alimentar(Comida comida)
    {
        ArgumentNullException.ThrowIfNull(comida);
        if (VerificarImpedimento() is { } impedimento) return impedimento;
        if (Saciedade >= 95) return Resultado.Falha($"{Nome} está cheio e recusou a {comida.Nome.ToLower()}.");

        Saciedade = Limitar(Saciedade + comida.Saciedade);
        Felicidade = Limitar(Felicidade + comida.Felicidade);
        Saude = Limitar(Saude + comida.Saude);
        return Resultado.Ok($"{Nome} comeu {comida.Nome.ToLower()}. Nham nham!");
    }

    public Resultado Brincar()
    {
        if (VerificarImpedimento() is { } impedimento) return impedimento;
        if (Energia < 15) return Resultado.Falha($"{Nome} está cansado demais para brincar.");
        if (Saciedade < 10) return Resultado.Falha($"{Nome} está com fome demais para brincar.");

        Felicidade = Limitar(Felicidade + 20);
        Energia = Limitar(Energia - 15);
        Higiene = Limitar(Higiene - 10);
        Saciedade = Limitar(Saciedade - 5);
        return Resultado.Ok($"{Nome} brincou e se divertiu muito!");
    }

    public Resultado DarBanho()
    {
        if (VerificarImpedimento() is { } impedimento) return impedimento;
        if (Higiene >= 90) return Resultado.Falha($"{Nome} já está limpinho.");

        Higiene = Maximo;
        Felicidade = Limitar(Felicidade - 5); // ninguém gosta muito de banho :)
        return Resultado.Ok($"{Nome} tomou banho e está cheiroso.");
    }

    public Resultado Dormir()
    {
        if (!EstaVivo) return Resultado.Falha($"{Nome} não está mais entre nós.");
        if (Dormindo) return Resultado.Falha($"{Nome} já está dormindo.");
        if (Energia >= 90) return Resultado.Falha($"{Nome} está sem sono.");

        Dormindo = true;
        return Resultado.Ok($"{Nome} foi dormir. Zzz...");
    }

    public Resultado Acordar()
    {
        if (!EstaVivo) return Resultado.Falha($"{Nome} não está mais entre nós.");
        if (!Dormindo) return Resultado.Falha($"{Nome} já está acordado.");

        Dormindo = false;
        return Resultado.Ok($"{Nome} acordou!");
    }

    public Resultado Medicar()
    {
        if (VerificarImpedimento() is { } impedimento) return impedimento;
        if (Saude >= 70) return Resultado.Falha($"{Nome} não precisa de remédio agora.");

        Saude = Limitar(Saude + 30);
        Felicidade = Limitar(Felicidade - 10);
        return Resultado.Ok($"{Nome} tomou o remédio e está se recuperando.");
    }

    /// <summary>Avança o relógio do bichinho até o instante informado.</summary>
    public void AtualizarAte(DateTimeOffset agora)
    {
        if (agora <= UltimaAtualizacao) return;
        PassarTempo(agora - UltimaAtualizacao);
        UltimaAtualizacao = agora;
    }

    /// <summary>
    /// Simula a passagem do tempo minuto a minuto. Simular em passos pequenos
    /// deixa as regras consistentes: se a saúde zerar no meio do caminho,
    /// o bichinho morre naquele momento, e não "no final".
    /// </summary>
    public void PassarTempo(TimeSpan duracao)
    {
        if (duracao < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(duracao), "A duração não pode ser negativa.");

        var passo = TimeSpan.FromMinutes(1);
        var restante = duracao;

        while (restante > TimeSpan.Zero && EstaVivo)
        {
            var atual = restante < passo ? restante : passo;
            AplicarPasso(atual.TotalHours);
            Idade += atual;
            restante -= atual;
        }
    }

    private void AplicarPasso(double horas)
    {
        Saciedade = Limitar(Saciedade - PerdaSaciedadePorHora * horas);
        Higiene = Limitar(Higiene - PerdaHigienePorHora * horas);
        Felicidade = Limitar(Felicidade - PerdaFelicidadePorHora * horas);

        if (Dormindo)
        {
            Energia = Limitar(Energia + GanhoEnergiaDormindoPorHora * horas);
            if (Energia >= Maximo) Dormindo = false; // acorda sozinho quando descansado
        }
        else
        {
            Energia = Limitar(Energia - PerdaEnergiaPorHora * horas);
        }

        var situacaoCritica = Saciedade <= Minimo || Higiene <= Minimo || Energia <= Minimo;
        var bemCuidado = Saciedade > 50 && Higiene > 50 && Felicidade > 50;

        if (situacaoCritica)
            AlterarSaude(-PerdaSaudeCriticaPorHora * horas);
        else if (bemCuidado)
            AlterarSaude(GanhoSaudeBemCuidadoPorHora * horas);
    }

    private void AlterarSaude(double delta)
    {
        var estavaVivo = EstaVivo;
        Saude = Limitar(Saude + delta);

        if (estavaVivo && !EstaVivo)
        {
            Dormindo = false;
            Morreu?.Invoke(this, new BichinhoMorreuEventArgs(Nome, Idade));
        }
    }

    private Resultado? VerificarImpedimento()
    {
        if (!EstaVivo) return Resultado.Falha($"{Nome} não está mais entre nós.");
        if (Dormindo) return Resultado.Falha($"{Nome} está dormindo. Shhh!");
        return null;
    }

    private static double Limitar(double valor) => Math.Clamp(valor, Minimo, Maximo);
}
