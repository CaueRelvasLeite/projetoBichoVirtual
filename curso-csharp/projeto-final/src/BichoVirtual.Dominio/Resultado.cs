namespace BichoVirtual.Dominio;

/// <summary>
/// Resultado de uma ação. Em vez de lançar exceções para regras de negócio
/// previsíveis ("está dormindo", "está cheio"), devolvemos um valor que diz
/// se deu certo e por quê. Isso é o chamado "Result Pattern".
/// </summary>
public readonly record struct Resultado(bool Sucesso, string Mensagem)
{
    public static Resultado Ok(string mensagem) => new(true, mensagem);
    public static Resultado Falha(string mensagem) => new(false, mensagem);
}
