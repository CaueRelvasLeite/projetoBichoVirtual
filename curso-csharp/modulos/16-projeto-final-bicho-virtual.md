# Módulo 16 — Projeto final: Bicho Virtual 🐾

> **Nível:** Profissional · **Tempo estimado:** 10–20 h

Chegou a hora de juntar tudo. O **Bicho Virtual** é um jogo de cuidar de um bichinho (no estilo dos clássicos bichinhos de estimação virtuais dos anos 90), implementado como uma solução .NET **profissional**: regras de negócio isoladas, dois front-ends (console e API REST), dois tipos de persistência (JSON e SQLite) e testes automatizados.

O código completo e funcionando está em [`../projeto-final`](../projeto-final). **Recomendação:** tente construir o seu antes de olhar, usando os passos abaixo. Use o pronto como gabarito.

---

## 1. Requisitos do jogo

### Atributos (0 a 100, quanto maior melhor)

| Atributo | Cai com o tempo | Recupera com |
|---|---|---|
| Saciedade (barriga) | −10/h | Ração, petisco |
| Energia | −8/h acordado, **+25/h dormindo** | Dormir |
| Felicidade | −6/h | Brincar, petisco |
| Higiene | −5/h | Banho |
| Saúde | −12/h se barriga, higiene **ou** energia zerarem; +2/h se bem cuidado | Remédio |

Saúde chegou a 0 → o bichinho **morre** (e dispara um evento).

### Ações e regras

| Ação | Efeito | Bloqueada quando |
|---|---|---|
| Alimentar (ração) | +35 barriga, +2 felicidade, +2 saúde | dormindo, morto, barriga ≥ 95 |
| Petiscar | +10 barriga, +15 felicidade, **−3 saúde** | idem |
| Brincar | +20 felicidade, −15 energia, −10 higiene, −5 barriga | dormindo, energia < 15, barriga < 10 |
| Dar banho | higiene = 100, −5 felicidade | dormindo, higiene ≥ 90 |
| Dormir | passa a recuperar energia; acorda sozinho com 100 | já dormindo, energia ≥ 90 |
| Acordar | — | já acordado |
| Medicar | +30 saúde, −10 felicidade | dormindo, saúde ≥ 70 |

### Humor (calculado)

`Morto` → `Doente` (saúde < 40) → `Triste` (felicidade < 25 ou barriga < 20) → `Entediado` (felicidade < 50) → `Radiante` (média ≥ 85) → `Feliz`.

### O tempo é real

Ao abrir o jogo, o tempo que passou desde a última visita é aplicado — se você abandonar o bichinho por dias, ele pode morrer. 😢 (O console tem uma opção "Simular 2 horas" para testar sem esperar.)

---

## 2. Arquitetura

```
projeto-final/
├── BichoVirtual.sln
├── src/
│   ├── BichoVirtual.Dominio/            ← regras (zero dependências externas)
│   │   ├── Bichinho.cs                    entidade principal
│   │   ├── BichinhoDados.cs               snapshot para persistência
│   │   ├── Comida.cs, Resultado.cs        records
│   │   ├── Especie.cs, Humor.cs, Acao.cs  enums
│   │   ├── BichinhoMorreuEventArgs.cs     evento
│   │   ├── IBichinhoRepositorio.cs        contrato de persistência
│   │   └── Servicos/CuidadorDeBichinhos.cs  orquestra repositório + relógio
│   ├── BichoVirtual.Infraestrutura/     ← detalhes técnicos
│   │   ├── Json/JsonBichinhoRepositorio.cs
│   │   ├── Memoria/MemoriaBichinhoRepositorio.cs
│   │   ├── Dados/BichoVirtualDbContext.cs, EfBichinhoRepositorio.cs
│   │   └── DependencyInjection.cs
│   ├── BichoVirtual.Console/            ← jogo no terminal (salva em JSON)
│   └── BichoVirtual.Api/                ← API REST (salva em SQLite) + Swagger
└── tests/
    └── BichoVirtual.Testes/             ← 30 testes: unitários + integração
```

