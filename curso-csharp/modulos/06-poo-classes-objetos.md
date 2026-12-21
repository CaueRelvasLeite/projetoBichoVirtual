# Módulo 06 — Programação Orientada a Objetos I: classes e objetos

> **Nível:** Intermediário · **Tempo estimado:** 5 h

## 🎯 Objetivos

- Entender **classe** x **objeto**.
- Criar campos, propriedades, construtores e métodos.
- Aplicar **encapsulamento** — o pilar mais importante da POO.
- Diferenciar membros de instância e `static`.
- Entender **tipos de referência** x **tipos de valor**.

---

## 1. Classe e objeto

- **Classe** = molde, planta da casa. Define *o que* um objeto tem (dados) e *o que* sabe fazer (comportamento).
- **Objeto** = uma instância concreta criada a partir da classe.

```csharp
public class Cachorro
{
    public string Nome = "";      // campo (dado)
    public int Idade;

    public void Latir()           // método (comportamento)
    {
        Console.WriteLine($"{Nome}: Au au!");
    }
}

var rex = new Cachorro();         // cria um objeto
rex.Nome = "Rex";
rex.Idade = 3;
rex.Latir();                      // Rex: Au au!

var bidu = new Cachorro { Nome = "Bidu", Idade = 5 };  // inicializador de objeto
bidu.Latir();
```

Cada objeto tem **seus próprios** valores: mudar `rex.Nome` não afeta `bidu`.

> 📁 **Organização:** em projetos reais, cada classe fica no seu próprio arquivo (`Cachorro.cs`). Em top-level statements, as classes vêm **depois** do código principal.

## 2. Propriedades

Campos públicos deixam qualquer um colocar qualquer valor (`rex.Idade = -50`). **Propriedades** controlam o acesso:

```csharp
public class Produto
{
    private decimal _preco;                   // campo privado (backing field)

    public string Nome { get; set; } = "";    // auto-property

    public decimal Preco
    {
        get => _preco;
        set
        {
            if (value < 0) throw new ArgumentException("Preço não pode ser negativo.");
            _preco = value;
        }
    }

    public int Estoque { get; private set; }  // todos leem, só a classe altera

    public bool Disponivel => Estoque > 0;    // propriedade calculada (só leitura)

    public string Codigo { get; init; } = ""; // só pode ser definida na criação
}
```

| Forma | Leitura | Escrita |
|---|---|---|
| `{ get; set; }` | todos | todos |
| `{ get; private set; }` | todos | só a classe |
| `{ get; init; }` | todos | só na criação do objeto |
| `{ get; }` / `=> expressão` | todos | ninguém (só no construtor) |

## 3. Construtores

Método especial executado na criação. Garante que o objeto **nasce válido**.

```csharp
public class ContaBancaria
{
    public string Titular { get; }
    public decimal Saldo { get; private set; }

    public ContaBancaria(string titular, decimal depositoInicial = 0)
    {
        if (string.IsNullOrWhiteSpace(titular))
            throw new ArgumentException("Titular obrigatório.");

        Titular = titular;
        Saldo = depositoInicial;
    }
}

var conta = new ContaBancaria("Ana", 100);
// var invalida = new ContaBancaria("");  // 💥 não deixa criar objeto inválido
```

### Construtor primário (C# 12)

```csharp
public class Ponto(int x, int y)
{
    public int X { get; } = x;
    public int Y { get; } = y;
    public double DistanciaDaOrigem() => Math.Sqrt(X * X + Y * Y);
}
```

### `this`

Referencia o próprio objeto. Útil para desambiguar ou encadear construtores:

```csharp
public class Retangulo
{
    public double Largura { get; }
    public double Altura { get; }

    public Retangulo(double largura, double altura)
    {
        this.Largura = largura;
        this.Altura = altura;
    }

    public Retangulo(double lado) : this(lado, lado) { }   // quadrado
}
```

## 4. Encapsulamento 🛡️

> **Esconda os dados, exponha comportamentos.**

O objeto é o **único responsável** pelo seu estado. Quem está de fora pede para ele fazer algo; não mexe nas "entranhas".

```csharp
// ❌ Sem encapsulamento: as regras ficam espalhadas por quem usa a classe
conta.Saldo -= 500;  // e se não tiver saldo? quem valida?

// ✅ Com encapsulamento
public class ContaBancaria
{
    public decimal Saldo { get; private set; }

    public void Depositar(decimal valor)
    {
        if (valor <= 0) throw new ArgumentOutOfRangeException(nameof(valor));
        Saldo += valor;
    }

    public bool Sacar(decimal valor)
    {
        if (valor <= 0 || valor > Saldo) return false;
        Saldo -= valor;
        return true;
    }
}
```

Agora é **impossível** deixar o saldo inconsistente, não importa quem use a classe.

### Modificadores de acesso

| Modificador | Visível para |
|---|---|
| `public` | todo mundo |
| `private` | só a própria classe (**padrão** para membros) |
| `protected` | a classe e as filhas (módulo 07) |
| `internal` | o mesmo projeto/assembly (**padrão** para classes) |

Regra: comece com o **mais restrito** e abra só quando necessário.

## 5. Membros `static`

Pertencem à **classe**, não a cada objeto.

```csharp
public class Contador
{
    public static int TotalCriados { get; private set; }   // compartilhado
    public int Id { get; }

    public Contador()
    {
        TotalCriados++;
        Id = TotalCriados;
    }

    public static Contador Criar() => new();   // "método fábrica"
}

new Contador(); new Contador();
Console.WriteLine(Contador.TotalCriados);   // 2  (acessa pela classe)
```

