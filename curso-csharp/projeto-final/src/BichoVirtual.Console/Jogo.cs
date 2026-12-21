using BichoVirtual.Dominio;
using BichoVirtual.Dominio.Servicos;

namespace BichoVirtual.Console;

/// <summary>Loop principal do jogo de console.</summary>
internal sealed class Jogo(CuidadorDeBichinhos cuidador, IBichinhoRepositorio repositorio)
{
    private static readonly (string Tecla, string Texto, Acao Acao)[] OpcoesDeAcao =
    [
        ("1", "Alimentar (ração)", Acao.Alimentar),
        ("2", "Dar petisco", Acao.Petiscar),
        ("3", "Brincar", Acao.Brincar),
        ("4", "Dar banho", Acao.DarBanho),
        ("5", "Dormir", Acao.Dormir),
        ("6", "Acordar", Acao.Acordar),
        ("7", "Medicar", Acao.Medicar),
    ];

    public async Task ExecutarAsync()
    {
        while (true)
        {
            Tela.Titulo("BICHO VIRTUAL");
            var bichinhos = await cuidador.ListarAsync();

            for (var i = 0; i < bichinhos.Count; i++)
                Tela.Escrever($"{i + 1}. {bichinhos[i].Nome} ({bichinhos[i].Especie}) - {bichinhos[i].Humor}");

            if (bichinhos.Count == 0) Tela.Escrever("Você ainda não tem bichinhos.", ConsoleColor.DarkGray);

            System.Console.WriteLine();
            Tela.Escrever("N. Adotar novo bichinho");
            Tela.Escrever("S. Sair");
            var escolha = Tela.Perguntar("\nEscolha: ").ToUpperInvariant();

            if (escolha == "S") return;
            if (escolha == "N") { await AdotarAsync(); continue; }

            if (int.TryParse(escolha, out var numero) && numero >= 1 && numero <= bichinhos.Count)
                await CuidarAsync(bichinhos[numero - 1].Id);
        }
    }

    private async Task AdotarAsync()
    {
        Tela.Titulo("ADOÇÃO");
        var nome = Tela.Perguntar("Nome do bichinho: ");

        var especies = Enum.GetValues<Especie>();
        for (var i = 0; i < especies.Length; i++) Tela.Escrever($"{i + 1}. {especies[i]}");

        var especie = int.TryParse(Tela.Perguntar("Espécie: "), out var n) && n >= 1 && n <= especies.Length
            ? especies[n - 1]
            : Especie.Gato;

        try
        {
            var novo = await cuidador.AdotarAsync(nome, especie);
            Tela.Escrever($"\nParabéns! Você adotou {novo.Nome}.", ConsoleColor.Green);
        }
        catch (ArgumentException ex)
        {
            Tela.Escrever(ex.Message, ConsoleColor.Red);
        }
        Tela.Pausar();
    }

    private async Task CuidarAsync(Guid id)
    {
        string? ultimaMensagem = null;
        var ultimoSucesso = true;

        while (true)
        {
            var bichinho = await cuidador.ObterAsync(id);
            if (bichinho is null) return;

            Tela.Titulo("CUIDANDO");
            Tela.Bichinho(bichinho);

            if (ultimaMensagem is not null)
                Tela.Mensagem(new Resultado(ultimoSucesso, ultimaMensagem));

            if (!bichinho.EstaVivo)
            {
                Tela.Escrever($"\n{bichinho.Nome} partiu para o céu dos bichinhos. :(", ConsoleColor.Red);
                if (Tela.Perguntar("Remover da lista? (s/n) ").Equals("s", StringComparison.OrdinalIgnoreCase))
                    await cuidador.AbandonarAsync(id);
                return;
            }

            System.Console.WriteLine();
            foreach (var (tecla, texto, _) in OpcoesDeAcao) Tela.Escrever($"{tecla}. {texto}");
            Tela.Escrever("T. Simular 2 horas");
            Tela.Escrever("V. Voltar");

            var escolha = Tela.Perguntar("\nO que fazer? ").ToUpperInvariant();
            if (escolha == "V") return;

            if (escolha == "T")
            {
                bichinho.Morreu += (_, e) => ultimaMensagem = $"{e.Nome} morreu com {e.Idade.TotalHours:0} horas de vida.";
                bichinho.PassarTempo(TimeSpan.FromHours(2));
                await repositorio.AtualizarAsync(bichinho);
                (ultimaMensagem, ultimoSucesso) = bichinho.EstaVivo
                    ? ("Duas horas se passaram...", true)
                    : (ultimaMensagem, false);
                continue;
            }

            var opcao = Array.Find(OpcoesDeAcao, o => o.Tecla == escolha);
            if (opcao == default) continue;

            var resposta = await cuidador.ExecutarAsync(id, opcao.Acao);
            if (resposta is { Resultado: var resultado })
                (ultimaMensagem, ultimoSucesso) = (resultado.Mensagem, resultado.Sucesso);
        }
    }
}