### Mapa: conceito do curso → onde aparece no projeto

| Módulo | Conceito | Onde |
|---|---|---|
| 01 | Constantes, `double`, `Math.Clamp` | `Bichinho.cs` — taxas por hora e `Limitar` |
| 02 | `while(true)` + menu, `switch` | `Jogo.cs` — loops principais |
| 03 | Métodos pequenos, guard clauses | `Bichinho.cs` — cada ação começa com validações |
| 04 | `List`, `Dictionary`, arrays | `MemoriaBichinhoRepositorio`, `OpcoesDeAcao` |
| 05 | Exceções, `DateTimeOffset`, `TimeSpan` | `ValidarNome`, `AtualizarAte`, `Idade` |
| 06 | Encapsulamento, `private set`, construtores | `Bichinho` inteiro |
| 07 | Interfaces, polimorfismo | `IBichinhoRepositorio` com 3 implementações |
| 08 | `enum`, `record`, `record struct`, pattern matching | `Especie`, `Comida`, `Resultado`, `Humor` |
| 09 | Eventos, lambdas, LINQ, delegates | `Morreu`, tabela de ações, consultas |
| 10 | JSON, arquivos, snapshot | `JsonBichinhoRepositorio`, `BichinhoDados` |
| 11 | `async`/`await`, `CancellationToken`, `SemaphoreSlim` | todos os repositórios e o serviço |
| 12 | xUnit, `[Theory]`, `FakeTimeProvider`, `WebApplicationFactory` | `tests/` |
| 13 | SOLID, DI, camadas, `TimeProvider` | estrutura da solution, `DependencyInjection.cs` |
| 14 | Minimal APIs, DTOs, status codes, Swagger | `BichoVirtual.Api` |
| 15 | EF Core, Fluent API, SQLite | `Dados/` |

---

## 3. Roteiro de construção (faça você mesmo)

Cada etapa termina com algo **funcionando**. Faça um commit no Git ao final de cada uma.

### Etapa 1 — Solution e domínio mínimo (módulos 06, 08, 13)

1. Crie a solution e os projetos (comandos no módulo 13).
2. Crie os enums `Especie` e `Humor`, e o record struct `Resultado`.
3. Crie `Bichinho` com `Nome`, os 5 atributos, `EstaVivo` e construtor que valida o nome.
4. Implemente `Alimentar`, `Brincar`, `DarBanho` retornando `Resultado`.

✅ **Pronto quando:** um `Program.cs` de teste cria um bichinho e executa as ações imprimindo as mensagens.

### Etapa 2 — Testes do domínio (módulo 12)

1. Crie o projeto de testes.
2. Escreva um teste para **cada linha** da tabela de regras da seção 1.

✅ **Pronto quando:** `dotnet test` verde. A partir daqui, **toda nova regra começa por um teste**.

### Etapa 3 — O tempo passa (módulos 05, 09)

1. `PassarTempo(TimeSpan)` simulando **minuto a minuto** (por que minuto a minuto? para o bichinho morrer no momento certo, e não "no fim" de um período longo).
2. Dormir/acordar.
3. `Humor` com pattern matching.
4. Evento `Morreu`.
5. `UltimaAtualizacao` + `AtualizarAte(DateTimeOffset agora)`.

✅ **Pronto quando:** teste "abandono de 3 dias mata o bichinho e dispara o evento" passa em milissegundos.

### Etapa 4 — Jogo de console com save (módulos 02, 10, 11)

1. `IBichinhoRepositorio` assíncrona.
2. `BichinhoDados` + `ParaDados()` / `Restaurar()`.
3. `JsonBichinhoRepositorio`.
4. `CuidadorDeBichinhos(IBichinhoRepositorio, TimeProvider)`.
5. `Tela` (só desenha) e `Jogo` (só controla o fluxo).

✅ **Pronto quando:** você adota um bichinho, fecha o jogo, abre de novo e ele está lá — com o tempo descontado.

### Etapa 5 — API REST com banco (módulos 14, 15)

