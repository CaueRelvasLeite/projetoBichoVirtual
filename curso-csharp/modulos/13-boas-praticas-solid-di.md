# Módulo 13 — Boas práticas, SOLID, injeção de dependência e arquitetura

> **Nível:** Avançado → Profissional · **Tempo estimado:** 5 h

## 🎯 Objetivos

- Escrever **código limpo** que outras pessoas entendem.
- Aplicar os princípios **SOLID**.
- Usar o **container de injeção de dependência** do .NET.
- Configurar a aplicação com `appsettings.json` e **logging**.
- Organizar uma solução em **camadas**.

---

## 1. Clean Code — o essencial

> "Qualquer um escreve código que o computador entende. Bons programadores escrevem código que **humanos** entendem." — Martin Fowler

| ❌ Evite | ✅ Prefira |
|---|---|
| `int d; // dias` | `int diasDesdeUltimaVisita;` |
| `if (s == 3)` | `if (status == Status.Enviado)` |
| Métodos de 200 linhas | Métodos curtos com um propósito |
| Comentar *o que* o código faz | Código que se explica; comente o *porquê* |
| `catch { }` | Tratar ou deixar subir |
| Duplicar lógica | Extrair método / classe (DRY) |
| `bool` como parâmetro (`Salvar(true)`) | Métodos com nomes claros ou enums |
| Retornar `null` para coleções | Retornar coleção vazia |

**Números mágicos** viram constantes com nome:

```csharp
// ❌
if (energia < 15) ...
// ✅
private const double EnergiaMinimaParaBrincar = 15;
if (energia < EnergiaMinimaParaBrincar) ...
```

### Ferramentas

- `dotnet format` — formata o código seguindo o `.editorconfig`.
- Analisadores do compilador: `<AnalysisLevel>latest-recommended</AnalysisLevel>`.
- `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` em projetos sérios.

## 2. SOLID

### S — Single Responsibility (Responsabilidade Única)

> Uma classe deve ter **um único motivo para mudar**.

```csharp
// ❌ Faz tudo: regras, tela e arquivo
class Bichinho { void Brincar() {...} void DesenharNaTela() {...} void SalvarNoArquivo() {...} }

// ✅ Cada um no seu quadrado
class Bichinho { Resultado Brincar() {...} }          // regras
static class Tela { void Bichinho(Bichinho b) {...} } // apresentação
class JsonBichinhoRepositorio { ... }                 // persistência
```

### O — Open/Closed (Aberto/Fechado)

> Aberto para **extensão**, fechado para **modificação**.

Adicionar um novo comportamento não deveria exigir mexer em código que já funciona. Polimorfismo e interfaces permitem isso:

```csharp
public interface IRegraDeDesconto { decimal Aplicar(decimal valor); }
// Novo desconto? Nova classe. A classe Caixa não muda.
```

### L — Liskov Substitution (Substituição de Liskov)

> Uma classe filha deve poder **substituir** a mãe sem quebrar nada.

Exemplo clássico de violação: `Quadrado : Retangulo` — definir a largura de um quadrado muda a altura, surpreendendo quem esperava um retângulo. Se a filha precisa lançar `NotImplementedException` num método herdado, a herança está errada.

### I — Interface Segregation (Segregação de Interfaces)

> Muitas interfaces **pequenas e específicas** são melhores que uma interface "faz-tudo".

```csharp
// ❌ Uma impressora simples é obrigada a implementar Fax
interface IMultifuncional { void Imprimir(); void Escanear(); void EnviarFax(); }
// ✅
interface IImpressora { void Imprimir(); }
interface IScanner { void Escanear(); }
```

### D — Dependency Inversion (Inversão de Dependência)

> Dependa de **abstrações**, não de implementações concretas.

```csharp
// ❌ Acoplado: impossível testar sem arquivo, impossível trocar por banco
public class Cuidador
{
    private readonly JsonBichinhoRepositorio _repo = new("save.json");
}

// ✅ Recebe a abstração
public class Cuidador(IBichinhoRepositorio repositorio, TimeProvider relogio) { }
```

