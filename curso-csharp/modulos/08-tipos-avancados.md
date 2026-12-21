# Módulo 08 — Tipos avançados: enum, struct, record, generics, nullable e pattern matching

> **Nível:** Intermediário → Avançado · **Tempo estimado:** 5 h

## 🎯 Objetivos

- Usar `enum` para valores nomeados.
- Saber quando usar `struct`, `class` e `record`.
- Escrever código **genérico** reutilizável.
- Dominar *nullable reference types*.
- Usar **pattern matching** moderno.

---

## 1. `enum`

Um conjunto fixo de constantes com nome. Acabou o "número mágico" e a string frágil:

```csharp
public enum Status { Pendente, Pago, Enviado, Entregue, Cancelado }

Status s = Status.Pago;

if (s == Status.Pago) Console.WriteLine("Pode enviar!");

string texto = s.ToString();                      // "Pago"
Status lido = Enum.Parse<Status>("Enviado");
bool ok = Enum.TryParse<Status>("xyz", out var r); // false
Status[] todos = Enum.GetValues<Status>();

int numero = (int)Status.Enviado;                 // 2 (começa em 0)
```

Com `switch` expression, o compilador **avisa** se você esquecer um caso:

```csharp
string Icone(Status s) => s switch
{
    Status.Pendente => "⏳",
    Status.Pago => "💳",
    Status.Enviado => "🚚",
    Status.Entregue => "📦",
    Status.Cancelado => "❌",
    _ => throw new ArgumentOutOfRangeException(nameof(s))
};
```

### Flags (combinações)

```csharp
[Flags]
public enum Permissao { Nenhuma = 0, Ler = 1, Escrever = 2, Excluir = 4 }

var p = Permissao.Ler | Permissao.Escrever;
bool podeEscrever = p.HasFlag(Permissao.Escrever);   // true
```

## 2. `struct`

Tipo de **valor** (copiado ao atribuir), ideal para dados **pequenos e imutáveis**:

```csharp
public readonly struct Coordenada(double latitude, double longitude)
{
    public double Latitude { get; } = latitude;
    public double Longitude { get; } = longitude;
}
```

Exemplos do próprio .NET: `int`, `DateTime`, `TimeSpan`, `Guid`.

Use `struct` quando: representa um único valor, é pequeno (≤ 16 bytes como referência), imutável e criado em grande quantidade. **Na dúvida, use `class`** (ou `record`).

## 3. `record` ✅

Feito para **dados**. Vem de brinde com:

- **Igualdade por valor** (dois records com os mesmos dados são iguais).
- `ToString()` legível.
- **Imutabilidade** fácil e cópia com `with`.
- Desconstrução.

```csharp
public record Endereco(string Rua, string Cidade, string Cep);

var e1 = new Endereco("Rua A", "Recife", "50000-000");
var e2 = new Endereco("Rua A", "Recife", "50000-000");

Console.WriteLine(e1 == e2);   // true  (com class seria false!)
Console.WriteLine(e1);         // Endereco { Rua = Rua A, Cidade = Recife, Cep = 50000-000 }

var e3 = e1 with { Cidade = "Olinda" };   // cópia alterando um campo
var (rua, cidade, _) = e1;                // desconstrução
```

- `record` (ou `record class`) → tipo referência.
- `record struct` → tipo valor.

### Class x struct x record — resumo

| Use | Quando |
|---|---|
| `class` | Entidades com **identidade** e comportamento que mudam ao longo do tempo (Cliente, Pedido, **Bichinho**) |
| `record` | **Dados**: DTOs, mensagens, configurações, *value objects* (Endereço, Dinheiro, **Comida**) |
| `struct` / `record struct` | Valores pequenos e muito usados (Coordenada, **Resultado**) |

## 4. Generics

Escreva **uma vez**, funcione para **qualquer tipo**, com segurança de tipos. Você já usa: `List<T>`, `Dictionary<TKey,TValue>`.

### Métodos genéricos

```csharp
T Maior<T>(T a, T b) where T : IComparable<T> =>
    a.CompareTo(b) >= 0 ? a : b;

Maior(3, 7);            // 7
Maior("ana", "bia");    // "bia"
```

### Classes genéricas

```csharp
public class Caixa<T>
{
    private readonly List<T> _itens = [];
    public void Guardar(T item) => _itens.Add(item);
    public T? Primeiro() => _itens.FirstOrDefault();
    public int Quantidade => _itens.Count;
}

var caixaDeNumeros = new Caixa<int>();
caixaDeNumeros.Guardar(42);
// caixaDeNumeros.Guardar("texto");   // ❌ erro de compilação — segurança de tipos!
```

### Restrições (`where`)

| Restrição | Significa |
|---|---|
| `where T : class` | T é tipo referência |
| `where T : struct` | T é tipo valor |
| `where T : new()` | T tem construtor sem parâmetros |
| `where T : IAlgo` | T implementa a interface |
| `where T : notnull` | T não pode ser anulável |

Exemplo real — um repositório genérico:

```csharp
public interface IEntidade { Guid Id { get; } }

public class Repositorio<T> where T : IEntidade
{
    private readonly Dictionary<Guid, T> _dados = new();
    public void Salvar(T item) => _dados[item.Id] = item;
    public T? Obter(Guid id) => _dados.GetValueOrDefault(id);
}
```

## 5. Nullable

### Tipos de valor anuláveis

```csharp
int? idade = null;            // Nullable<int>
if (idade.HasValue) Console.WriteLine(idade.Value);
int certa = idade ?? 0;       // valor padrão
```

### Nullable reference types (NRT)

Com `<Nullable>enable</Nullable>`, o compilador distingue:

```csharp
string nome = "Ana";          // nunca deveria ser null
string? apelido = null;       // pode ser null

Console.WriteLine(apelido.Length);    // ⚠️ warning: possível null
Console.WriteLine(apelido?.Length);   // ✅
if (apelido is not null) Console.WriteLine(apelido.Length);  // ✅ compilador entende

string certeza = apelido!;    // ! = "confia em mim" (use raramente!)
```

### Operadores de null

```csharp
x?.Metodo()        // chama só se x não for null
x ?? padrao        // x, ou padrão se null
x ??= padrao;      // atribui se x for null
x!                 // suprime o aviso (perigoso)
```

> 🎯 Trate **todos** os avisos de null como erros. Em projetos profissionais é comum `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`.

## 6. Pattern matching

Teste a **forma** de um valor de maneira declarativa.

```csharp
object o = 42;

// Padrão de tipo
if (o is int n && n > 10) Console.WriteLine($"Inteiro grande: {n}");

// Padrões relacionais e lógicos
string Faixa(int nota) => nota switch
{
    < 0 or > 10 => "inválida",
    >= 7 => "aprovado",
    >= 5 => "recuperação",
    _ => "reprovado"
};

// Padrão de propriedade
record Pedido(decimal Total, string Pais, bool Vip);

decimal Frete(Pedido p) => p switch
{
    { Vip: true } => 0,
    { Pais: "BR", Total: >= 200 } => 0,
    { Pais: "BR" } => 20,
    _ => 80
};

// Padrão posicional (tuplas)
string Quadrante(int x, int y) => (x, y) switch
{
    (0, 0) => "origem",
    ( > 0, > 0) => "1º",
    ( < 0, > 0) => "2º",
    ( < 0, < 0) => "3º",
    ( > 0, < 0) => "4º",
    _ => "sobre um eixo"
};

// Padrão de lista (C# 11)
int[] numeros = [1, 2, 3];
if (numeros is [1, .., var ultimo]) Console.WriteLine($"Começa com 1 e termina com {ultimo}");
```

---

## 🏋️ Exercícios

1. Crie `enum DiaDaSemana` e um método que diz se é dia útil usando pattern matching (`is DiaDaSemana.Sabado or DiaDaSemana.Domingo`).
2. Crie `record Dinheiro(decimal Valor, string Moeda)` com um método `Somar` que lança exceção se as moedas forem diferentes. Teste a igualdade.
3. Crie uma classe genérica `Pilha<T>` com `Empilhar`, `Desempilhar` (lança exceção se vazia) e `TentarDesempilhar(out T item)`.
4. Usando padrão de propriedade, calcule o preço do ingresso: criança (<12) meia, idoso (≥60) meia, estudante meia, terça-feira 30% off para todos.

<details>
<summary>💡 Solução do 2 e 3</summary>

```csharp
public record Dinheiro(decimal Valor, string Moeda)
{
    public Dinheiro Somar(Dinheiro outro)
    {
        if (outro.Moeda != Moeda) throw new InvalidOperationException("Moedas diferentes.");
        return this with { Valor = Valor + outro.Valor };
    }
}

public class Pilha<T>
{
    private readonly List<T> _itens = [];
    public int Quantidade => _itens.Count;
    public void Empilhar(T item) => _itens.Add(item);

    public T Desempilhar()
    {
        if (!TentarDesempilhar(out var item)) throw new InvalidOperationException("Pilha vazia.");
        return item;
    }

    public bool TentarDesempilhar(out T item)
    {
        if (_itens.Count == 0) { item = default!; return false; }
        item = _itens[^1];
        _itens.RemoveAt(_itens.Count - 1);
        return true;
    }
}
```
</details>

## 🐾 Passo do projeto

Aplicando cada conceito no Bicho Virtual (todos esses arquivos existem em `projeto-final/src/BichoVirtual.Dominio/`):

```csharp
// enum: espécies, humores e ações
public enum Especie { Gato, Cachorro, Dragao, Coelho }
public enum Humor { Radiante, Feliz, Entediado, Triste, Doente, Morto }

// record: dados imutáveis de uma comida
public sealed record Comida(string Nome, double Saciedade, double Felicidade, double Saude)
{
    public static readonly Comida Racao = new("Ração", 35, 2, 2);
    public static readonly Comida Petisco = new("Petisco", 10, 15, -3);
}

// record struct: resultado de uma ação (sem exceções para regras de negócio!)
public readonly record struct Resultado(bool Sucesso, string Mensagem)
{
    public static Resultado Ok(string m) => new(true, m);
    public static Resultado Falha(string m) => new(false, m);
}
```

E o humor do bichinho vira uma **propriedade calculada com pattern matching**:

```csharp
public Humor Humor => this switch
{
    { EstaVivo: false } => Humor.Morto,
    { Saude: < 40 } => Humor.Doente,
    { Felicidade: < 25 } or { Saciedade: < 20 } => Humor.Triste,
    { Felicidade: < 50 } => Humor.Entediado,
    _ when Media >= 85 => Humor.Radiante,
    _ => Humor.Feliz
};
```

As ações passam a devolver `Resultado`:

```csharp
public Resultado Brincar()
{
    if (!EstaVivo) return Resultado.Falha($"{Nome} não está mais entre nós.");
    if (Dormindo) return Resultado.Falha($"{Nome} está dormindo. Shhh!");
    if (Energia < 15) return Resultado.Falha($"{Nome} está cansado demais para brincar.");

    Felicidade = Limitar(Felicidade + 20);
    Energia = Limitar(Energia - 15);
    return Resultado.Ok($"{Nome} brincou e se divertiu muito!");
}
```

➡️ Próximo: [Módulo 09 — Delegates, lambdas, eventos e LINQ](09-delegates-lambdas-eventos-linq.md)