1. `BichoVirtualDbContext` + `EfBichinhoRepositorio`.
2. `AddBichoVirtualComSqlite` (extensão de DI).
3. Endpoints, DTOs, Swagger, ProblemDetails.
4. Testes de integração com `WebApplicationFactory`.

✅ **Pronto quando:** o fluxo adotar → brincar → remover funciona pelo Swagger e pelos testes.

### Etapa 6 — Profissionalizando (módulo 17)

1. README com instruções e prints.
2. GitHub Actions rodando `dotnet test` a cada push.
3. Dockerfile da API.

---

## 4. Rodando o projeto pronto

```bash
cd curso-csharp/projeto-final

dotnet test                                   # 30 testes
dotnet run --project src/BichoVirtual.Console # jogo no terminal
dotnet run --project src/BichoVirtual.Api     # API → abra /swagger
```

Exemplo do console:

```
=== CUIDANDO ===

(^_^)  Faisca (Dragao) - Feliz
Idade: 0d 2h 0min

Barriga    [##################..]    90
Energia    [##########..........]    49
Felicidade [##################..]    90
Higiene    [############........]    60
Saúde      [####################]   100

Faisca comeu ração. Nham nham!

1. Alimentar (ração)
2. Dar petisco
3. Brincar
...
```

---

## 5. Decisões de design (e por quê)

Entender o **porquê** é o que diferencia um profissional. Discuta cada uma:

1. **Setters privados no `Bichinho`.** Impossível colocar `Saude = 500` de fora. Toda mudança passa por uma regra.
2. **`Resultado` em vez de exceções nas ações.** "Está dormindo" não é um erro do programa, é uma situação normal do jogo. Exceções ficam para bugs e entradas inválidas (nome vazio).
3. **`TimeProvider` injetado.** O domínio nunca chama `DateTime.Now`. Isso torna o tempo **testável** (viagem no tempo com `FakeTimeProvider`).
4. **Espécie como `enum`, não herança.** As espécies não têm comportamento diferente. Herança aqui seria complexidade sem benefício. *(Se um dia o dragão puder "cuspir fogo", aí sim vale repensar.)*
5. **Snapshot (`BichinhoDados`) para JSON, mapeamento direto para EF.** Mostra as duas abordagens; o EF Core consegue usar o construtor privado, o `System.Text.Json` não tão facilmente.
6. **Simulação minuto a minuto.** Regras dependentes de estado (saúde cai *só se* a barriga zerou) ficam corretas em qualquer intervalo.
7. **422 para regra de negócio, 400 para dado inválido.** O cliente da API consegue diferenciar "você mandou lixo" de "o bichinho está dormindo".
8. **Domínio sem dependências.** `BichoVirtual.Dominio.csproj` não referencia nenhum pacote. Dá para reaproveitar num app Unity, MAUI ou Blazor sem mudar uma linha.

---

## 6. Ideias de evolução (portfólio!)

Escolha algumas e implemente — cada uma é ótima para conversar numa entrevista:

| Ideia | Conceitos praticados |
|---|---|
| Front-end web (HTML/JS ou **Blazor**) consumindo a API | HTTP, CORS, Blazor |
| Reaproveitar o visual do `Bichinho Virtual.html` deste repositório | integração front/back |
| Contas de usuário (cada tutor com seus bichinhos) | Identity, JWT, relacionamento 1:N |
| Evolução: filhote → adulto → idoso, com taxas diferentes | regras de domínio, testes |
| Minigame "pedra-papel-tesoura" ao brincar | lógica, aleatoriedade testável |
| Notificação quando o bichinho estiver com fome | `BackgroundService`, e-mail/push |
| Tempo real com **SignalR** (status atualiza sozinho na tela) | WebSockets |
| Trocar SQLite por **PostgreSQL** com Docker Compose | Docker, connection strings |
| Deploy na nuvem (Azure App Service, Render, Fly.io) | CI/CD |
| Loja de itens com moedas | novo agregado, transações |
| Ranking de bichinhos mais velhos | LINQ, endpoints de consulta |

➡️ Próximo: [Módulo 17 — Rumo ao nível profissional](17-nivel-profissional.md)