## 3. Injeção de Dependência (DI)

Em vez de a classe **criar** suas dependências (`new`), ela as **recebe** pelo construtor. Quem monta tudo é um **container de DI**.

```bash
dotnet add package Microsoft.Extensions.DependencyInjection   # já incluso no ASP.NET Core
```

```csharp
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddSingleton(TimeProvider.System);
services.AddSingleton<IBichinhoRepositorio>(_ => new JsonBichinhoRepositorio("save.json"));
services.AddTransient<CuidadorDeBichinhos>();

using var provider = services.BuildServiceProvider();

var cuidador = provider.GetRequiredService<CuidadorDeBichinhos>();
// O container viu que o construtor pede IBichinhoRepositorio e TimeProvider e entregou ambos.
```

### Tempos de vida (lifetimes)

| Lifetime | Uma instância por... | Exemplo |
|---|---|---|
| `Singleton` | aplicação inteira | `TimeProvider`, configurações, caches |
| `Scoped` | requisição HTTP (escopo) | `DbContext`, repositórios EF, serviços de aplicação |
| `Transient` | cada vez que é pedido | serviços leves sem estado |

> ⚠️ Nunca injete um **Scoped** dentro de um **Singleton** (o famoso *captive dependency*): o objeto "por requisição" acabaria vivendo para sempre.

### Métodos de extensão para organizar o registro

```csharp
public static class DependencyInjection
{
    public static IServiceCollection AddBichoVirtualComSqlite(this IServiceCollection services, string conexao)
    {
        services.AddDbContext<BichoVirtualDbContext>(o => o.UseSqlite(conexao));
        services.AddScoped<IBichinhoRepositorio, EfBichinhoRepositorio>();
        services.AddScoped<CuidadorDeBichinhos>();
        services.AddSingleton(TimeProvider.System);
        return services;
    }
}
```

## 4. Configuração

`appsettings.json`:

```json
{
  "ConnectionStrings": { "BichoVirtual": "Data Source=bichovirtual.db" },
  "Jogo": { "VelocidadeDoTempo": 1.0, "NomePadrao": "Rex" }
}
```

```csharp
// Leitura direta
string? conexao = builder.Configuration.GetConnectionString("BichoVirtual");

// ✅ Options pattern: configuração tipada
public sealed class OpcoesDoJogo
{
    public double VelocidadeDoTempo { get; init; } = 1;
    public string NomePadrao { get; init; } = "Rex";
}

builder.Services.Configure<OpcoesDoJogo>(builder.Configuration.GetSection("Jogo"));

// Injetando:
public class MinhaClasse(IOptions<OpcoesDoJogo> opcoes) { /* opcoes.Value.NomePadrao */ }
```

A configuração vem em camadas (a última vence): `appsettings.json` → `appsettings.{Ambiente}.json` → **user secrets** → **variáveis de ambiente** → linha de comando.

> 🔐 **Nunca** coloque senhas e chaves no `appsettings.json` versionado. Use `dotnet user-secrets` em desenvolvimento e variáveis de ambiente / cofres (Azure Key Vault, AWS Secrets Manager) em produção.

## 5. Logging

```csharp
public class CuidadorDeBichinhos(IBichinhoRepositorio repo, ILogger<CuidadorDeBichinhos> logger)
{
    public async Task<Bichinho> AdotarAsync(string nome, Especie especie)
    {
        var b = new Bichinho(nome, especie, DateTimeOffset.UtcNow);
        await repo.AdicionarAsync(b);
        logger.LogInformation("Bichinho {Nome} ({Id}) adotado", b.Nome, b.Id);   // ✅ log estruturado
        return b;
    }
}
```

- Níveis: `Trace` < `Debug` < `Information` < `Warning` < `Error` < `Critical`.
- Use **templates** (`{Nome}`), não interpolação (`$"{nome}"`) — assim ferramentas como Seq, Elastic e Application Insights conseguem filtrar por campo.
- Bibliotecas populares: **Serilog**, OpenTelemetry.

