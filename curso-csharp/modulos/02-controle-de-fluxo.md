# Módulo 02 — Controle de fluxo

> **Nível:** Iniciante · **Tempo estimado:** 3 h

## 🎯 Objetivos

- Tomar decisões com `if`, `else`, operador ternário e `switch`.
- Repetir código com `while`, `do-while`, `for` e `foreach`.
- Controlar laços com `break` e `continue`.
- Construir um **menu interativo** — a base de qualquer jogo de console.

---

## 1. `if` / `else if` / `else`

```csharp
Console.Write("Nota: ");
double nota = double.Parse(Console.ReadLine()!);

if (nota >= 7)
{
    Console.WriteLine("Aprovado 🎉");
}
else if (nota >= 5)
{
    Console.WriteLine("Recuperação");
}
else
{
    Console.WriteLine("Reprovado");
}
```

> Sempre use **chaves `{ }`**, mesmo com uma linha só. Evita bugs quando alguém adicionar uma segunda linha depois.

### Operador ternário

Para escolher **um valor** entre dois:

```csharp
string situacao = nota >= 7 ? "Aprovado" : "Reprovado";
```

## 2. `switch`

### `switch` clássico (instrução)

```csharp
Console.Write("Opção (1-3): ");
string? opcao = Console.ReadLine();

switch (opcao)
{
    case "1":
        Console.WriteLine("Novo jogo");
        break;
    case "2":
    case "3":                       // vários casos, mesmo código
        Console.WriteLine("Carregar");
        break;
    default:
        Console.WriteLine("Opção inválida");
        break;
}
```

### `switch` expression (C# 8+) ✅ moderno

Quando o objetivo é **produzir um valor**, é muito mais enxuto:

```csharp
int diaDaSemana = 3;
string nome = diaDaSemana switch
{
    1 => "Domingo",
    2 => "Segunda",
    3 => "Terça",
    7 => "Sábado",
    _ => "Outro dia"      // _ = qualquer outro valor (equivale ao default)
};
```

