# Módulo 04 — Arrays e coleções

> **Nível:** Iniciante → Intermediário · **Tempo estimado:** 4 h

## 🎯 Objetivos

- Usar arrays de uma e várias dimensões.
- Dominar `List<T>`, `Dictionary<TKey, TValue>` e `HashSet<T>`.
- Conhecer `Queue<T>` e `Stack<T>`.
- Saber escolher a coleção certa para cada problema.

---

## 1. Arrays

Tamanho **fixo**, definido na criação. Índices começam em **0**.

```csharp
int[] notas = new int[3];       // [0, 0, 0]
notas[0] = 7;
notas[1] = 9;
notas[2] = 5;

string[] cores = { "vermelho", "verde", "azul" };
int[] primos = [2, 3, 5, 7, 11];     // collection expression (C# 12)

Console.WriteLine(cores[0]);          // vermelho
Console.WriteLine(cores.Length);      // 3
Console.WriteLine(cores[^1]);         // azul  (^1 = último)
Console.WriteLine(string.Join(", ", primos[1..3])); // 3, 5  (range)

// cores[3] = "rosa";   // 💥 IndexOutOfRangeException
```

### Percorrendo

```csharp
for (int i = 0; i < notas.Length; i++)
    Console.WriteLine($"Nota {i + 1}: {notas[i]}");

foreach (var cor in cores)
    Console.WriteLine(cor);
```

### Métodos úteis

```csharp
int[] numeros = [5, 2, 9, 1];
Array.Sort(numeros);                      // [1, 2, 5, 9]
Array.Reverse(numeros);                   // [9, 5, 2, 1]
int pos = Array.IndexOf(numeros, 5);      // 1
bool tem = numeros.Contains(9);           // true (via LINQ)
```

### Matrizes (2D)

```csharp
char[,] tabuleiro = new char[3, 3];       // jogo da velha!
tabuleiro[1, 1] = 'X';

for (int linha = 0; linha < 3; linha++)
{
    for (int coluna = 0; coluna < 3; coluna++)
        Console.Write(tabuleiro[linha, coluna] == '\0' ? '.' : tabuleiro[linha, coluna]);
    Console.WriteLine();
}
```

## 2. `List<T>` — a coleção mais usada ✅

Lista **dinâmica**: cresce e encolhe. O `<T>` indica o tipo dos itens (*generics*, módulo 08).

```csharp
List<string> tarefas = new();       // ou: var tarefas = new List<string>();
tarefas.Add("Estudar C#");
tarefas.Add("Fazer exercícios");
tarefas.AddRange(["Beber água", "Dormir"]);

tarefas.Insert(0, "Acordar");       // insere na posição 0
tarefas.Remove("Dormir");           // remove pelo valor
tarefas.RemoveAt(1);                // remove pela posição

Console.WriteLine(tarefas.Count);   // quantidade
Console.WriteLine(tarefas[0]);      // acesso por índice
bool existe = tarefas.Contains("Beber água");
int indice = tarefas.IndexOf("Beber água");

tarefas.Sort();
foreach (var t in tarefas) Console.WriteLine($"- {t}");
```

> ⚠️ Não remova itens de uma lista **dentro de um `foreach`** sobre ela mesma — dá `InvalidOperationException`. Use `RemoveAll(condição)` ou um `for` de trás pra frente.

```csharp
var numeros = new List<int> { 1, 2, 3, 4, 5, 6 };
numeros.RemoveAll(n => n % 2 == 0);     // remove os pares → [1, 3, 5]
```

## 3. `Dictionary<TKey, TValue>` — chave → valor

Busca **muito rápida** por chave (O(1) em média).

```csharp
var estoque = new Dictionary<string, int>
{
    ["maçã"] = 10,
    ["banana"] = 25
};

estoque["uva"] = 7;              // adiciona (ou substitui)
estoque["maçã"] -= 3;            // atualiza

Console.WriteLine(estoque["banana"]);     // 25
// Console.WriteLine(estoque["melão"]);   // 💥 KeyNotFoundException

// ✅ Busca segura
if (estoque.TryGetValue("melão", out int qtd))
    Console.WriteLine(qtd);
else
    Console.WriteLine("Sem melão.");

estoque.ContainsKey("uva");      // true
estoque.Remove("uva");

foreach (var (fruta, quantidade) in estoque)
    Console.WriteLine($"{fruta}: {quantidade}");
```

