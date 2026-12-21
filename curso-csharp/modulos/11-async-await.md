# Módulo 11 — Programação assíncrona com `async`/`await`

> **Nível:** Avançado · **Tempo estimado:** 4 h

## 🎯 Objetivos

- Entender o **problema** que a programação assíncrona resolve.
- Usar `Task`, `Task<T>`, `async` e `await`.
- Executar operações em paralelo com `Task.WhenAll`.
- Cancelar operações com `CancellationToken`.
- Evitar os erros clássicos.

---

## 1. O problema

Muitas operações **esperam** por algo externo: ler arquivo, consultar banco, chamar uma API. Durante a espera, a thread fica **parada** sem fazer nada.

- Num app desktop/jogo → a tela **congela**.
- Num servidor web → a thread fica ocupada e o servidor atende **menos usuários**.

Programação assíncrona libera a thread enquanto espera; quando o resultado chega, o código continua de onde parou.

> 🍳 **Analogia:** síncrono é ficar olhando a água ferver. Assíncrono é colocar a água no fogo, ir cortar os legumes, e voltar quando ferver.

> ⚠️ **Assíncrono ≠ paralelo.** Async é sobre *não bloquear enquanto espera I/O*. Paralelismo (vários núcleos calculando ao mesmo tempo) é outra coisa (`Parallel.For`, `Task.Run`).

## 2. `Task` e `async`/`await`

- `Task` = uma operação que vai terminar no futuro.
- `Task<T>` = uma operação que vai terminar e **devolver um T**.
- `async` marca um método que usa `await`.
- `await` = "espere isto terminar **sem bloquear** a thread".

```csharp
async Task<string> BaixarPaginaAsync(string url)
{
    using var http = new HttpClient();
    string html = await http.GetStringAsync(url);   // libera a thread aqui
    return html;                                     // continua quando chega
}

string conteudo = await BaixarPaginaAsync("https://example.com");
Console.WriteLine($"Baixou {conteudo.Length} caracteres");
```

Top-level statements já suportam `await` diretamente.

### Convenções

- Métodos assíncronos terminam com **`Async`**: `SalvarAsync`, `ObterAsync`.
- Retorne `Task` (sem valor) ou `Task<T>` — **nunca `async void`** (exceto em handlers de evento de UI).
- Async "contamina" para cima: se você chama um método async, o seu também deve ser async. **Async all the way.**

### Simulando espera

```csharp
async Task FazerCafeAsync()
{
    Console.WriteLine("Esquentando a água...");
    await Task.Delay(2000);              // espera 2s sem bloquear
    Console.WriteLine("Café pronto ☕");
}
```

## 3. Executando várias tarefas ao mesmo tempo

```csharp
async Task<int> TarefaAsync(string nome, int ms)
{
    Console.WriteLine($"Início {nome}");
    await Task.Delay(ms);
    Console.WriteLine($"Fim {nome}");
    return ms;
}

// ❌ Sequencial: 1s + 2s + 3s = 6s
await TarefaAsync("A", 1000);
await TarefaAsync("B", 2000);
await TarefaAsync("C", 3000);

// ✅ Concorrente: ~3s (o tempo da maior)
var tarefas = new[] { TarefaAsync("A", 1000), TarefaAsync("B", 2000), TarefaAsync("C", 3000) };
int[] resultados = await Task.WhenAll(tarefas);

// A primeira que terminar
Task<int> primeira = await Task.WhenAny(tarefas);
```

Exemplo real — baixar várias páginas:

```csharp
using var http = new HttpClient();
string[] urls = ["https://example.com", "https://dotnet.microsoft.com"];
var downloads = urls.Select(u => http.GetStringAsync(u));
string[] paginas = await Task.WhenAll(downloads);
```

## 4. Cancelamento com `CancellationToken`

Operações longas devem poder ser canceladas (usuário desistiu, requisição HTTP abortada, timeout):

```csharp
async Task ProcessarAsync(CancellationToken ct)
{
    for (int i = 1; i <= 10; i++)
    {
        ct.ThrowIfCancellationRequested();
        Console.WriteLine($"Passo {i}");
        await Task.Delay(500, ct);
    }
}

using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2)); // timeout de 2s
try
{
    await ProcessarAsync(cts.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("Cancelado!");
}
```

> ✅ **Boa prática:** todo método async público aceita `CancellationToken ct = default` como último parâmetro e o repassa adiante. O ASP.NET Core fornece um token automaticamente, cancelado se o cliente desconectar.