Com **padrões relacionais** (C# 9):

```csharp
double temperatura = 31;
string sensacao = temperatura switch
{
    < 0 => "Congelando",
    >= 0 and < 18 => "Frio",
    >= 18 and < 28 => "Agradável",
    _ => "Calor"
};
```

## 3. Laços de repetição

### `while` — repete enquanto a condição for verdadeira

```csharp
int contador = 1;
while (contador <= 5)
{
    Console.WriteLine($"Volta {contador}");
    contador++;
}
```

### `do-while` — executa **pelo menos uma vez**

```csharp
int numero;
do
{
    Console.Write("Digite um número positivo: ");
} while (!int.TryParse(Console.ReadLine(), out numero) || numero <= 0);

Console.WriteLine($"Obrigado! Você digitou {numero}.");
```

### `for` — quando você sabe quantas vezes

```csharp
for (int i = 0; i < 5; i++)
{
    Console.WriteLine($"i = {i}");
}

// Tabuada do 7
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"7 x {i} = {7 * i}");
}

// Contagem regressiva
for (int i = 10; i >= 0; i--) Console.Write($"{i} ");
```

### `foreach` — percorre uma coleção

```csharp
string[] frutas = ["maçã", "banana", "uva"];
foreach (string fruta in frutas)
{
    Console.WriteLine(fruta);
}
```

(Coleções em detalhe no módulo 05.)

### `break` e `continue`

```csharp
for (int i = 1; i <= 10; i++)
{
    if (i % 2 == 0) continue;   // pula os pares
    if (i > 7) break;           // sai do laço
    Console.WriteLine(i);       // 1 3 5 7
}
```

### ⚠️ Laço infinito

```csharp
while (true)
{
    // ... sem break aqui dentro, o programa nunca termina
}
```

Às vezes é **intencional** (o loop principal de um jogo!), desde que exista um `break`/`return` para sair.

## 4. Padrão: menu interativo

Esse é o esqueleto que usaremos no Bicho Virtual:

```csharp
bool rodando = true;
while (rodando)
{
    Console.WriteLine("\n=== MENU ===");
    Console.WriteLine("1. Dizer olá");
    Console.WriteLine("2. Mostrar a hora");
    Console.WriteLine("0. Sair");
    Console.Write("Escolha: ");

    switch (Console.ReadLine())
    {
        case "1":
            Console.WriteLine("Olá! 👋");
            break;
        case "2":
            Console.WriteLine(DateTime.Now.ToString("HH:mm:ss"));
            break;
        case "0":
            rodando = false;
            break;
        default:
            Console.WriteLine("Opção inválida.");
            break;
    }
}
Console.WriteLine("Até logo!");
```

## 5. Números aleatórios

```csharp
int dado = Random.Shared.Next(1, 7);   // 1 a 6 (o limite superior é exclusivo)
double chance = Random.Shared.NextDouble(); // 0.0 a 1.0
```

---

## 🏋️ Exercícios

1. **Par ou ímpar:** leia um número e diga se é par ou ímpar.
2. **Adivinhe o número:** o programa sorteia de 1 a 100; o usuário chuta até acertar, recebendo dicas "maior"/"menor". No final, mostre o número de tentativas.
3. **FizzBuzz:** de 1 a 100, imprima "Fizz" para múltiplos de 3, "Buzz" para múltiplos de 5, "FizzBuzz" para ambos, ou o próprio número.
4. **Classificação de idade** com `switch` expression: 0–12 criança, 13–17 adolescente, 18–59 adulto, 60+ idoso.

<details>
<summary>💡 Soluções</summary>

```csharp
// 2. Adivinhe o número
int secreto = Random.Shared.Next(1, 101);
int tentativas = 0;
while (true)
{
    Console.Write("Seu chute: ");
    if (!int.TryParse(Console.ReadLine(), out int chute)) continue;
    tentativas++;

    if (chute < secreto) Console.WriteLine("É maior!");
    else if (chute > secreto) Console.WriteLine("É menor!");
    else
    {
        Console.WriteLine($"Acertou em {tentativas} tentativas!");
        break;
    }
}

// 3. FizzBuzz
for (int i = 1; i <= 100; i++)
{
    string saida = (i % 3, i % 5) switch
    {
        (0, 0) => "FizzBuzz",
        (0, _) => "Fizz",
        (_, 0) => "Buzz",
        _ => i.ToString()
    };
    Console.WriteLine(saida);
}

// 4. Idade
int idade = 35;
string faixa = idade switch
{
    < 0 => "inválida",
    <= 12 => "criança",
    <= 17 => "adolescente",
    <= 59 => "adulto",
    _ => "idoso"
};
```
</details>

## 🐾 Passo do projeto

Primeira versão **jogável** do Bicho Virtual, num único arquivo:

```csharp
string nome = "Rex";
double saciedade = 80, energia = 80, felicidade = 80;

while (true)
{
    Console.WriteLine($"\n{nome} | Barriga {saciedade:0} | Energia {energia:0} | Felicidade {felicidade:0}");
    Console.WriteLine("1. Alimentar  2. Brincar  3. Dormir  0. Sair");
    string? opcao = Console.ReadLine();

    if (opcao == "0") break;

    switch (opcao)
    {
        case "1":
            saciedade = Math.Clamp(saciedade + 35, 0, 100);
            Console.WriteLine($"{nome} comeu!");
            break;
        case "2":
            if (energia < 15)
            {
                Console.WriteLine($"{nome} está cansado demais.");
                break;
            }
            felicidade = Math.Clamp(felicidade + 20, 0, 100);
            energia -= 15;
            break;
        case "3":
            energia = 100;
            Console.WriteLine("Zzz...");
            break;
    }

    // O tempo passa a cada rodada
    saciedade = Math.Max(0, saciedade - 5);
    felicidade = Math.Max(0, felicidade - 3);

    if (saciedade == 0)
    {
        Console.WriteLine($"{nome} ficou com muita fome e fugiu! 😢");
        break;
    }
}
```

Funciona — mas repare como o código já está ficando longo e repetitivo. No próximo módulo vamos organizá-lo em **métodos**.

➡️ Próximo: [Módulo 03 — Métodos](03-metodos.md)
