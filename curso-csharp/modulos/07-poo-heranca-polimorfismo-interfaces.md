# Módulo 07 — POO II: herança, polimorfismo, abstração e interfaces

> **Nível:** Intermediário · **Tempo estimado:** 5 h

## 🎯 Objetivos

- Reaproveitar código com **herança**.
- Usar **polimorfismo** com `virtual`/`override`.
- Criar **classes abstratas** e **interfaces**.
- Entender por que se diz "**prefira composição a herança**".

---

## 1. Os 4 pilares da POO

| Pilar | Ideia | Visto em |
|---|---|---|
| **Encapsulamento** | Proteger o estado; expor comportamentos | Módulo 06 |
| **Herança** | Uma classe reaproveita outra ("é um") | Aqui |
| **Polimorfismo** | Mesma chamada, comportamentos diferentes | Aqui |
| **Abstração** | Expor o essencial, esconder detalhes | Aqui |

## 2. Herança

```csharp
public class Animal
{
    public string Nome { get; }
    public Animal(string nome) => Nome = nome;

    public void Comer() => Console.WriteLine($"{Nome} está comendo.");
}

public class Cachorro : Animal          // Cachorro "é um" Animal
{
    public Cachorro(string nome) : base(nome) { }   // chama o construtor da base

    public void Buscar() => Console.WriteLine($"{Nome} buscou a bolinha!");
}

var rex = new Cachorro("Rex");
rex.Comer();    // herdado
rex.Buscar();   // próprio
```

- C# tem herança **simples**: uma classe só herda de **uma** classe.
- `protected` = visível para as classes filhas.
- `sealed` = ninguém pode herdar desta classe.

## 3. Polimorfismo

A classe base marca um método como `virtual`; as filhas podem dar `override`:

```csharp
public class Animal(string nome)
{
    public string Nome { get; } = nome;
    public virtual string EmitirSom() => "...";
}

public class Cachorro(string nome) : Animal(nome)
{
    public override string EmitirSom() => "Au au!";
}

public class Gato(string nome) : Animal(nome)
{
    public override string EmitirSom() => "Miau!";
}

List<Animal> animais = [new Cachorro("Rex"), new Gato("Mimi"), new Animal("???")];

foreach (var animal in animais)
    Console.WriteLine($"{animal.Nome}: {animal.EmitirSom()}");
// Rex: Au au!
// Mimi: Miau!
// ???: ...
```

O laço não sabe (nem precisa saber) qual é o tipo concreto. Isso é **polimorfismo**: o código chama `EmitirSom()` e cada objeto responde do seu jeito. Adicionar um `Pato` não exige mudar o laço.

> `base.Metodo()` chama a versão da classe pai dentro de um override.

## 4. Classes abstratas

Não podem ser instanciadas; servem de **modelo parcial**. Podem ter métodos `abstract` (sem corpo, que as filhas **são obrigadas** a implementar).

```csharp
public abstract class Forma
{
    public abstract double Area();                 // obrigatório nas filhas
    public override string ToString() => $"{GetType().Name} com área {Area():F2}";
}

public class Circulo(double raio) : Forma
{
    public override double Area() => Math.PI * raio * raio;
}

public class Quadrado(double lado) : Forma
{
    public override double Area() => lado * lado;
}

// var f = new Forma();   // ❌ não pode
Forma[] formas = [new Circulo(1), new Quadrado(2)];
foreach (var f in formas) Console.WriteLine(f);
```

## 5. Interfaces

Uma **interface** é um **contrato**: diz *o que* uma classe sabe fazer, sem dizer *como*. Por convenção começa com `I`.

```csharp
public interface INotificador
{
    void Enviar(string destinatario, string mensagem);
}

public class EmailNotificador : INotificador
{
    public void Enviar(string destinatario, string mensagem) =>
        Console.WriteLine($"📧 E-mail para {destinatario}: {mensagem}");
}

public class SmsNotificador : INotificador
{
    public void Enviar(string destinatario, string mensagem) =>
        Console.WriteLine($"📱 SMS para {destinatario}: {mensagem}");
}

// Quem usa depende do CONTRATO, não da implementação:
public class ServicoDePedidos(INotificador notificador)
{
    public void Finalizar(string cliente) =>
        notificador.Enviar(cliente, "Seu pedido foi confirmado!");
}

var servico = new ServicoDePedidos(new SmsNotificador());   // troque à vontade
servico.Finalizar("Ana");
```

Isso é a base de **injeção de dependência** e de **testes** (módulos 12 e 13): nos testes, passamos um notificador "falso".

### Uma classe pode implementar várias interfaces

```csharp
public class Pato : Animal, IVoador, INadador { /* ... */ }
```

### Interfaces que você vai usar o tempo todo

| Interface | Significa |
|---|---|
| `IEnumerable<T>` | pode ser percorrido com `foreach` |
| `IComparable<T>` | sabe se comparar (para ordenar) |
| `IDisposable` | tem recursos para liberar (`using`) |
| `IEquatable<T>` | igualdade personalizada |

