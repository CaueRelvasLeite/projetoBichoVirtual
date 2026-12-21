# Módulo 05 — Strings, datas e tratamento de erros

> **Nível:** Intermediário · **Tempo estimado:** 3 h

## 🎯 Objetivos

- Manipular texto com os métodos de `string` e `StringBuilder`.
- Trabalhar com `DateTime`, `DateTimeOffset`, `TimeSpan` e `DateOnly`.
- Tratar erros com `try/catch/finally` e lançar exceções próprias.
- Saber **quando** usar exceções e quando não.

---

## 1. Strings em profundidade

Strings são **imutáveis**: todo método que "altera" uma string devolve **uma nova**.

```csharp
string s = "  Olá, Mundo C#!  ";

s.Length;                     // 18
s.Trim();                     // "Olá, Mundo C#!"
s.ToUpper();                  // "  OLÁ, MUNDO C#!  "
s.ToLower();
s.Contains("Mundo");          // true
s.StartsWith("  Olá");        // true
s.Replace("Mundo", "Brasil");
s.Trim().Substring(5, 5);     // "Mundo"
s.IndexOf('M');               // 7
"a,b,c".Split(',');           // ["a", "b", "c"]
string.Join(" - ", ["a", "b"]); // "a - b"
string.IsNullOrWhiteSpace("   "); // true  ← ótimo para validar entradas
"ab".PadLeft(5, '*');         // "***ab"
```

### Comparação ignorando maiúsculas

```csharp
bool igual = "SIM".Equals("sim", StringComparison.OrdinalIgnoreCase); // true
```

### Percorrendo caracteres

```csharp
foreach (char c in "abc") Console.Write($"{c}-");   // a-b-c-
char.IsDigit('5');   // true
char.IsLetter('x');  // true
```

### `StringBuilder` — para montar textos grandes

Concatenar strings num laço cria milhares de objetos. Use `StringBuilder`:

```csharp
using System.Text;

var sb = new StringBuilder();
for (int i = 1; i <= 1000; i++)
    sb.Append(i).Append(',');
string resultado = sb.ToString();
```

### Alinhamento na interpolação

```csharp
Console.WriteLine($"|{"Nome",-10}|{"Nota",6}|");   // -10 = alinha à esquerda em 10
Console.WriteLine($"|{"Ana",-10}|{9.5,6:F1}|");
// |Nome      |  Nota|
// |Ana       |   9.5|
```

## 2. Datas e horas

```csharp
DateTime agora = DateTime.Now;          // hora local
DateTime utc = DateTime.UtcNow;         // UTC (padrão para servidores!)
DateTime natal = new DateTime(2026, 12, 25);

Console.WriteLine(agora.ToString("dd/MM/yyyy HH:mm"));
Console.WriteLine(natal.DayOfWeek);     // Friday

DateTime daqui30 = agora.AddDays(30);
TimeSpan faltam = natal - agora;        // diferença = TimeSpan
Console.WriteLine($"Faltam {faltam.Days} dias");
```

### `TimeSpan` — duração

```csharp
var duracao = TimeSpan.FromMinutes(135);
Console.WriteLine(duracao.Hours);        // 2
Console.WriteLine(duracao.Minutes);      // 15
Console.WriteLine(duracao.TotalHours);   // 2.25
```

### `DateTimeOffset` ✅ e `DateOnly` / `TimeOnly`

- `DateTimeOffset` guarda data + hora + **fuso**. Prefira em sistemas que salvam instantes no tempo (logs, bancos, APIs).
- `DateOnly` (aniversário) e `TimeOnly` (horário de abertura) quando só uma das partes importa.

```csharp
DateTimeOffset instante = DateTimeOffset.UtcNow;
DateOnly aniversario = new(2000, 5, 10);
TimeOnly abre = new(8, 30);
```

### Parse de datas

```csharp
using System.Globalization;

if (DateTime.TryParseExact("25/12/2026", "dd/MM/yyyy",
        CultureInfo.InvariantCulture, DateTimeStyles.None, out var data))
{
    Console.WriteLine(data.ToString("D", new CultureInfo("pt-BR")));
    // sexta-feira, 25 de dezembro de 2026
}
```

## 3. Exceções

Uma **exceção** é um erro em tempo de execução. Se ninguém tratar, o programa **cai**.

```csharp
int[] numeros = [1, 2, 3];
Console.WriteLine(numeros[10]);   // 💥 IndexOutOfRangeException
```

### `try` / `catch` / `finally`

```csharp
try
{
    Console.Write("Número: ");
    int n = int.Parse(Console.ReadLine()!);
    Console.WriteLine(100 / n);
}
catch (FormatException)
{
    Console.WriteLine("Isso não é um número.");
}
catch (DivideByZeroException)
{
    Console.WriteLine("Não dá pra dividir por zero.");
}
catch (Exception ex)              // genérica: sempre por último
{
    Console.WriteLine($"Erro inesperado: {ex.Message}");
}
finally
{
    Console.WriteLine("Sempre executa (com ou sem erro).");
}
```