## 6. Arquitetura em camadas

Separar responsabilidades em **projetos** deixa as dependências explícitas — o compilador impede atalhos errados.

```
┌────────────────────┐   ┌────────────────────┐
│ BichoVirtual.Console│   │  BichoVirtual.Api  │   ← Apresentação (como o usuário interage)
└─────────┬──────────┘   └─────────┬──────────┘
          │                        │
          ▼                        ▼
   ┌──────────────────────────────────────┐
   │      BichoVirtual.Infraestrutura      │      ← Detalhes técnicos (JSON, EF Core, SQLite)
   └──────────────────┬───────────────────┘
                      │ implementa interfaces de ▼
   ┌──────────────────────────────────────┐
   │         BichoVirtual.Dominio          │      ← Regras de negócio. NÃO depende de ninguém.
   └──────────────────────────────────────┘
```

**A regra de ouro:** as dependências apontam **para dentro**, para o domínio. O domínio não sabe que existe banco, HTTP ou console. Isso é a ideia central de **Clean Architecture** / **Arquitetura Hexagonal** / **Onion Architecture** — nomes diferentes para o mesmo princípio.

Benefícios concretos no nosso projeto:

- O **mesmo** `Bichinho` serve ao console e à API.
- Trocamos JSON por SQLite **sem tocar** no domínio.
- Testamos as regras em milissegundos, sem banco.

> ⚖️ **Não exagere.** Um script de 100 linhas não precisa de 5 projetos. Arquitetura é proporcional ao tamanho e à vida útil do sistema.

### Criando uma solution com vários projetos

```bash
dotnet new sln -n BichoVirtual
dotnet new classlib -o src/BichoVirtual.Dominio
dotnet new classlib -o src/BichoVirtual.Infraestrutura
dotnet new console  -o src/BichoVirtual.Console
dotnet new web      -o src/BichoVirtual.Api
dotnet new xunit    -o tests/BichoVirtual.Testes
dotnet sln add src/*/*.csproj tests/*/*.csproj

dotnet add src/BichoVirtual.Infraestrutura reference src/BichoVirtual.Dominio
dotnet add src/BichoVirtual.Console reference src/BichoVirtual.Dominio src/BichoVirtual.Infraestrutura
dotnet add src/BichoVirtual.Api reference src/BichoVirtual.Dominio src/BichoVirtual.Infraestrutura
```

---

## 🏋️ Exercícios

1. Encontre no seu código de exercícios anteriores: um número mágico, um método longo demais e uma classe com mais de uma responsabilidade. Refatore.
2. Pegue o `ServicoDePedidos` do módulo 07 e monte-o com `ServiceCollection`, trocando `EmailNotificador` por `SmsNotificador` mudando **uma linha**.
3. Para cada letra do SOLID, encontre um exemplo no projeto final.

<details>
<summary>💡 Resposta do 3</summary>

- **S:** `Tela` só desenha; `Jogo` só controla o fluxo; `Bichinho` só tem regras.
- **O:** novo armazenamento = nova classe que implementa `IBichinhoRepositorio`.
- **L:** qualquer `IBichinhoRepositorio` (memória, JSON, EF) funciona no `CuidadorDeBichinhos`.
- **I:** `IBichinhoRepositorio` só tem o que o cuidador precisa.
- **D:** `CuidadorDeBichinhos` recebe `IBichinhoRepositorio` e `TimeProvider` por construtor.
</details>

## 🐾 Passo do projeto

Reorganize seu código no formato de solution acima. O resultado deve ficar como em [`projeto-final/`](../projeto-final). Note como `Program.cs` do console faz a **composição manual** (*poor man's DI*), enquanto a API usa o container do ASP.NET Core — os dois são válidos.

➡️ Próximo: [Módulo 14 — ASP.NET Core Web API](14-aspnet-core-web-api.md)
