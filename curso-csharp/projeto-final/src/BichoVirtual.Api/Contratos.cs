using BichoVirtual.Dominio;

namespace BichoVirtual.Api;

/// <summary>Corpo da requisição para adotar um bichinho.</summary>
public sealed record AdotarRequisicao(string Nome, Especie Especie);

/// <summary>
/// DTO de resposta. Nunca exponha a entidade diretamente: o DTO define
/// um contrato estável para quem consome a API.
/// </summary>
public sealed record BichinhoResposta(
    Guid Id,
    string Nome,
    Especie Especie,
    Humor Humor,
    bool Dormindo,
    bool Vivo,
    double IdadeEmHoras,
    int Saciedade,
    int Energia,
    int Felicidade,
    int Higiene,
    int Saude)
{
    public static BichinhoResposta De(Bichinho b) => new(
        b.Id, b.Nome, b.Especie, b.Humor, b.Dormindo, b.EstaVivo,
        Math.Round(b.Idade.TotalHours, 1),
        (int)Math.Round(b.Saciedade), (int)Math.Round(b.Energia),
        (int)Math.Round(b.Felicidade), (int)Math.Round(b.Higiene),
        (int)Math.Round(b.Saude));
}

public sealed record AcaoResposta(bool Sucesso, string Mensagem, BichinhoResposta Bichinho);
