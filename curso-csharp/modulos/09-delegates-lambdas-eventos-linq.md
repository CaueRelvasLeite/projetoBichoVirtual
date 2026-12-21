# Módulo 09 — Delegates, lambdas, eventos e LINQ

> **Nível:** Intermediário → Avançado · **Tempo estimado:** 6 h

## 🎯 Objetivos

- Tratar **funções como valores** (delegates, `Func`, `Action`).
- Escrever **expressões lambda**.
- Criar e assinar **eventos**.
- Consultar coleções com **LINQ** — uma das ferramentas mais poderosas do C#.

---

## 1. Delegates: funções como valores

Um *delegate* é uma variável que guarda uma **referência para um método**.

```csharp
int Dobro(int x) => x * 2;
int Quadrado(int x) => x * x;

Func<int, int> operacao = Dobro;     // guarda o método (sem os parênteses!)
Console.WriteLine(operacao(5));      // 10

operacao = Quadrado;
Console.WriteLine(operacao(5));      // 25
```

### Os delegates prontos

| Tipo | Assinatura | Exemplo |
|---|---|---|
| `Action` | sem parâmetros, sem retorno | `Action ola = () => Console.WriteLine("oi");` |
| `Action<T1, T2...>` | parâmetros, sem retorno | `Action<string> log = m => Console.WriteLine(m);` |
| `Func<TResult>` | sem parâmetros, com retorno | `Func<DateTime> agora = () => DateTime.Now;` |
| `Func<T1, ..., TResult>` | parâmetros + retorno (**o último é o retorno**) | `Func<int, int, int> soma = (a, b) => a + b;` |
| `Predicate<T>` | `T → bool` | `Predicate<int> par = n => n % 2 == 0;` |

### Por que isso importa? Passar comportamento como parâmetro

```csharp
List<int> Filtrar(List<int> numeros, Func<int, bool> criterio)
{
    var resultado = new List<int>();
    foreach (var n in numeros)
        if (criterio(n)) resultado.Add(n);
    return resultado;
}

var nums = new List<int> { 1, 5, 8, 12, 15, 20 };
var pares = Filtrar(nums, n => n % 2 == 0);       // [8, 12, 20]
var grandes = Filtrar(nums, n => n > 10);         // [12, 15, 20]
```

Um único método `Filtrar` serve para **qualquer** critério. Isso é exatamente o que o LINQ faz.

## 2. Expressões lambda

Funções anônimas, escritas inline:

```csharp
Func<int, int> dobro = x => x * 2;                    // um parâmetro
Func<int, int, int> soma = (a, b) => a + b;           // vários
Action saudacao = () => Console.WriteLine("Olá!");    // nenhum
Func<int, string> classifica = n =>                   // corpo com bloco
{
    if (n < 0) return "negativo";
    return n == 0 ? "zero" : "positivo";
};

var multiplicar = (int a, int b) => a * b;            // tipo inferido (C# 10)
```

### Closures

Lambdas "capturam" variáveis de fora:

```csharp
int contador = 0;
Action incrementar = () => contador++;
incrementar(); incrementar();
Console.WriteLine(contador);   // 2
```

## 3. Eventos

Eventos implementam o padrão **Observer**: um objeto **avisa** que algo aconteceu e quem estiver interessado **reage** — sem que o emissor conheça os ouvintes.

```csharp
public class Termometro
{
    // 1. Declara o evento
    public event EventHandler<double>? TemperaturaAlta;

    public void Registrar(double graus)
    {
        Console.WriteLine($"Temperatura: {graus}°C");
        if (graus > 38)
            TemperaturaAlta?.Invoke(this, graus);   // 2. Dispara (?. = só se alguém assinou)
    }
}

var termometro = new Termometro();

// 3. Assina (+=)
termometro.TemperaturaAlta += (sender, graus) => Console.WriteLine($"🚨 Alerta! {graus}°C");
termometro.TemperaturaAlta += (_, graus) => File.AppendAllText("log.txt", $"{graus}\n");

termometro.Registrar(36.5);
termometro.Registrar(39.2);   // dispara os dois ouvintes
```

- `+=` assina, `-=` cancela a assinatura.
- Somente a própria classe pode **disparar** o evento (diferente de um delegate público).
- Convenção: `EventHandler<TEventArgs>`, com uma classe `XxxEventArgs : EventArgs` para os dados.

> ⚠️ Esquecer de fazer `-=` em objetos de vida longa pode causar *memory leaks* — o emissor mantém o ouvinte vivo.

## 4. LINQ — Language Integrated Query

LINQ permite consultar **qualquer coleção** (listas, arrays, banco de dados, XML) com a mesma sintaxe.

```csharp
record Produto(string Nome, string Categoria, decimal Preco, int Estoque);

var produtos = new List<Produto>
{
    new("Notebook", "Eletrônicos", 4500, 3),
    new("Mouse", "Eletrônicos", 80, 50),
    new("Cadeira", "Móveis", 900, 0),
    new("Mesa", "Móveis", 1200, 5),
    new("Fone", "Eletrônicos", 300, 12),
};
```

### Operadores essenciais

