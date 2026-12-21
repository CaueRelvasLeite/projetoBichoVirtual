using BichoVirtual.Dominio;

namespace BichoVirtual.Console;

/// <summary>Responsável apenas por desenhar coisas na tela (Responsabilidade Única).</summary>
internal static class Tela
{
    public static void Titulo(string texto)
    {
        System.Console.Clear();
        Escrever($"=== {texto} ===", ConsoleColor.Cyan);
        System.Console.WriteLine();
    }

    public static void Escrever(string texto, ConsoleColor cor = ConsoleColor.Gray)
    {
        var anterior = System.Console.ForegroundColor;
        System.Console.ForegroundColor = cor;
        System.Console.WriteLine(texto);
        System.Console.ForegroundColor = anterior;
    }

    public static void Mensagem(Resultado resultado) =>
        Escrever(resultado.Mensagem, resultado.Sucesso ? ConsoleColor.Green : ConsoleColor.Yellow);

    public static void Bichinho(Bichinho b)
    {
        Escrever($"{Desenho(b)}  {b.Nome} ({b.Especie}) - {b.Humor}{(b.Dormindo ? " [dormindo]" : "")}",
            ConsoleColor.White);
        Escrever($"Idade: {b.Idade.Days}d {b.Idade.Hours}h {b.Idade.Minutes}min");
        System.Console.WriteLine();
        Barra("Barriga   ", b.Saciedade);
        Barra("Energia   ", b.Energia);
        Barra("Felicidade", b.Felicidade);
        Barra("Higiene   ", b.Higiene);
        Barra("Saúde     ", b.Saude);
        System.Console.WriteLine();
    }

    private static void Barra(string rotulo, double valor)
    {
        const int largura = 20;
        var cheios = (int)Math.Round(valor / 100 * largura);
        var cor = valor switch
        {
            >= 60 => ConsoleColor.Green,
            >= 30 => ConsoleColor.Yellow,
            _ => ConsoleColor.Red
        };
        System.Console.Write($"{rotulo} [");
        var anterior = System.Console.ForegroundColor;
        System.Console.ForegroundColor = cor;
        System.Console.Write(new string('#', cheios));
        System.Console.ForegroundColor = anterior;
        System.Console.WriteLine($"{new string('.', largura - cheios)}] {valor,5:0}");
    }

    private static string Desenho(Bichinho b) => b.Humor switch
    {
        Humor.Morto => "(x_x)",
        Humor.Doente => "(@_@)",
        Humor.Triste => "(T_T)",
        Humor.Entediado => "(-_-)",
        Humor.Radiante => "(^o^)",
        _ when b.Dormindo => "(u_u)",
        _ => "(^_^)"
    };

    public static string Perguntar(string pergunta)
    {
        System.Console.Write(pergunta);
        return System.Console.ReadLine()?.Trim() ?? string.Empty;
    }

    public static void Pausar()
    {
        Escrever("\nPressione ENTER para continuar...", ConsoleColor.DarkGray);
        System.Console.ReadLine();
    }
}
