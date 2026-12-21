# Módulo 14 — ASP.NET Core Web API

> **Nível:** Profissional · **Tempo estimado:** 6 h

## 🎯 Objetivos

- Entender HTTP e REST.
- Criar uma API com **Minimal APIs** (e conhecer Controllers).
- Receber e devolver JSON com **DTOs**.
- Retornar os **status codes** corretos.
- Documentar com **Swagger/OpenAPI**.
- Conhecer middlewares, validação, CORS e autenticação.

---

## 1. HTTP em 5 minutos

Uma API web recebe **requisições** e devolve **respostas**.

```
POST /bichinhos HTTP/1.1              ← método + caminho
Content-Type: application/json        ← cabeçalhos

{ "nome": "Rex", "especie": "Cachorro" }   ← corpo
```

```
HTTP/1.1 201 Created
Location: /bichinhos/3fa85f64-...

{ "id": "3fa85f64-...", "nome": "Rex", ... }
```

### Métodos (verbos)

| Verbo | Uso | Idempotente? |
|---|---|---|
| `GET` | Ler | ✅ |
| `POST` | Criar / executar ação | ❌ |
| `PUT` | Substituir por completo | ✅ |
| `PATCH` | Alterar parcialmente | ❌ |
| `DELETE` | Remover | ✅ |

### Status codes que você precisa saber

| Código | Significado |
|---|---|
| `200 OK` | Sucesso com corpo |
| `201 Created` | Recurso criado (+ cabeçalho `Location`) |
| `204 No Content` | Sucesso sem corpo (ex.: DELETE) |
| `400 Bad Request` | Dados inválidos |
| `401 Unauthorized` | Não autenticado |
| `403 Forbidden` | Autenticado, mas sem permissão |
| `404 Not Found` | Não existe |
| `409 Conflict` | Conflito com o estado atual |
| `422 Unprocessable Entity` | Dados válidos, mas a regra de negócio impede |
| `500 Internal Server Error` | Bug no servidor |

### REST — recursos e URLs

URLs representam **substantivos** (recursos); o verbo HTTP diz a ação:

```
GET    /bichinhos            lista
GET    /bichinhos/{id}       um
POST   /bichinhos            cria
DELETE /bichinhos/{id}       remove
POST   /bichinhos/{id}/acoes/Brincar   ação que não é CRUD
```

## 2. Primeira API

```bash
dotnet new web -n MinhaApi
cd MinhaApi
dotnet run
```

```csharp
var builder = WebApplication.CreateBuilder(args);   // 1. configura serviços
var app = builder.Build();                          // 2. constrói

app.MapGet("/", () => "Olá, API!");                 // 3. mapeia rotas
app.MapGet("/somar/{a:int}/{b:int}", (int a, int b) => new { resultado = a + b });

app.Run();                                          // 4. executa
```

Acesse `http://localhost:5xxx/somar/2/3` → `{"resultado":5}`.

## 3. CRUD completo com Minimal APIs

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<List<Tarefa>>();      // "banco" em memória (só para exemplo)
var app = builder.Build();

var tarefas = app.MapGroup("/tarefas");

tarefas.MapGet("/", (List<Tarefa> db) => db);

tarefas.MapGet("/{id:int}", (int id, List<Tarefa> db) =>
    db.FirstOrDefault(t => t.Id == id) is { } t ? Results.Ok(t) : Results.NotFound());

tarefas.MapPost("/", (CriarTarefa req, List<Tarefa> db) =>
{
    if (string.IsNullOrWhiteSpace(req.Titulo))
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["Titulo"] = ["O título é obrigatório."]
        });

    var nova = new Tarefa(db.Count + 1, req.Titulo, false);
    db.Add(nova);
    return Results.Created($"/tarefas/{nova.Id}", nova);
});

tarefas.MapDelete("/{id:int}", (int id, List<Tarefa> db) =>
    db.RemoveAll(t => t.Id == id) > 0 ? Results.NoContent() : Results.NotFound());

app.Run();

record Tarefa(int Id, string Titulo, bool Concluida);
record CriarTarefa(string Titulo);
```

### De onde vêm os parâmetros? (*model binding*)

| Origem | Exemplo |
|---|---|
| Rota | `/{id}` → `int id` |
| Query string | `?pagina=2` → `int pagina` |
| Corpo JSON | um tipo complexo → `CriarTarefa req` |
| Serviço do DI | `List<Tarefa> db`, `CuidadorDeBichinhos c` |
| Especiais | `CancellationToken`, `HttpContext`, `ILogger<T>` |

## 4. DTOs — nunca exponha a entidade

**DTO** (*Data Transfer Object*) é o formato do que entra e sai da API.

Por quê?

- **Segurança:** a entidade pode ter campos que não devem sair (senha, dados internos) ou entrar (ninguém pode enviar `"saude": 100`).
- **Estabilidade:** você pode refatorar a entidade sem quebrar os clientes da API.
- **Forma adequada:** ex.: arredondar `double` para `int` na resposta.

```csharp
public sealed record AdotarRequisicao(string Nome, Especie Especie);

public sealed record BichinhoResposta(Guid Id, string Nome, Especie Especie, Humor Humor, int Saude /* ... */)
{
    public static BichinhoResposta De(Bichinho b) => new(b.Id, b.Nome, b.Especie, b.Humor, (int)Math.Round(b.Saude));
}
```

## 5. Swagger / OpenAPI

Documentação interativa gerada automaticamente:

```bash
dotnet add package Swashbuckle.AspNetCore
```

```csharp
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// ...
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();      // acesse /swagger
}