```csharp
public class Jogador(string nome, int pontos) : IComparable<Jogador>
{
    public string Nome { get; } = nome;
    public int Pontos { get; } = pontos;
    public int CompareTo(Jogador? outro) => outro is null ? 1 : outro.Pontos.CompareTo(Pontos);
}

var ranking = new List<Jogador> { new("Ana", 50), new("Bia", 90) };
ranking.Sort();   // usa CompareTo → Bia primeiro
```

## 6. Abstrata ou interface?

| | Classe abstrata | Interface |
|---|---|---|
| Relação | "é um" | "sabe fazer" / "pode" |
| Herança múltipla | ❌ só uma | ✅ várias |
| Estado (campos) | ✅ | ❌ |
| Construtor | ✅ | ❌ |
| Quando | Filhas compartilham código e estado | Definir capacidades e desacoplar |

**Na dúvida, comece com interface.**

## 7. Composição > herança

Herança cria acoplamento forte; hierarquias profundas ficam rígidas. Muitas vezes é melhor **ter** algo do que **ser** algo:

```csharp
// ❌ Herança forçada: e se o carro elétrico não tiver motor a combustão?
public class Carro : Motor { }

// ✅ Composição: o carro TEM um motor, e o motor pode variar
public interface IMotor { void Ligar(); }
public class MotorEletrico : IMotor { public void Ligar() => Console.WriteLine("Vrrr silencioso"); }
public class MotorFlex : IMotor { public void Ligar() => Console.WriteLine("Vrum vrum"); }

public class Carro(IMotor motor)
{
    public void Partir() => motor.Ligar();
}
```

Regra prática: use herança quando a relação "é um" for **verdadeira e estável** e a filha puder substituir a mãe em qualquer lugar (Princípio de Liskov — módulo 13).

## 8. Verificação de tipos

```csharp
Animal a = new Cachorro("Rex");

if (a is Cachorro c) c.Buscar();        // testa e converte (pattern matching)
var talvez = a as Gato;                 // null se não for Gato
```

> Se você se pega fazendo muitos `if (x is TipoA) ... else if (x is TipoB)`, provavelmente deveria usar polimorfismo.

---

## 🏋️ Exercícios

1. Hierarquia `Funcionario` (abstrata, com `CalcularSalario()`), `Clt` (salário fixo) e `Freelancer` (horas × valor/hora). Calcule a folha total de uma lista mista.
2. Interface `IDescontavel` com `decimal AplicarDesconto(decimal preco)`; implemente `DescontoPercentual` e `DescontoFixo`, e um `Caixa` que recebe um `IDescontavel`.
3. Refatore o exercício 1 do módulo 06 (`Retangulo`) para fazer parte da hierarquia `Forma`.

<details>
<summary>💡 Solução do 1</summary>

```csharp
public abstract class Funcionario(string nome)
{
    public string Nome { get; } = nome;
    public abstract decimal CalcularSalario();
}

public class Clt(string nome, decimal salario) : Funcionario(nome)
{
    public override decimal CalcularSalario() => salario;
}

public class Freelancer(string nome, int horas, decimal valorHora) : Funcionario(nome)
{
    public override decimal CalcularSalario() => horas * valorHora;
}

List<Funcionario> equipe = [new Clt("Ana", 5000), new Freelancer("Leo", 80, 60)];
decimal folha = 0;
foreach (var f in equipe) folha += f.CalcularSalario();
Console.WriteLine($"Folha: {folha:C}");
```
</details>

## 🐾 Passo do projeto

### Interface para persistência

O bichinho precisa ser **salvo** em algum lugar. Hoje pode ser um arquivo; amanhã, um banco. Com uma interface, o resto do código não precisa saber:

```csharp
public interface IBichinhoRepositorio
{
    Bichinho? Obter(Guid id);
    IReadOnlyList<Bichinho> Listar();
    void Adicionar(Bichinho bichinho);
    void Atualizar(Bichinho bichinho);
}

public class MemoriaBichinhoRepositorio : IBichinhoRepositorio
{
    private readonly Dictionary<Guid, Bichinho> _itens = new();
    public Bichinho? Obter(Guid id) => _itens.GetValueOrDefault(id);
    public IReadOnlyList<Bichinho> Listar() => _itens.Values.ToList();
    public void Adicionar(Bichinho b) => _itens.Add(b.Id, b);
    public void Atualizar(Bichinho b) => _itens[b.Id] = b;
}
```

No projeto final existem **três** implementações dessa mesma interface — memória, arquivo JSON e banco SQLite — e o domínio não conhece nenhuma delas. Veja [`IBichinhoRepositorio.cs`](../projeto-final/src/BichoVirtual.Dominio/IBichinhoRepositorio.cs).

### Herança ou composição para espécies?

Poderíamos fazer `class Gato : Bichinho`, `class Dragao : Bichinho`... Mas as espécies só diferem em **dados** (nome, talvez taxas), não em comportamento. Por isso o projeto final usa um `enum Especie` (próximo módulo) — uma decisão de design consciente: *não use herança só porque dá*.

➡️ Próximo: [Módulo 08 — Tipos avançados](08-tipos-avancados.md)