Exemplo clássico — **contar palavras**:

```csharp
string texto = "o rato roeu a roupa do rei o rato";
var contagem = new Dictionary<string, int>();

foreach (var palavra in texto.Split(' '))
{
    contagem[palavra] = contagem.GetValueOrDefault(palavra) + 1;
}
// o:2 rato:2 roeu:1 ...
```

## 4. `HashSet<T>` — itens únicos

```csharp
var visitantes = new HashSet<string>();
visitantes.Add("ana");
visitantes.Add("bia");
bool adicionou = visitantes.Add("ana");    // false: já existia
Console.WriteLine(visitantes.Count);        // 2

var a = new HashSet<int> { 1, 2, 3 };
var b = new HashSet<int> { 2, 3, 4 };
a.IntersectWith(b);                         // a = {2, 3}
```

## 5. `Queue<T>` (fila) e `Stack<T>` (pilha)

```csharp
// Fila: primeiro a entrar, primeiro a sair (FIFO)
var atendimento = new Queue<string>();
atendimento.Enqueue("Cliente 1");
atendimento.Enqueue("Cliente 2");
Console.WriteLine(atendimento.Dequeue());   // Cliente 1

// Pilha: último a entrar, primeiro a sair (LIFO) — ex.: "desfazer"
var historico = new Stack<string>();
historico.Push("digitou A");
historico.Push("digitou B");
Console.WriteLine(historico.Pop());         // digitou B
Console.WriteLine(historico.Peek());        // digitou A (só olha)
```

## 6. Qual coleção usar?

| Preciso de... | Use |
|---|---|
| Tamanho fixo, alta performance | `T[]` |
| Lista ordenada que cresce | `List<T>` ✅ (o padrão) |
| Buscar por uma chave (id, nome) | `Dictionary<TKey,TValue>` |
| Garantir que não há repetidos | `HashSet<T>` |
| Processar na ordem de chegada | `Queue<T>` |
| Desfazer / voltar | `Stack<T>` |
| Expor somente leitura | `IReadOnlyList<T>`, `IReadOnlyDictionary<,>` |

---

## 🏋️ Exercícios

1. Leia 5 notas num array e mostre a média, a maior e a menor.
2. **Lista de compras:** menu com adicionar, remover, listar (numerada) e sair, usando `List<string>`.
3. **Agenda:** `Dictionary<string, string>` de nome → telefone, com cadastrar, buscar e listar.
4. Dada uma lista de números com repetidos, imprima os valores únicos **na ordem em que apareceram** (dica: `HashSet` + `List`).

<details>
<summary>💡 Solução do 4</summary>

```csharp
int[] entrada = [3, 1, 3, 2, 1, 5];
var vistos = new HashSet<int>();
var unicos = new List<int>();
foreach (var n in entrada)
    if (vistos.Add(n)) unicos.Add(n);   // Add retorna false se já existia
Console.WriteLine(string.Join(", ", unicos)); // 3, 1, 2, 5
```
</details>

## 🐾 Passo do projeto

Use um `Dictionary` para guardar os atributos e um catálogo de comidas — e já dá para ter **vários status sem uma variável para cada**:

```csharp
var status = new Dictionary<string, double>
{
    ["Barriga"] = 80,
    ["Energia"] = 80,
    ["Felicidade"] = 80,
    ["Higiene"] = 80,
};

var comidas = new Dictionary<string, double>
{
    ["Ração"] = 35,
    ["Petisco"] = 10,
};

void Mostrar()
{
    foreach (var (atributo, valor) in status)
        Console.WriteLine($"{atributo,-11} {valor,5:0}");
}

void Comer(string comida)
{
    if (!comidas.TryGetValue(comida, out var ganho))
    {
        Console.WriteLine("Comida desconhecida.");
        return;
    }
    status["Barriga"] = Math.Clamp(status["Barriga"] + ganho, 0, 100);
}
```

Funciona, mas strings como chave são frágeis (`"barriga"` ≠ `"Barriga"`, e o compilador não avisa). Em breve trocaremos isso por **propriedades de uma classe** e **enums**.

➡️ Próximo: [Módulo 05 — Strings, datas e tratamento de erros](05-strings-datas-excecoes.md)
