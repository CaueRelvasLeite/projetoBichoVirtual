# Módulo 12 — Testes automatizados com xUnit

> **Nível:** Avançado · **Tempo estimado:** 4 h

## 🎯 Objetivos

- Entender por que testes automatizados são indispensáveis profissionalmente.
- Escrever testes unitários com **xUnit**.
- Organizar testes com o padrão **AAA**.
- Usar `[Theory]` para testar muitos casos.
- Isolar dependências com **fakes** (incluindo o relógio!).
- Escrever um **teste de integração** de API.

---

## 1. Por que testar?

- **Confiança para mudar:** refatorou? Rode os testes. Verde = nada quebrou.
- **Documentação viva:** o teste `Nao_brinca_quando_esta_cansado` explica a regra melhor que um comentário.
- **Design melhor:** código difícil de testar geralmente está mal desenhado (acoplado demais).
- **Mercado:** empresas esperam que você escreva testes. Pull requests sem testes costumam ser recusados.

### A pirâmide de testes

```
        /\        E2E (poucos, lentos) — simulam o usuário
       /  \
      /----\      Integração — várias partes juntas (API + banco)
     /      \
    /--------\    Unitários (muitos, rápidos) — uma classe/método isolado
```

## 2. Criando o projeto de testes

```bash
dotnet new xunit -n MeuApp.Testes
dotnet add MeuApp.Testes reference MeuApp
dotnet test
```

## 3. Primeiro teste

Código a testar:

```csharp
public class Calculadora
{
    public int Somar(int a, int b) => a + b;
    public int Dividir(int a, int b) =>
        b == 0 ? throw new DivideByZeroException() : a / b;
}
```

Teste:

```csharp
public class CalculadoraTestes
{
    [Fact]
    public void Somar_dois_numeros_retorna_a_soma()
    {
        // Arrange (preparar)
        var calc = new Calculadora();

        // Act (agir)
        var resultado = calc.Somar(2, 3);

        // Assert (verificar)
        Assert.Equal(5, resultado);
    }

    [Fact]
    public void Dividir_por_zero_lanca_excecao()
    {
        var calc = new Calculadora();
        Assert.Throws<DivideByZeroException>(() => calc.Dividir(10, 0));
    }
}
```

- `[Fact]` = um teste.
- Padrão **AAA**: *Arrange, Act, Assert*. Deixa todo teste com a mesma estrutura.
- **Nome do teste** descreve o cenário e o resultado esperado. Em PT-BR com `_` fica muito legível.

## 4. Asserts mais usados

```csharp
Assert.Equal(esperado, atual);
Assert.NotEqual(a, b);
Assert.True(condicao);
Assert.False(condicao);
Assert.Null(obj);
Assert.NotNull(obj);
Assert.Contains("texto", frase);
Assert.Contains(item, colecao);
Assert.Empty(colecao);
Assert.Single(colecao);
Assert.InRange(valor, min, max);
Assert.Equal(0.3, 0.1 + 0.2, precision: 10);   // double com tolerância
Assert.Throws<TipoExcecao>(() => ...);
await Assert.ThrowsAsync<TipoExcecao>(() => metodoAsync());
Assert.IsType<Cachorro>(animal);
```

> Bibliotecas como **FluentAssertions** / **Shouldly** permitem `resultado.Should().Be(5)` — muito populares no mercado.

## 5. `[Theory]` — vários casos, um teste

```csharp
[Theory]
[InlineData(2, 3, 5)]
[InlineData(-1, 1, 0)]
[InlineData(0, 0, 0)]
public void Somar_varios_casos(int a, int b, int esperado)
{
    Assert.Equal(esperado, new Calculadora().Somar(a, b));
}
```

## 6. Setup e limpeza

O xUnit cria **uma nova instância da classe de teste para cada teste** — isolamento garantido. Use o construtor para preparar e `IDisposable` para limpar:

```csharp
public class ArquivoTestes : IDisposable
{
    private readonly string _arquivo = Path.GetTempFileName();

    [Fact]
    public void Grava_e_le() { /* usa _arquivo */ }

    public void Dispose() => File.Delete(_arquivo);
}
```

Para compartilhar algo caro entre testes (ex.: subir a API), use `IClassFixture<T>`.

## 7. Testes assíncronos

```csharp
[Fact]
public async Task Obter_retorna_item_salvo()
{
    var repo = new MemoriaRepositorio();
    await repo.SalvarAsync(new Item("A"));

    var item = await repo.ObterAsync("A");

    Assert.NotNull(item);
}
```

## 8. Isolando dependências: fakes e mocks

Um teste unitário **não deve** depender de banco, rede, disco ou... **do relógio**. Como testar "depois de 3 horas o bichinho fica com fome" sem esperar 3 horas?

Resposta: o código não chama `DateTime.Now` diretamente. Ele **recebe** um relógio (injeção de dependência):

