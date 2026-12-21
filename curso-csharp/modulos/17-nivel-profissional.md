# Módulo 17 — Rumo ao nível profissional

> **Nível:** Profissional · **Tempo estimado:** contínuo

Saber C# é metade do caminho. A outra metade são as ferramentas e práticas do dia a dia de um time de desenvolvimento. Este módulo é um guia do que estudar e praticar para trabalhar com .NET.

---

## 1. Git e GitHub — obrigatório

```bash
git init
git add .
git commit -m "feat: adiciona ação de dar banho"
git switch -c feature/evolucao-do-bichinho      # nova branch
git push -u origin feature/evolucao-do-bichinho
```

- Abra **Pull Requests** mesmo em projetos pessoais: pratique descrever o que mudou e por quê.
- Mensagens de commit no padrão **Conventional Commits**: `feat:`, `fix:`, `refactor:`, `test:`, `docs:`.
- Um `.gitignore` para .NET ignora `bin/`, `obj/`, `*.user`, bancos locais (veja o do projeto final).
- **Nunca** faça commit de senhas, tokens ou connection strings de produção.

## 2. Integração Contínua (CI) com GitHub Actions

A cada push, um servidor compila e roda os testes. Se quebrar, você sabe na hora.

Este repositório já tem um workflow pronto em [`.github/workflows/curso-csharp.yml`](../../.github/workflows/curso-csharp.yml):

```yaml
name: Curso C# - Bicho Virtual

on:
  push:
    paths: ["curso-csharp/projeto-final/**"]
  pull_request:
    paths: ["curso-csharp/projeto-final/**"]

jobs:
  build-e-testes:
    runs-on: ubuntu-latest
    defaults:
      run:
        working-directory: curso-csharp/projeto-final
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: 8.0.x
      - run: dotnet restore
      - run: dotnet build --no-restore -c Release
      - run: dotnet test --no-build -c Release
```

Próximos passos: análise de código, cobertura de testes publicada, e **CD** (deploy automático quando a `main` fica verde).

## 3. Docker

Empacota a aplicação com tudo que ela precisa para rodar em qualquer lugar.

