# 🎓 Curso de C# — do zero ao projeto profissional

Um curso completo e prático de **C# e .NET**, do primeiro `Hello, World!` até uma aplicação com **API REST, banco de dados, testes automatizados, injeção de dependência, Docker e CI**.

Todo o curso gira em torno de um projeto: o **🐾 Bicho Virtual**, um jogo de cuidar de um bichinho de estimação. Ele começa como meia dúzia de variáveis no módulo 01 e termina como uma solução .NET de nível profissional no módulo 16.

---

## 🗺️ Trilha

### 🌱 Parte 1 — Fundamentos (iniciante)

| # | Módulo | Você vai aprender |
|---|---|---|
| 00 | [Introdução e ambiente](modulos/00-introducao-e-ambiente.md) | O que é C#/.NET, instalação, primeiro programa, CLI `dotnet` |
| 01 | [Variáveis, tipos e operadores](modulos/01-variaveis-tipos-operadores.md) | Tipos primitivos, `decimal` x `double`, strings, conversões |
| 02 | [Controle de fluxo](modulos/02-controle-de-fluxo.md) | `if`, `switch` expression, laços, menu interativo |
| 03 | [Métodos](modulos/03-metodos.md) | Parâmetros, retorno, tuplas, `out`, sobrecarga, recursão |
| 04 | [Arrays e coleções](modulos/04-arrays-e-colecoes.md) | `List`, `Dictionary`, `HashSet`, `Queue`, `Stack` |
| 05 | [Strings, datas e exceções](modulos/05-strings-datas-excecoes.md) | `StringBuilder`, `DateTimeOffset`, `TimeSpan`, `try/catch` |

### 🧱 Parte 2 — Orientação a objetos e C# moderno (intermediário)

| # | Módulo | Você vai aprender |
|---|---|---|
| 06 | [POO: classes e objetos](modulos/06-poo-classes-objetos.md) | Propriedades, construtores, **encapsulamento**, referência x valor |
| 07 | [POO: herança, polimorfismo e interfaces](modulos/07-poo-heranca-polimorfismo-interfaces.md) | `virtual`/`override`, abstratas, interfaces, composição |
| 08 | [Tipos avançados](modulos/08-tipos-avancados.md) | `enum`, `struct`, `record`, generics, nullable, pattern matching |
| 09 | [Delegates, lambdas, eventos e LINQ](modulos/09-delegates-lambdas-eventos-linq.md) | `Func`/`Action`, eventos, consultas LINQ |
| 10 | [Arquivos e JSON](modulos/10-arquivos-e-json.md) | `File`, `Path`, `using`, `System.Text.Json` |
| 11 | [Programação assíncrona](modulos/11-async-await.md) | `Task`, `async`/`await`, `WhenAll`, `CancellationToken` |

### 🚀 Parte 3 — Desenvolvimento profissional (avançado)

| # | Módulo | Você vai aprender |
|---|---|---|
| 12 | [Testes automatizados](modulos/12-testes-automatizados.md) | xUnit, AAA, `[Theory]`, fakes, `FakeTimeProvider`, testes de API |
| 13 | [Boas práticas, SOLID e DI](modulos/13-boas-praticas-solid-di.md) | Clean code, SOLID, injeção de dependência, configuração, logging, camadas |
| 14 | [ASP.NET Core Web API](modulos/14-aspnet-core-web-api.md) | HTTP, REST, Minimal APIs, DTOs, Swagger, middlewares |
| 15 | [Entity Framework Core](modulos/15-entity-framework-core.md) | ORM, `DbContext`, LINQ → SQL, migrations, performance |
| 16 | [**Projeto final: Bicho Virtual**](modulos/16-projeto-final-bicho-virtual.md) | Tudo junto: requisitos, arquitetura, roteiro de construção |
| 17 | [Rumo ao nível profissional](modulos/17-nivel-profissional.md) | Git, CI/CD, Docker, deploy, carreira, entrevistas |

**Carga horária estimada:** ~80 horas (estudo + exercícios + projeto).

---

## 📦 Estrutura

```
curso-csharp/
├── README.md              ← você está aqui
├── modulos/               ← 18 módulos com teoria, exemplos, exercícios e soluções
└── projeto-final/         ← solução .NET completa do Bicho Virtual
    ├── src/
    │   ├── BichoVirtual.Dominio/         regras de negócio
    │   ├── BichoVirtual.Infraestrutura/  JSON, memória, EF Core + SQLite
    │   ├── BichoVirtual.Console/         jogo no terminal
    │   └── BichoVirtual.Api/             API REST + Swagger
    ├── tests/BichoVirtual.Testes/        30 testes (unitários + integração)
    └── Dockerfile
```

## 📚 Como estudar

Cada módulo segue o mesmo formato:

1. **🎯 Objetivos** — o que você vai saber ao final.
2. **Conteúdo** — teoria curta + muitos exemplos de código. **Digite os exemplos**, não copie e cole: a memória muscular conta.
3. **🏋️ Exercícios** — com soluções escondidas em "💡 Solução". Tente de verdade antes de abrir!
4. **🐾 Passo do projeto** — aplica o conteúdo no Bicho Virtual. Ao final do curso, você terá construído o projeto inteiro.

Dicas:

- Crie uma pasta `estudos/` e um projeto console por módulo (`dotnet new console -n Modulo03`).
- Use o **Git** desde o primeiro dia e faça um commit por exercício.
- Travou? Leia a mensagem de erro com calma, pesquise o código (`CS1002`), use o debugger. Só depois peça ajuda — é assim que se aprende.
- Não pule os módulos 06 (encapsulamento) e 11 (async): eles são a base de todo o resto.

## ▶️ Rodando o projeto final

Pré-requisito: [.NET SDK 8](https://dotnet.microsoft.com/download) ou mais novo.

```bash
cd curso-csharp/projeto-final
dotnet test
```

```bash
dotnet run --project src/BichoVirtual.Console
```

```bash
dotnet run --project src/BichoVirtual.Api
```

Para a API, abra no navegador o endereço que aparecer no terminal seguido de `/swagger`.

---

Bons estudos! Comece pelo [Módulo 00](modulos/00-introducao-e-ambiente.md). 🚀
