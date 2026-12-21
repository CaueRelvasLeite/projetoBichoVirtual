# Módulo 03 — Métodos

> **Nível:** Iniciante · **Tempo estimado:** 3 h

## 🎯 Objetivos

- Criar métodos com parâmetros e retorno.
- Entender escopo de variáveis.
- Usar parâmetros opcionais, nomeados, `out`, `ref` e `params`.
- Conhecer sobrecarga, métodos expression-bodied e recursão.
- Aplicar o princípio **DRY** (*Don't Repeat Yourself*).

---

## 1. Por que métodos?

Um método é um bloco de código com nome, que pode ser **reutilizado**. Benefícios:

- **Reutilização** — escreve uma vez, usa várias.
- **Legibilidade** — `CalcularMedia(notas)` diz o que faz; 10 linhas de conta, não.
- **Manutenção** — corrigiu num lugar, corrigiu em todos.
- **Testabilidade** — métodos pequenos são fáceis de testar (módulo 12).

## 2. Anatomia

```csharp
//  tipo de retorno   nome       parâmetros
static    int          Somar     (int a, int b)
{
    return a + b;        // devolve o resultado
}

int resultado = Somar(2, 3);   // chamada → 5
```

- `void` = não retorna nada.
- `static` = pertence ao programa/classe, não a um objeto (ficará claro no módulo 06). Em *top-level statements*, métodos declarados no arquivo são **funções locais**.

```csharp
void Saudar(string nome)
{
    Console.WriteLine($"Olá, {nome}!");
}

Saudar("Ana");
Saudar("Bruno");
```

### Expression-bodied (uma linha)

```csharp
int Dobro(int x) => x * 2;
bool EhPar(int n) => n % 2 == 0;
```

## 3. Escopo

Uma variável só existe dentro do bloco `{ }` onde foi declarada.

```csharp
void Exemplo()
{
    int x = 10;
    if (x > 5)
    {
        int y = 20;            // y só existe dentro do if
        Console.WriteLine(x + y);
    }
    // Console.WriteLine(y);   // ❌ erro: y não existe aqui
}
```

## 4. Parâmetros especiais

### Opcionais e nomeados

```csharp
void CriarPersonagem(string nome, int nivel = 1, string classe = "Guerreiro")
{
    Console.WriteLine($"{nome} - nível {nivel} - {classe}");
}

CriarPersonagem("Thor");                        // usa os padrões
CriarPersonagem("Merlin", 10, "Mago");
CriarPersonagem("Robin", classe: "Arqueiro");   // argumento nomeado: pula o nível
```

### `out` — devolver mais de um valor

```csharp
bool Dividir(int a, int b, out int resultado)
{
    if (b == 0) { resultado = 0; return false; }
    resultado = a / b;
    return true;
}

if (Dividir(10, 2, out int r)) Console.WriteLine(r);
```

> Você já usou isso: `int.TryParse(texto, out int numero)`.

### Tuplas — a forma moderna de devolver vários valores ✅

```csharp
(int Minimo, int Maximo) MinMax(int[] numeros)
{
    int min = numeros[0], max = numeros[0];
    foreach (var n in numeros)
    {
        if (n < min) min = n;
        if (n > max) max = n;
    }
    return (min, max);
}

var (menor, maior) = MinMax([4, 9, 1, 7]);   // desconstrução
Console.WriteLine($"{menor} e {maior}");    // 1 e 9
```

### `ref` — alterar a variável original

```csharp
void Dobrar(ref int valor) => valor *= 2;

int pontos = 5;
Dobrar(ref pontos);
Console.WriteLine(pontos);   // 10
```

Sem `ref`, o método recebe uma **cópia** do valor (para tipos como `int`). Use `ref` com moderação: retornar um valor costuma ser mais claro.

### `params` — quantidade variável de argumentos

```csharp
int SomarTodos(params int[] numeros)
{
    int total = 0;
    foreach (var n in numeros) total += n;
    return total;
}

SomarTodos(1, 2);          // 3
SomarTodos(1, 2, 3, 4, 5); // 15
```

## 5. Sobrecarga (overload)

Mesmo nome, parâmetros diferentes:

```csharp
double Area(double lado) => lado * lado;                  // quadrado
double Area(double largura, double altura) => largura * altura; // retângulo

Area(3);     // 9
Area(3, 4);  // 12
```

## 6. Recursão

Um método que chama a si mesmo. Precisa de um **caso base** para parar.

```csharp
long Fatorial(int n) => n <= 1 ? 1 : n * Fatorial(n - 1);

Console.WriteLine(Fatorial(5));   // 120
```

> Recursão sem caso base → `StackOverflowException`. Para problemas simples, um laço costuma ser mais eficiente.

## 7. Boas práticas

- **Um método, uma tarefa.** Se o nome tem "E" (`LerEValidarESalvar`), provavelmente são três métodos.
- **Nomes com verbo:** `Calcular`, `Obter`, `Validar`, `Exibir`.
- **Poucos parâmetros:** acima de 3–4, considere agrupar num objeto (módulo 06).
- **Métodos curtos:** se não cabe na tela, divida.
- **Retorne cedo** (*early return*) para evitar `if` aninhado:

```csharp
// ❌ aninhado
string Classificar(int idade)
{
    if (idade >= 0)
    {
        if (idade >= 18) { return "adulto"; }
        else { return "menor"; }
    }
    else { return "inválida"; }
}

// ✅ guard clauses
string Classificar2(int idade)
{
    if (idade < 0) return "inválida";
    if (idade < 18) return "menor";
    return "adulto";
}
```

---

## 🏋️ Exercícios

1. Escreva `bool EhPrimo(int n)`.
2. Escreva `double Media(params double[] valores)`.
3. Escreva `int LerInteiro(string pergunta, int min, int max)` que insiste até o usuário digitar um inteiro válido no intervalo. **Você vai usar esse método em todos os seus programas daqui pra frente.**
4. Escreva `string Barra(double valor, int largura = 10)` que devolve algo como `[######....]` para valor 60 (de 0 a 100).

<details>
<summary>💡 Soluções</summary>

```csharp
bool EhPrimo(int n)
{
    if (n < 2) return false;
    for (int i = 2; i * i <= n; i++)
        if (n % i == 0) return false;
    return true;
}

double Media(params double[] valores)
{
    if (valores.Length == 0) return 0;
    double soma = 0;
    foreach (var v in valores) soma += v;
    return soma / valores.Length;
}

int LerInteiro(string pergunta, int min, int max)
{
    while (true)
    {
        Console.Write(pergunta);
        if (int.TryParse(Console.ReadLine(), out int n) && n >= min && n <= max)
            return n;
        Console.WriteLine($"Digite um número entre {min} e {max}.");
    }
}

string Barra(double valor, int largura = 10)
{
    int cheios = (int)Math.Round(Math.Clamp(valor, 0, 100) / 100 * largura);
    return "[" + new string('#', cheios) + new string('.', largura - cheios) + "]";
}
```
</details>

## 🐾 Passo do projeto

Refatore a versão do módulo 02 em métodos. O laço principal fica **legível como uma história**:

```csharp
double saciedade = 80, energia = 80, felicidade = 80;
const string Nome = "Rex";

while (true)
{
    MostrarStatus();
    int opcao = LerInteiro("1.Alimentar 2.Brincar 3.Dormir 0.Sair > ", 0, 3);
    if (opcao == 0) break;

    switch (opcao)
    {
        case 1: Alimentar(); break;
        case 2: Brincar(); break;
        case 3: Dormir(); break;
    }
    PassarTempo();
}

void MostrarStatus()
{
    Console.WriteLine($"\n{Nome}");
    Console.WriteLine($"Barriga    {Barra(saciedade)}");
    Console.WriteLine($"Energia    {Barra(energia)}");
    Console.WriteLine($"Felicidade {Barra(felicidade)}");
}

void Alimentar() => saciedade = Limitar(saciedade + 35);

void Brincar()
{
    if (energia < 15) { Console.WriteLine("Cansado demais!"); return; }
    felicidade = Limitar(felicidade + 20);
    energia = Limitar(energia - 15);
}

void Dormir() => energia = 100;

void PassarTempo()
{
    saciedade = Limitar(saciedade - 5);
    felicidade = Limitar(felicidade - 3);
}

double Limitar(double v) => Math.Clamp(v, 0, 100);
// + LerInteiro e Barra dos exercícios
```

Problema: e se quisermos **dois** bichinhos? Teríamos que duplicar todas as variáveis... A solução vem com coleções (módulo 04) e, principalmente, classes (módulo 06).

➡️ Próximo: [Módulo 04 — Arrays e coleções](04-arrays-e-colecoes.md)