Classes 100% utilitárias podem ser `static class` (como `Math` e `Console`).

## 6. Tipos de referência x tipos de valor

```csharp
// Valor (int, double, bool, struct...): a variável CONTÉM o dado → cópia
int a = 10;
int b = a;
b = 20;
Console.WriteLine(a);   // 10

// Referência (class, string, arrays, List...): a variável APONTA para o objeto
var c1 = new Cachorro { Nome = "Rex" };
var c2 = c1;            // copia o "endereço", não o objeto
c2.Nome = "Bidu";
Console.WriteLine(c1.Nome);   // Bidu  😮 é o mesmo objeto!
```

```
Stack                Heap
┌─────────┐          ┌──────────────────┐
│ c1  ────┼────────► │ Cachorro         │
│ c2  ────┼────────► │ Nome = "Bidu"    │
└─────────┘          └──────────────────┘
```

### `null`

Uma variável de referência pode não apontar para nada:

```csharp
Cachorro? talvez = null;
// talvez.Latir();         // 💥 NullReferenceException
talvez?.Latir();           // ?. só chama se não for null
string nome = talvez?.Nome ?? "sem nome";   // ?? valor padrão se for null
```

O `?` em `Cachorro?` faz parte dos **Nullable Reference Types** (`<Nullable>enable</Nullable>`): o compilador avisa quando você pode estar usando `null` sem querer. Deixe sempre ativado.

## 7. `ToString`, `Equals` (introdução)

Toda classe herda de `object`, que tem métodos que você pode **sobrescrever**:

```csharp
public class Ponto(int x, int y)
{
    public int X { get; } = x;
    public int Y { get; } = y;
    public override string ToString() => $"({X}, {Y})";
}

Console.WriteLine(new Ponto(2, 3));  // (2, 3)
```

Por padrão, duas instâncias de classe só são "iguais" se forem **o mesmo objeto**. Para igualdade por valor, veremos `record` no módulo 08.

---

## 🏋️ Exercícios

1. Crie `Retangulo` com `Largura`, `Altura` (não podem ser ≤ 0), `Area` e `Perimetro` calculados.
2. Crie `ContaBancaria` completa: `Depositar`, `Sacar`, `Transferir(ContaBancaria destino, decimal valor)` e um extrato (`List<string>`) só leitura para fora.
3. Crie `Aluno` com nome e uma lista privada de notas; métodos `AdicionarNota` (0–10) e propriedade `Media`.
4. Explique, com suas palavras, por que `Saldo` deve ter `private set`.

<details>
<summary>💡 Solução do 2</summary>

```csharp
public class ContaBancaria(string titular)
{
    private readonly List<string> _extrato = [];

    public string Titular { get; } = titular;
    public decimal Saldo { get; private set; }
    public IReadOnlyList<string> Extrato => _extrato;

    public void Depositar(decimal valor)
    {
        if (valor <= 0) throw new ArgumentOutOfRangeException(nameof(valor));
        Saldo += valor;
        _extrato.Add($"{DateTime.Now:g} + {valor:C}");
    }

    public bool Sacar(decimal valor)
    {
        if (valor <= 0 || valor > Saldo) return false;
        Saldo -= valor;
        _extrato.Add($"{DateTime.Now:g} - {valor:C}");
        return true;
    }

    public bool Transferir(ContaBancaria destino, decimal valor)
    {
        if (!Sacar(valor)) return false;
        destino.Depositar(valor);
        return true;
    }
}
```
</details>

## 🐾 Passo do projeto — nasce a classe `Bichinho` 🎉

Este é o passo mais importante do curso. Tudo que estava espalhado em variáveis e funções soltas vira **um objeto que cuida de si mesmo**:

```csharp
public class Bichinho
{
    public string Nome { get; private set; }
    public double Saciedade { get; private set; } = 80;
    public double Energia { get; private set; } = 80;
    public double Felicidade { get; private set; } = 80;
    public double Saude { get; private set; } = 100;
    public bool EstaVivo => Saude > 0;

    public Bichinho(string nome)
    {
        Nome = ValidarNome(nome);
    }

    public bool Alimentar()
    {
        if (!EstaVivo || Saciedade >= 95) return false;
        Saciedade = Limitar(Saciedade + 35);
        return true;
    }

    public bool Brincar()
    {
        if (!EstaVivo || Energia < 15) return false;
        Felicidade = Limitar(Felicidade + 20);
        Energia = Limitar(Energia - 15);
        return true;
    }

    public void PassarTempo(TimeSpan duracao)
    {
        var horas = duracao.TotalHours;
        Saciedade = Limitar(Saciedade - 10 * horas);
        Felicidade = Limitar(Felicidade - 6 * horas);
        Energia = Limitar(Energia - 8 * horas);
        if (Saciedade == 0) Saude = Limitar(Saude - 12 * horas);
    }

    private static string ValidarNome(string nome) { /* módulo 05 */ return nome.Trim(); }
    private static double Limitar(double v) => Math.Clamp(v, 0, 100);
}
```

E agora ter vários bichinhos é trivial:

```csharp
var bichinhos = new List<Bichinho> { new("Rex"), new("Mimi") };
foreach (var b in bichinhos) b.PassarTempo(TimeSpan.FromHours(2));
```

Compare com a versão final em [`projeto-final/src/BichoVirtual.Dominio/Bichinho.cs`](../projeto-final/src/BichoVirtual.Dominio/Bichinho.cs) — a ideia é a mesma, só que mais completa.

➡️ Próximo: [Módulo 07 — POO: herança, polimorfismo e interfaces](07-poo-heranca-polimorfismo-interfaces.md)