## 5. Exceções em código async

Funcionam com `try/catch` normal ao redor do `await`:

```csharp
try
{
    await http.GetStringAsync("https://site-que-nao-existe.xyz");
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"Falhou: {ex.Message}");
}
```

## 6. APIs assíncronas do .NET

```csharp
string texto = await File.ReadAllTextAsync("a.txt");
await File.WriteAllTextAsync("b.txt", texto);

await using var fluxo = File.OpenRead("dados.json");     // await using para IAsyncDisposable
var obj = await JsonSerializer.DeserializeAsync<List<Pet>>(fluxo);
```

### Sincronização: `SemaphoreSlim`

`lock` não funciona com `await` dentro. Para garantir que só uma operação async por vez acesse um recurso:

```csharp
private readonly SemaphoreSlim _trava = new(1, 1);

public async Task SalvarAsync()
{
    await _trava.WaitAsync();
    try { /* acessa o arquivo */ }
    finally { _trava.Release(); }
}
```

### Streams assíncronos (`IAsyncEnumerable`)

```csharp
async IAsyncEnumerable<int> ContarAsync()
{
    for (int i = 0; i < 5; i++)
    {
        await Task.Delay(300);
        yield return i;
    }
}

await foreach (var n in ContarAsync()) Console.WriteLine(n);
```

## 7. ❌ Erros clássicos

| Erro | Problema | Correto |
|---|---|---|
| `tarefa.Result` / `tarefa.Wait()` | Bloqueia a thread; pode causar *deadlock* | `await tarefa` |
| `async void Metodo()` | Exceções derrubam o processo; não dá pra aguardar | `async Task Metodo()` |
| Esquecer o `await` | A tarefa roda "solta", erros somem | Sempre `await` (o compilador avisa: CS4014) |
| `Task.Run` para I/O | Gasta uma thread à toa | Use a API async nativa |
| Novo `HttpClient` a cada requisição em servidores | Esgota sockets | `IHttpClientFactory` (módulo 14) |

---

## 🏋️ Exercícios

1. Simule o preparo de um café da manhã: ferver água (3s), torrar pão (2s), fritar ovo (2s). Faça sequencial e concorrente, e meça com `System.Diagnostics.Stopwatch`.
2. Baixe 3 URLs em paralelo e mostre o tamanho de cada uma. Adicione timeout de 5s com `CancellationTokenSource`.
3. Converta o exercício de tarefas em JSON (módulo 10) para usar `File.ReadAllTextAsync`/`WriteAllTextAsync`.

<details>
<summary>💡 Solução do 1</summary>

```csharp
using System.Diagnostics;

async Task Etapa(string nome, int segundos)
{
    await Task.Delay(segundos * 1000);
    Console.WriteLine($"✔ {nome}");
}

var sw = Stopwatch.StartNew();
await Etapa("Água", 3); await Etapa("Pão", 2); await Etapa("Ovo", 2);
Console.WriteLine($"Sequencial: {sw.Elapsed.TotalSeconds:0.0}s");   // ~7s

sw.Restart();
await Task.WhenAll(Etapa("Água", 3), Etapa("Pão", 2), Etapa("Ovo", 2));
Console.WriteLine($"Concorrente: {sw.Elapsed.TotalSeconds:0.0}s");  // ~3s
```
</details>

## 🐾 Passo do projeto

Torne o repositório assíncrono — é o que permite, mais tarde, trocar o arquivo JSON por um banco de dados sem mudar uma linha do domínio:

```csharp
public interface IBichinhoRepositorio
{
    Task<Bichinho?> ObterAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Bichinho>> ListarAsync(CancellationToken ct = default);
    Task AdicionarAsync(Bichinho bichinho, CancellationToken ct = default);
    Task AtualizarAsync(Bichinho bichinho, CancellationToken ct = default);
    Task<bool> RemoverAsync(Guid id, CancellationToken ct = default);
}
```

No `JsonBichinhoRepositorio` final, repare em:

- `await using var fluxo = File.OpenRead(...)` + `JsonSerializer.DeserializeAsync`.
- `SemaphoreSlim` para que duas operações não escrevam no arquivo ao mesmo tempo.
- `CancellationToken` repassado até a API do .NET.

E o `Program.cs` do console vira simplesmente `await jogo.ExecutarAsync();`.

➡️ Próximo: [Módulo 12 — Testes automatizados](12-testes-automatizados.md)
