# Módulo 01 — Variáveis, tipos e operadores

> **Nível:** Iniciante · **Tempo estimado:** 3 h

## 🎯 Objetivos

- Declarar variáveis e constantes.
- Conhecer os tipos primitivos e quando usar cada um.
- Usar operadores aritméticos, de comparação e lógicos.
- Ler dados do usuário e converter tipos.

---

## 1. Variáveis

Uma variável é um "espaço com nome" na memória que guarda um valor.

```csharp
int idade = 25;          // tipo nome = valor;
string nome = "Ana";
idade = 26;              // pode mudar o valor (mas não o tipo!)
// idade = "vinte";      // ❌ erro: não dá pra colocar texto num int
```

### `var` — inferência de tipo

```csharp
var cidade = "Recife";   // o compilador deduz: string
var pontos = 100;        // int
var preco = 9.90m;       // decimal
```

`var` **não** é "tipo dinâmico" como no JavaScript: o tipo é fixado na compilação. Use `var` quando o tipo está óbvio pelo lado direito.

### Constantes

```csharp
const double Pi = 3.14159;
const int MaximoDeVidas = 3;
// MaximoDeVidas = 4;    // ❌ erro: constantes não mudam
```

### Convenções de nome

| Elemento | Estilo | Exemplo |
|---|---|---|
| Variáveis locais e parâmetros | `camelCase` | `nomeCompleto` |
| Constantes, classes, métodos, propriedades | `PascalCase` | `MaximoDeVidas` |
| Campos privados | `_camelCase` | `_saldo` |

Nomes devem ser **descritivos**: `quantidadeDeAlunos` é muito melhor que `q` ou `x`.

## 2. Tipos primitivos

### Números inteiros

| Tipo | Tamanho | Faixa aproximada | Uso |
|---|---|---|---|
| `byte` | 8 bits | 0 a 255 | dados binários |
| `short` | 16 bits | ±32 mil | raro |
| `int` | 32 bits | ±2,1 bilhões | **padrão para inteiros** |
| `long` | 64 bits | ±9,2 quintilhões | ids grandes, timestamps |

### Números com casas decimais

| Tipo | Precisão | Sufixo | Uso |
|---|---|---|---|
| `float` | ~7 dígitos | `f` | jogos, gráficos |
| `double` | ~15 dígitos | (padrão) | cálculos científicos, **padrão** |
| `decimal` | ~28 dígitos | `m` | **dinheiro** 💰 |

```csharp
double a = 0.1 + 0.2;
Console.WriteLine(a);          // 0.30000000000000004  😱
decimal b = 0.1m + 0.2m;
Console.WriteLine(b);          // 0.3  ✅
```

> ⚠️ **Regra de ouro:** dinheiro é sempre `decimal`.

### Outros

```csharp
bool ativo = true;             // true ou false
char letra = 'A';              // um único caractere, aspas simples
string frase = "Olá";          // texto, aspas duplas
```

### Separador de dígitos

```csharp
int populacao = 215_000_000;   // o _ só melhora a leitura
```

## 3. Strings — o básico

```csharp
string nome = "Ana";
int idade = 20;

// Concatenação
Console.WriteLine("Olá, " + nome + "!");

// Interpolação (✅ preferida)
Console.WriteLine($"Olá, {nome}! Você tem {idade} anos.");
Console.WriteLine($"Ano que vem: {idade + 1}");

// Formatação
decimal preco = 1234.5m;
Console.WriteLine($"Preço: {preco:C}");      // R$ 1.234,50 (depende da cultura)
Console.WriteLine($"Duas casas: {preco:F2}"); // 1234.50

// Caracteres de escape
Console.WriteLine("Linha 1\nLinha 2");        // \n = nova linha
Console.WriteLine("Tab:\tfim");               // \t = tab
Console.WriteLine("Aspas: \"oi\"");           // \" = aspas
Console.WriteLine(@"C:\pasta\arquivo.txt");   // @ = verbatim, ignora escapes

// Raw string literal (C# 11): ótimo para textos com aspas e várias linhas
var json = """
    { "nome": "Rex", "idade": 3 }
    """;
```

## 4. Operadores

### Aritméticos

```csharp
int a = 17, b = 5;
Console.WriteLine(a + b);   // 22
Console.WriteLine(a - b);   // 12
Console.WriteLine(a * b);   // 85
Console.WriteLine(a / b);   // 3   ⚠️ divisão inteira! descarta a parte decimal
Console.WriteLine(a % b);   // 2   resto da divisão (módulo)
Console.WriteLine(17.0 / 5); // 3.4 basta um dos lados ser double
```

### Atribuição composta e incremento

```csharp
int pontos = 10;
pontos += 5;   // pontos = pontos + 5  → 15
pontos -= 3;   // 12
pontos *= 2;   // 24
pontos++;      // 25
pontos--;      // 24
```

### Comparação (resultado é `bool`)

```csharp
int x = 10;
Console.WriteLine(x == 10);  // igual: true
Console.WriteLine(x != 10);  // diferente: false
Console.WriteLine(x > 5);    // true
Console.WriteLine(x <= 9);   // false
```

