namespace BichoVirtual.Dominio;

/// <summary>Dados enviados junto com o evento <see cref="Bichinho.Morreu"/>.</summary>
public sealed class BichinhoMorreuEventArgs(string nome, TimeSpan idade) : EventArgs
{
    public string Nome { get; } = nome;
    public TimeSpan Idade { get; } = idade;
}
