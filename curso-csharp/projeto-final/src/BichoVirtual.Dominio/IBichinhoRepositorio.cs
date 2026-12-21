namespace BichoVirtual.Dominio;

/// <summary>
/// Contrato de persistência. O domínio só conhece a interface;
/// quem decide se salva em JSON, SQLite ou memória é a infraestrutura
/// (Princípio da Inversão de Dependência - o "D" do SOLID).
/// </summary>
public interface IBichinhoRepositorio
{
    Task<Bichinho?> ObterAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Bichinho>> ListarAsync(CancellationToken ct = default);
    Task AdicionarAsync(Bichinho bichinho, CancellationToken ct = default);
    Task AtualizarAsync(Bichinho bichinho, CancellationToken ct = default);
    Task<bool> RemoverAsync(Guid id, CancellationToken ct = default);
}
