namespace BichoVirtual.Dominio;

/// <summary>
/// "Fotografia" (snapshot) do estado de um bichinho, usada para salvar e
/// carregar de arquivos. Records são ótimos para isso: imutáveis e com
/// igualdade por valor.
/// </summary>
public sealed record BichinhoDados(
    Guid Id,
    string Nome,
    Especie Especie,
    double Saciedade,
    double Energia,
    double Felicidade,
    double Higiene,
    double Saude,
    bool Dormindo,
    TimeSpan Idade,
    DateTimeOffset NascidoEm,
    DateTimeOffset UltimaAtualizacao);