app.MapGet("/bichinhos", ...).WithSummary("Lista todos os bichinhos").WithTags("Bichinhos");
```

> No .NET 9+, existe também o pacote nativo `Microsoft.AspNetCore.OpenApi` (`builder.Services.AddOpenApi()`), geralmente combinado com uma UI como Scalar.

## 6. Middlewares — o pipeline

Cada requisição passa por uma **sequência de middlewares** antes de chegar ao endpoint (e volta pelo mesmo caminho):

```
Requisição → [ExceptionHandler] → [HTTPS] → [CORS] → [Autenticação] → [Autorização] → Endpoint
Resposta   ←                                                                          ←
```

```csharp
app.UseExceptionHandler();      // captura exceções e devolve ProblemDetails (500)
app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

// Middleware próprio
app.Use(async (contexto, proximo) =>
{
    var inicio = Stopwatch.GetTimestamp();
    await proximo(contexto);
    var ms = Stopwatch.GetElapsedTime(inicio).TotalMilliseconds;
    app.Logger.LogInformation("{Metodo} {Caminho} → {Status} em {Ms:0}ms",
        contexto.Request.Method, contexto.Request.Path, contexto.Response.StatusCode, ms);
});
```

**A ordem importa!**

## 7. Erros padronizados com ProblemDetails

```csharp
builder.Services.AddProblemDetails();
app.UseExceptionHandler();
```

Erros viram JSON padronizado (RFC 9457):

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": { "Nome": ["O nome deve ter entre 2 e 20 caracteres."] }
}
```

## 8. Controllers (o estilo clássico)

Muitas empresas usam Controllers. Você precisa reconhecer:

```csharp
builder.Services.AddControllers();
app.MapControllers();

[ApiController]
[Route("bichinhos")]
public class BichinhosController(CuidadorDeBichinhos cuidador) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BichinhoResposta>> Obter(Guid id, CancellationToken ct)
    {
        var b = await cuidador.ObterAsync(id, ct);
        return b is null ? NotFound() : Ok(BichinhoResposta.De(b));
    }
}
```

**Minimal APIs x Controllers:** mesma performance e recursos equivalentes. Minimal é mais enxuto e é o padrão nos templates novos; Controllers organizam bem APIs muito grandes e dominam código legado.

## 9. Outros tópicos essenciais

### CORS — permitir que um front-end em outro domínio chame a API

```csharp
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));
app.UseCors();
```

### Autenticação com JWT (visão geral)

```bash
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
```

```csharp
builder.Services.AddAuthentication().AddJwtBearer();
builder.Services.AddAuthorization();
app.MapGet("/meus-bichinhos", ...).RequireAuthorization();
```

O cliente envia `Authorization: Bearer <token>`. Em produção, use um provedor de identidade (Entra ID, Auth0, Keycloak) ou o ASP.NET Core Identity.

### Chamando outras APIs: `IHttpClientFactory`

```csharp
builder.Services.AddHttpClient("clima", c => c.BaseAddress = new Uri("https://api.clima.exemplo/"));
// injete IHttpClientFactory e use factory.CreateClient("clima")
```

### Health checks

```csharp
builder.Services.AddHealthChecks();
app.MapHealthChecks("/health");   // usado por Docker, Kubernetes, load balancers
```

### Testando a API manualmente

- Swagger UI (`/swagger`).
- Arquivo `.http` (VS Code com REST Client / Visual Studio / Rider):

```http
### Adotar
POST http://localhost:5000/bichinhos
Content-Type: application/json

{ "nome": "Rex", "especie": "Cachorro" }
```

- `curl`, Postman, Insomnia, Bruno.

---

## 🏋️ Exercícios

1. Crie uma API de **lista de tarefas** com GET (com filtro `?concluida=true`), GET por id, POST, PUT (marcar como concluída) e DELETE.
2. Adicione paginação (`?pagina=1&tamanho=10`).
3. Adicione o middleware de log de tempo de resposta.
4. Escreva testes de integração com `WebApplicationFactory` para os endpoints.

## 🐾 Passo do projeto — o Bicho Virtual na web 🌐

Rode a API do projeto final:

```bash
cd projeto-final
dotnet run --project src/BichoVirtual.Api
```

Abra o endereço mostrado no terminal + `/swagger`. Teste:

1. `POST /bichinhos` com `{ "nome": "Rex", "especie": "Cachorro" }` → **201**.
2. `POST /bichinhos/{id}/acoes/Brincar` → **200** com a mensagem.
3. `POST /bichinhos/{id}/acoes/Medicar` → **422** (ele não está doente!).
4. `POST /bichinhos` com nome `"X"` → **400** com `ProblemDetails`.

Leia com atenção:

- [`Program.cs`](../projeto-final/src/BichoVirtual.Api/Program.cs) — configuração de serviços e pipeline.
- [`BichinhosEndpoints.cs`](../projeto-final/src/BichoVirtual.Api/BichinhosEndpoints.cs) — `MapGroup`, `CreatedAtRoute`, `422` para regras de negócio.
- [`Contratos.cs`](../projeto-final/src/BichoVirtual.Api/Contratos.cs) — DTOs de entrada e saída.

**Desafios:**

- Adicione `PATCH /bichinhos/{id}` para renomear (o domínio já tem `Renomear`).
- Adicione `GET /bichinhos/estatisticas` com LINQ (quantos vivos, mais feliz, por espécie).
- Crie um front-end simples em HTML + `fetch` que consome a API — você pode reaproveitar o visual do `Bichinho Virtual.html` deste repositório!

➡️ Próximo: [Módulo 15 — Entity Framework Core](15-entity-framework-core.md)
