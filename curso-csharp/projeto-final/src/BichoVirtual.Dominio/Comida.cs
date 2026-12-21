namespace BichoVirtual.Dominio;

/// <summary>Um alimento e o efeito que ele causa nos atributos.</summary>
public sealed record Comida(string Nome, double Saciedade, double Felicidade, double Saude)
{
    public static readonly Comida Racao = new("Ração", Saciedade: 35, Felicidade: 2, Saude: 2);
    public static readonly Comida Petisco = new("Petisco", Saciedade: 10, Felicidade: 15, Saude: -3);
}