### Exceções comuns

| Exceção | Quando ocorre |
|---|---|
| `NullReferenceException` | Usar algo que é `null` |
| `ArgumentException` / `ArgumentNullException` | Argumento inválido passado a um método |
| `ArgumentOutOfRangeException` | Valor fora da faixa permitida |
| `InvalidOperationException` | Operação inválida no estado atual |
| `FormatException` | Texto em formato errado (`int.Parse("abc")`) |
| `KeyNotFoundException` | Chave inexistente no dicionário |
| `IOException` / `FileNotFoundException` | Problemas com arquivos |

### Lançando exceções

```csharp
void Sacar(decimal valor)
{
    if (valor <= 0)
        throw new ArgumentOutOfRangeException(nameof(valor), "O valor deve ser positivo.");
    // ...
}

// Atalhos modernos (.NET 6+):
void Processar(string texto)
{
    ArgumentNullException.ThrowIfNull(texto);
    ArgumentException.ThrowIfNullOrWhiteSpace(texto);
}
```

### Exceção personalizada

```csharp
public class SaldoInsuficienteException(decimal saldo, decimal valor)
    : Exception($"Saldo {saldo:C} insuficiente para sacar {valor:C}.")
{
    public decimal Saldo { get; } = saldo;
}
```

### Relançando sem perder o rastro

```csharp
try { /* ... */ }
catch (Exception ex)
{
    Console.WriteLine($"Log: {ex.Message}");
    throw;          // ✅ mantém o stack trace original
    // throw ex;    // ❌ perde a origem do erro
}
```

### Filtros de exceção

```csharp
catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
{
    Console.WriteLine("Não encontrado.");
}
```

## 4. Quando **não** usar exceções

Exceções são para situações **excepcionais**. Para coisas esperadas (usuário digitou errado, item não existe), prefira:

- `TryParse`, `TryGetValue` (padrão **Try**).
- Retornar `null` ou um objeto **Resultado** (usaremos no projeto: `Resultado.Falha("Está dormindo")`).

Regras práticas:

- ❌ Nunca use `catch` vazio (`catch { }`) — esconde bugs.
- ❌ Não use exceções para controlar o fluxo normal do programa.
- ✅ Capture só o que você sabe tratar; deixe o resto subir.
- ✅ Valide argumentos no início dos métodos (*fail fast*).

---

## 🏋️ Exercícios

1. Leia uma frase e mostre: número de palavras, número de vogais e a frase invertida.
2. Verifique se uma palavra é **palíndromo** (ignorando maiúsculas e espaços): "Ame a ema".
3. Leia a data de nascimento (dd/MM/yyyy) e calcule a idade exata em anos. Trate datas inválidas.
4. Crie um método `Sacar(decimal saldo, decimal valor)` que lança `SaldoInsuficienteException`, e um programa que trata essa exceção.

<details>
<summary>💡 Soluções 2 e 3</summary>

```csharp
bool EhPalindromo(string texto)
{
    var limpo = texto.Replace(" ", "").ToLowerInvariant();
    var invertido = new string(limpo.Reverse().ToArray());
    return limpo == invertido;
}

int CalcularIdade(DateOnly nascimento, DateOnly hoje)
{
    int idade = hoje.Year - nascimento.Year;
    if (nascimento > hoje.AddYears(-idade)) idade--;   // ainda não fez aniversário
    return idade;
}
```
</details>

## 🐾 Passo do projeto

1. **Valide o nome** do bichinho (2 a 20 caracteres, sem espaços nas pontas):

```csharp
string ValidarNome(string? nome)
{
    var limpo = nome?.Trim() ?? "";
    if (limpo.Length is < 2 or > 20)
        throw new ArgumentException("O nome deve ter entre 2 e 20 caracteres.");
    return limpo;
}
```

2. **O tempo real passa:** guarde quando foi a última visita e calcule quanto tempo passou:

```csharp
DateTimeOffset ultimaVisita = DateTimeOffset.UtcNow.AddHours(-3); // simula 3h atrás
TimeSpan passou = DateTimeOffset.UtcNow - ultimaVisita;
saciedade = Math.Clamp(saciedade - 10 * passou.TotalHours, 0, 100);
Console.WriteLine($"Você ficou {passou.TotalHours:0.0}h fora. {nome} sentiu fome!");
```

Esse é exatamente o mecanismo de `Bichinho.AtualizarAte(agora)` do projeto final.

➡️ Próximo: [Módulo 06 — POO: classes e objetos](06-poo-classes-objetos.md)