```csharp
public class Saudacao(TimeProvider relogio)
{
    public string Obter() => relogio.GetLocalNow().Hour < 12 ? "Bom dia" : "Boa tarde";
}
```

- Em produção: `new Saudacao(TimeProvider.System)`.
- No teste: um relógio falso que você controla — `FakeTimeProvider` (pacote `Microsoft.Extensions.TimeProvider.Testing`):

```csharp
[Fact]
public void De_manha_diz_bom_dia()
{
    var relogio = new FakeTimeProvider(new DateTimeOffset(2026, 1, 1, 9, 0, 0, TimeSpan.Zero));
    relogio.SetLocalTimeZone(TimeZoneInfo.Utc);

    Assert.Equal("Bom dia", new Saudacao(relogio).Obter());

    relogio.Advance(TimeSpan.FromHours(5));   // ⏩ viagem no tempo
    Assert.Equal("Boa tarde", new Saudacao(relogio).Obter());
}
```

### Fake x Mock

- **Fake:** implementação simples e funcional (ex.: repositório em memória).
- **Mock:** objeto gerado por biblioteca que registra chamadas e permite verificar interações (**Moq**, **NSubstitute**):

```csharp
// NSubstitute
var notificador = Substitute.For<INotificador>();
var servico = new ServicoDePedidos(notificador);
servico.Finalizar("Ana");
notificador.Received(1).Enviar("Ana", Arg.Any<string>());
```

Prefira fakes simples quando possível; use mocks para verificar *interações*.

## 9. Teste de integração de API

`WebApplicationFactory<Program>` (pacote `Microsoft.AspNetCore.Mvc.Testing`) sobe a API inteira **em memória** e te dá um `HttpClient`:

```csharp
public class ApiTestes(WebApplicationFactory<Program> fabrica)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Get_raiz_responde()
    {
        var cliente = fabrica.CreateClient();
        var resposta = await cliente.GetAsync("/bichinhos");
        resposta.EnsureSuccessStatusCode();
    }
}
```

## 10. Cobertura e TDD

```bash
dotnet test --collect:"XPlat Code Coverage"
```

**TDD (Test-Driven Development):** escreva o teste **antes** do código.
1. 🔴 Escreva um teste que falha.
2. 🟢 Escreva o mínimo de código para passar.
3. 🔵 Refatore com segurança.

Mesmo que não pratique TDD sempre, tente uma vez — muda a forma como você pensa em design.

---

## 🏋️ Exercícios

1. Escreva testes para a `ContaBancaria` do módulo 06: depósito, saque com e sem saldo, transferência, valores inválidos.
2. Use `[Theory]` para testar `EhPrimo` com 10 números.
3. Pratique TDD: implemente `string Fizzbuzz(int n)` escrevendo **primeiro** os testes.

## 🐾 Passo do projeto

O projeto final tem **30 testes**, divididos em três níveis. Rode:

```bash
cd projeto-final
dotnet test
```

| Arquivo | Tipo | O que mostra |
|---|---|---|
| [`BichinhoTestes.cs`](../projeto-final/tests/BichoVirtual.Testes/BichinhoTestes.cs) | Unitário | Regras do domínio, `[Theory]`, eventos, simulação de dias em milissegundos |
| [`CuidadorDeBichinhosTestes.cs`](../projeto-final/tests/BichoVirtual.Testes/CuidadorDeBichinhosTestes.cs) | Unitário com fakes | `FakeTimeProvider` + repositório em memória |
| [`JsonBichinhoRepositorioTestes.cs`](../projeto-final/tests/BichoVirtual.Testes/JsonBichinhoRepositorioTestes.cs) | Integração (disco) | Grava/lê arquivo real em pasta temporária |
| [`ApiTestes.cs`](../projeto-final/tests/BichoVirtual.Testes/ApiTestes.cs) | Integração (HTTP + SQLite) | Fluxo completo: adotar → agir → remover |

Exemplo do teste mais legal — viajar no tempo:

```csharp
[Fact]
public async Task Obter_aplica_o_tempo_que_passou_desde_a_ultima_visita()
{
    var mimi = await _cuidador.AdotarAsync("Mimi", Especie.Gato);

    _relogio.Advance(TimeSpan.FromHours(3));
    var depois = await _cuidador.ObterAsync(mimi.Id);

    Assert.Equal(TimeSpan.FromHours(3), depois!.Idade);
    Assert.Equal(50, depois.Saciedade, precision: 6);   // 80 - 3h × 10
}
```

**Desafio:** escreva um teste para a regra "bichinho dormindo não pode tomar remédio" e outro para "petisco diminui a saúde".

➡️ Próximo: [Módulo 13 — Boas práticas, SOLID e injeção de dependência](13-boas-praticas-solid-di.md)