```csharp
// Where — filtrar
var emEstoque = produtos.Where(p => p.Estoque > 0);

// Select — transformar (projetar)
var nomes = produtos.Select(p => p.Nome);
var resumo = produtos.Select(p => new { p.Nome, ValorTotal = p.Preco * p.Estoque });

// OrderBy / OrderByDescending / ThenBy — ordenar
var porPreco = produtos.OrderByDescending(p => p.Preco).ThenBy(p => p.Nome);

// Elemento único
var primeiro = produtos.First();                              // 💥 se vazio
var caro = produtos.FirstOrDefault(p => p.Preco > 10_000);    // null se não achar
var mouse = produtos.Single(p => p.Nome == "Mouse");          // 💥 se 0 ou >1

// Testes
bool algumSemEstoque = produtos.Any(p => p.Estoque == 0);     // true
bool todosPositivos = produtos.All(p => p.Preco > 0);         // true

// Agregações
int quantidade = produtos.Count(p => p.Categoria == "Móveis"); // 2
decimal total = produtos.Sum(p => p.Preco * p.Estoque);
decimal media = produtos.Average(p => p.Preco);
decimal maisCaro = produtos.Max(p => p.Preco);
var produtoMaisCaro = produtos.MaxBy(p => p.Preco);           // .NET 6+

// Paginação
var pagina2 = produtos.Skip(2).Take(2);

// Agrupamento
var porCategoria = produtos
    .GroupBy(p => p.Categoria)
    .Select(g => new { Categoria = g.Key, Quantidade = g.Count(), Total = g.Sum(p => p.Preco) });

foreach (var g in porCategoria)
    Console.WriteLine($"{g.Categoria}: {g.Quantidade} itens, {g.Total:C}");

// Outros úteis
var categorias = produtos.Select(p => p.Categoria).Distinct();
var lookup = produtos.ToDictionary(p => p.Nome);              // Nome → Produto
var lotes = produtos.Chunk(2);                                // grupos de 2
```

### Encadeando — lê-se como uma frase

```csharp
var top3Eletronicos = produtos
    .Where(p => p.Categoria == "Eletrônicos" && p.Estoque > 0)
    .OrderByDescending(p => p.Preco)
    .Take(3)
    .Select(p => $"{p.Nome} ({p.Preco:C})")
    .ToList();
```

### Sintaxe de consulta (query syntax)

Alternativa parecida com SQL — o resultado é o mesmo:

```csharp
var consulta =
    from p in produtos
    where p.Estoque > 0
    orderby p.Preco descending
    select p.Nome;
```

### ⚠️ Execução adiada (deferred execution)

A maioria dos operadores LINQ **não executa na hora**: monta uma "receita" que só roda quando você percorre o resultado.

```csharp
var lista = new List<int> { 1, 2, 3 };
var maiores = lista.Where(n => n > 1);   // nada executou ainda
lista.Add(10);
Console.WriteLine(maiores.Count());      // 3 → inclui o 10!

var fotografia = lista.Where(n => n > 1).ToList();  // ToList/ToArray executa agora
```

Cuidado ao percorrer o mesmo `IEnumerable` várias vezes: a consulta roda de novo a cada vez. Se for usar mais de uma vez, materialize com `.ToList()`.

---

## 🏋️ Exercícios

Use a lista de produtos acima:

1. Nomes dos produtos com preço entre 100 e 1000, em ordem alfabética.
2. Valor total em estoque por categoria.
3. O produto mais barato que tem estoque.
4. Existe algum produto de "Móveis" com mais de 3 unidades?
5. Crie uma classe `Cronometro` com evento `Tick` disparado a cada segundo por N segundos (use `Thread.Sleep(1000)`), e assine para imprimir o tempo.

<details>
<summary>💡 Soluções 1–4</summary>

```csharp
var r1 = produtos.Where(p => p.Preco is >= 100 and <= 1000).OrderBy(p => p.Nome).Select(p => p.Nome);

var r2 = produtos.GroupBy(p => p.Categoria)
                 .ToDictionary(g => g.Key, g => g.Sum(p => p.Preco * p.Estoque));

var r3 = produtos.Where(p => p.Estoque > 0).MinBy(p => p.Preco);

var r4 = produtos.Any(p => p.Categoria == "Móveis" && p.Estoque > 3);
```
</details>

## 🐾 Passo do projeto

### Evento: o bichinho avisa quando morre

```csharp
public sealed class BichinhoMorreuEventArgs(string nome, TimeSpan idade) : EventArgs
{
    public string Nome { get; } = nome;
    public TimeSpan Idade { get; } = idade;
}

public sealed class Bichinho
{
    public event EventHandler<BichinhoMorreuEventArgs>? Morreu;

    private void AlterarSaude(double delta)
    {
        var estavaVivo = EstaVivo;
        Saude = Limitar(Saude + delta);
        if (estavaVivo && !EstaVivo)
            Morreu?.Invoke(this, new BichinhoMorreuEventArgs(Nome, Idade));
    }
}

// Quem usa decide o que fazer (o Bichinho não sabe se é console, API, e-mail...)
rex.Morreu += (_, e) => Console.WriteLine($"{e.Nome} viveu {e.Idade.TotalHours:0} horas. 😢");
```

### LINQ: estatísticas do "abrigo"

```csharp
var vivos = bichinhos.Where(b => b.EstaVivo).ToList();
var maisFeliz = vivos.MaxBy(b => b.Felicidade);
var precisamDeAtencao = vivos.Where(b => b.Humor is Humor.Triste or Humor.Doente)
                             .Select(b => b.Nome);
var porEspecie = bichinhos.GroupBy(b => b.Especie)
                          .Select(g => $"{g.Key}: {g.Count()}");
```

### Delegates: mapa de ações do menu

Em vez de um `switch` gigante, uma tabela de opções (veja `Jogo.cs` no projeto final):

```csharp
var acoes = new Dictionary<string, Func<Bichinho, Resultado>>
{
    ["1"] = b => b.Alimentar(Comida.Racao),
    ["2"] = b => b.Brincar(),
    ["3"] = b => b.DarBanho(),
};

if (acoes.TryGetValue(opcao, out var acao))
    Console.WriteLine(acao(rex).Mensagem);
```

➡️ Próximo: [Módulo 10 — Arquivos e JSON](10-arquivos-e-json.md)