### Lógicos

| Operador | Nome | Verdadeiro quando |
|---|---|---|
| `&&` | E | os dois lados são verdadeiros |
| `\|\|` | OU | pelo menos um lado é verdadeiro |
| `!` | NÃO | inverte o valor |

```csharp
int idade = 20;
bool temIngresso = true;
bool podeEntrar = idade >= 18 && temIngresso;  // true
bool fimDeSemana = !false;                     // true
```

> `&&` e `||` fazem **curto-circuito**: se o lado esquerdo já decide o resultado, o direito nem é avaliado.

### Precedência

Igual à matemática: `*`, `/`, `%` antes de `+`, `-`. Na dúvida, **use parênteses** — eles deixam o código mais claro.

## 5. Lendo dados do usuário e convertendo

`Console.ReadLine()` sempre devolve **texto** (`string?`):

```csharp
Console.Write("Qual seu nome? ");
string? nome = Console.ReadLine();

Console.Write("Qual sua idade? ");
string? texto = Console.ReadLine();

int idade = int.Parse(texto!);    // ⚠️ explode se o usuário digitar "abc"
Console.WriteLine($"{nome}, daqui 10 anos você terá {idade + 10}.");
```

### Conversão segura com `TryParse` ✅

```csharp
Console.Write("Digite um número: ");
if (int.TryParse(Console.ReadLine(), out int numero))
{
    Console.WriteLine($"O dobro é {numero * 2}");
}
else
{
    Console.WriteLine("Isso não é um número válido.");
}
```

### Conversões entre números

```csharp
int inteiro = 10;
double real = inteiro;          // implícita: int cabe em double

double nota = 9.7;
int truncado = (int)nota;       // explícita (cast): 9  — perde a parte decimal
int arredondado = (int)Math.Round(nota); // 10

string s = 42.ToString();       // número → texto
```

> 🌎 **Atenção à cultura:** em PT-BR o separador decimal é vírgula. `double.Parse("3.5")` pode falhar num PC brasileiro. Para dados técnicos use `CultureInfo.InvariantCulture`:
> ```csharp
> using System.Globalization;
> double v = double.Parse("3.5", CultureInfo.InvariantCulture);
> ```

## 6. A classe `Math`

```csharp
Math.Max(3, 7);        // 7
Math.Min(3, 7);        // 3
Math.Abs(-5);          // 5
Math.Pow(2, 10);       // 1024
Math.Sqrt(81);         // 9
Math.Round(2.567, 2);  // 2.57
Math.Clamp(150, 0, 100); // 100  ← limita a um intervalo (usaremos muito no projeto!)
```

---

## 🏋️ Exercícios

1. **Calculadora de IMC:** peça peso (kg) e altura (m) e mostre o IMC (`peso / altura²`) com 2 casas.
2. **Conversor de temperatura:** Celsius → Fahrenheit (`F = C * 9 / 5 + 32`).
3. **Troco:** dado um valor em reais (ex.: 187), mostre quantas notas de 100, 50, 20, 10, 5 e 2 são necessárias. *Dica:* use `/` e `%`.
4. Explique por que `7 / 2` dá `3` e como obter `3.5`.

<details>
<summary>💡 Soluções</summary>

```csharp
// 1. IMC
Console.Write("Peso (kg): ");
double peso = double.Parse(Console.ReadLine()!);
Console.Write("Altura (m): ");
double altura = double.Parse(Console.ReadLine()!);
double imc = peso / (altura * altura);
Console.WriteLine($"IMC: {imc:F2}");

// 2. Temperatura
Console.Write("Celsius: ");
double c = double.Parse(Console.ReadLine()!);
Console.WriteLine($"Fahrenheit: {c * 9 / 5 + 32:F1}");

// 3. Troco
int valor = 187;
int n100 = valor / 100; valor %= 100;
int n50 = valor / 50;   valor %= 50;
int n20 = valor / 20;   valor %= 20;
int n10 = valor / 10;   valor %= 10;
int n5 = valor / 5;     valor %= 5;
int n2 = valor / 2;     valor %= 2;
Console.WriteLine($"100:{n100} 50:{n50} 20:{n20} 10:{n10} 5:{n5} 2:{n2} sobra:{valor}");

// 4. Os dois operandos são int → divisão inteira. Use 7 / 2.0 ou (double)7 / 2.
```
</details>

## 🐾 Passo do projeto

Represente o estado do bichinho com variáveis e mostre na tela:

```csharp
const int Maximo = 100;
string nome = "Rex";
double saciedade = 80;
double energia = 80;
double felicidade = 80;

Console.WriteLine($"{nome} | Barriga: {saciedade}/{Maximo} | Energia: {energia} | Felicidade: {felicidade}");

// Ele brincou:
felicidade = Math.Clamp(felicidade + 20, 0, Maximo);
energia = Math.Clamp(energia - 15, 0, Maximo);

Console.WriteLine($"Depois de brincar → Energia: {energia}, Felicidade: {felicidade}");
```

➡️ Próximo: [Módulo 02 — Controle de fluxo](02-controle-de-fluxo.md)