O projeto final tem um [`Dockerfile`](../projeto-final/Dockerfile) *multi-stage* para a API:

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish src/BichoVirtual.Api -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "BichoVirtual.Api.dll"]
```

```bash
cd curso-csharp/projeto-final
docker build -t bicho-virtual-api .
docker run -p 8080:8080 -e ASPNETCORE_ENVIRONMENT=Development bicho-virtual-api
# abra http://localhost:8080/swagger
```

Aprenda também **Docker Compose** para subir API + banco (PostgreSQL/SQL Server) juntos.

## 4. Deploy

Opções para colocar sua API no ar:

| Plataforma | Observação |
|---|---|
| **Azure App Service** | Integração natural com .NET; tem plano gratuito |
| **Azure Container Apps / AWS ECS / Google Cloud Run** | Rodam seu container Docker |
| **Render, Railway, Fly.io** | Simples para projetos pessoais |
| **VPS (Linux) + Nginx** | Aprende muito sobre infraestrutura |

Um projeto **no ar**, com link no seu currículo, vale muito mais que um repositório parado.

## 5. Depuração e diagnóstico

- **Debugger** do VS Code / Visual Studio / Rider: *breakpoints*, *step into/over*, inspecionar variáveis, *watch*, *breakpoints condicionais*. Aprenda a usar de verdade — é a habilidade mais subestimada por iniciantes.
- Leia **stack traces** de baixo para cima até achar o seu código.
- Logs estruturados (Serilog) + **OpenTelemetry** para rastrear requisições em produção.
- `dotnet-counters`, `dotnet-trace`, `dotnet-dump` para problemas de performance e memória.
- **BenchmarkDotNet** para medir performance antes de "otimizar".

## 6. Tópicos avançados de C# e .NET

Quando o básico estiver sólido, aprofunde-se em:

- **Gerenciamento de memória:** Garbage Collector, gerações, `IDisposable` a fundo, `Span<T>`, `Memory<T>`, `stackalloc`, `ArrayPool`.
- **Concorrência:** `Parallel`, `Channel<T>`, `ConcurrentDictionary`, `Interlocked`, *thread safety*.
- **Reflection, atributos e Source Generators.**
- **Expression trees** (como o EF Core transforma LINQ em SQL).
- **Native AOT** e *trimming* (apps que iniciam instantaneamente).
- **Background services:** `IHostedService`, `BackgroundService`, Worker Service.
- **Mensageria:** RabbitMQ, Azure Service Bus, Kafka; MassTransit.
- **Cache:** `IMemoryCache`, Redis, `HybridCache`.
- **Resiliência:** Polly / `Microsoft.Extensions.Http.Resilience` (retry, circuit breaker).
- **gRPC** e **GraphQL** (HotChocolate).
- **Arquitetura:** DDD (Domain-Driven Design), CQRS, Clean Architecture, microsserviços, .NET Aspire.
- **Segurança:** OWASP Top 10, autenticação/autorização, proteção de dados, rate limiting.

## 7. Outras áreas com C#

| Área | Tecnologia |
|---|---|
| Front-end web em C# | **Blazor** |
| Mobile e desktop multiplataforma | **.NET MAUI**, Avalonia, Uno |
| Desktop Windows | WPF, WinUI, WinForms |
| Jogos | **Unity**, Godot, MonoGame |
| Nuvem serverless | Azure Functions, AWS Lambda |
| IA | Semantic Kernel, Microsoft.Extensions.AI, ML.NET, SDKs de LLMs |

## 8. Roadmap de carreira

### Júnior — o que esperam de você

- C# sólido (módulos 01–11), POO, coleções, LINQ, async.
- ASP.NET Core Web API básica, EF Core, SQL básico.
- Git no dia a dia, saber abrir PR.
- Escrever testes unitários.
- Saber pedir ajuda e ler documentação.

### Pleno

- Desenha soluções sozinho para problemas médios.
- SOLID, padrões de projeto (Strategy, Factory, Decorator, Observer...), arquitetura em camadas.
- Performance de banco (índices, N+1, planos de execução).
- Docker, CI/CD, observabilidade, nuvem.
- Revisa código dos colegas.

### Sênior

- Decisões de arquitetura e seus trade-offs.
- Sistemas distribuídos, mensageria, resiliência, segurança.
- Mentoria, comunicação com negócio, estimativas.

## 9. Portfólio e entrevistas

### Portfólio

- 2–4 projetos **bem feitos** > 20 projetos pela metade.
- Cada repositório com **README** claro: o que é, prints/GIF, como rodar, tecnologias, decisões.
- Testes + CI verde + deploy = sinal forte de profissionalismo.
- O **Bicho Virtual** com algumas evoluções do módulo 16 é um excelente primeiro projeto de portfólio.

### Perguntas comuns em entrevistas de C#/.NET

Você deveria conseguir responder todas depois deste curso:

1. Diferença entre tipo de valor e tipo de referência? (módulo 06)
2. `class` x `struct` x `record`? (módulo 08)
3. Classe abstrata x interface? (módulo 07)
4. O que é `async`/`await`? Por que evitar `.Result`? (módulo 11)
5. `IEnumerable` x `IQueryable`? (módulos 09 e 15)
6. O que é execução adiada no LINQ? (módulo 09)
7. Explique os princípios SOLID com exemplos. (módulo 13)
8. Singleton x Scoped x Transient? (módulo 13)
9. O que é um middleware? A ordem importa? (módulo 14)
10. Como evitar o problema N+1 no EF Core? (módulo 15)
11. O que é `IDisposable` e para que serve o `using`? (módulo 10)
12. Como você testaria um código que depende da data atual? (módulo 12)
13. `throw` x `throw ex`? (módulo 05)
14. O que são *nullable reference types*? (módulo 08)
15. Explique um projeto seu: arquitetura e decisões. (módulo 16 😉)

## 10. Onde continuar estudando

- **Documentação oficial:** https://learn.microsoft.com/dotnet/csharp — excelente, com tutoriais em português.
- **Microsoft Learn:** trilhas gratuitas e a certificação *Foundational C# with Microsoft* (freeCodeCamp).
- **Código-fonte do .NET:** https://github.com/dotnet — leia código de quem faz a plataforma.
- **Livros:** *C# in Depth* (Jon Skeet), *Clean Code* (Robert C. Martin), *Refactoring* (Martin Fowler), *Domain-Driven Design* (Eric Evans).
- **Prática:** Exercism (trilha de C#), LeetCode, Advent of Code.
- **Comunidade:** meetups .NET locais, comunidades no Discord/Telegram, eventos como o .NET Conf.

---

## 🎓 Conclusão

Você saiu do `Console.WriteLine("Hello, World!")` e chegou a uma solução com domínio rico, API REST, banco de dados, testes automatizados, injeção de dependência e CI. Isso é o dia a dia de um desenvolvedor .NET.

O próximo passo é **praticar**: evolua o Bicho Virtual, construa algo que você mesmo usaria, contribua com projetos open source. Bons estudos! 🚀

⬅️ Voltar ao [índice do curso](../README.md)
