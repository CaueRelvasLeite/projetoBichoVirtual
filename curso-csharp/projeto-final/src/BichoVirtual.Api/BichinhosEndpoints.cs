using BichoVirtual.Dominio;
using BichoVirtual.Dominio.Servicos;

namespace BichoVirtual.Api;

/// <summary>Endpoints REST do recurso /bichinhos (Minimal APIs).</summary>
public static class BichinhosEndpoints
{
    public static IEndpointRouteBuilder MapBichinhosEndpoints(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/bichinhos").WithTags("Bichinhos");

        grupo.MapGet("/", async (CuidadorDeBichinhos cuidador, CancellationToken ct) =>
        {
            var todos = await cuidador.ListarAsync(ct);
            return Results.Ok(todos.Select(BichinhoResposta.De));
        })
        .WithSummary("Lista todos os bichinhos");

        grupo.MapGet("/{id:guid}", async (Guid id, CuidadorDeBichinhos cuidador, CancellationToken ct) =>
            await cuidador.ObterAsync(id, ct) is { } b
                ? Results.Ok(BichinhoResposta.De(b))
                : Results.NotFound())
        .WithName("ObterBichinho")
        .WithSummary("Obtém um bichinho pelo id");

        grupo.MapPost("/", async (AdotarRequisicao req, CuidadorDeBichinhos cuidador, CancellationToken ct) =>
        {
            try
            {
                var b = await cuidador.AdotarAsync(req.Nome, req.Especie, ct);
                return Results.CreatedAtRoute("ObterBichinho", new { id = b.Id }, BichinhoResposta.De(b));
            }
            catch (ArgumentException ex)
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    [nameof(req.Nome)] = [ex.Message]
                });
            }
        })
        .WithSummary("Adota um novo bichinho");

        grupo.MapPost("/{id:guid}/acoes/{acao}",
            async (Guid id, Acao acao, CuidadorDeBichinhos cuidador, CancellationToken ct) =>
            {
                var resposta = await cuidador.ExecutarAsync(id, acao, ct);
                if (resposta is not var (bichinho, resultado)) return Results.NotFound();

                var corpo = new AcaoResposta(resultado.Sucesso, resultado.Mensagem, BichinhoResposta.De(bichinho));
                // 422: a requisição é válida, mas a regra de negócio impediu a ação.
                return resultado.Sucesso ? Results.Ok(corpo) : Results.UnprocessableEntity(corpo);
            })
        .WithSummary("Executa uma ação (Alimentar, Petiscar, Brincar, DarBanho, Dormir, Acordar, Medicar)");

        grupo.MapDelete("/{id:guid}", async (Guid id, CuidadorDeBichinhos cuidador, CancellationToken ct) =>
            await cuidador.AbandonarAsync(id, ct) ? Results.NoContent() : Results.NotFound())
        .WithSummary("Remove um bichinho");

        return app;
    }
}
