# Módulo 00 — Introdução ao C# e preparação do ambiente

> **Nível:** Iniciante · **Tempo estimado:** 2 h

## 🎯 Objetivos

- Entender o que são **C#** e **.NET** e onde eles são usados.
- Instalar o **SDK do .NET** e um editor.
- Criar, compilar e executar o primeiro programa.
- Conhecer os comandos essenciais da **CLI `dotnet`**.

---

## 1. O que é C#?

**C#** (lê-se "cí-xarp") é uma linguagem de programação criada pela Microsoft em 2000, liderada por Anders Hejlsberg (o mesmo criador do TypeScript). Ela é:

| Característica | O que significa |
|---|---|
| **Fortemente tipada** | Toda variável tem um tipo, verificado antes de rodar. Muitos erros aparecem já ao compilar. |
| **Orientada a objetos** | Organiza o código em classes e objetos (veremos nos módulos 07 e 08). |
| **Multiparadigma** | Também suporta programação funcional (lambdas, LINQ, records). |
| **Gerenciada** | A memória é liberada automaticamente pelo *Garbage Collector*. |
| **Multiplataforma** | Roda em Windows, Linux, macOS, celulares, navegador e nuvem. |

### Onde o C# é usado?

- **Back-end e APIs web** — ASP.NET Core (um dos frameworks web mais rápidos do mundo).
- **Jogos** — Unity e Godot usam C#.
- **Desktop** — WPF, WinForms, .NET MAUI, Avalonia.
- **Mobile** — .NET MAUI.
- **Nuvem** — Azure Functions, microsserviços, workers.
- **IA e dados** — ML.NET, Semantic Kernel, integrações com LLMs.

## 2. C# x .NET: qual a diferença?

- **C#** é a *linguagem* (as regras de escrita).
- **.NET** é a *plataforma*: o runtime que executa o programa + uma enorme biblioteca de classes prontas (arquivos, rede, JSON, datas...).

### Como o código vira programa

```
Seu código (.cs)
      │  compilador Roslyn (dotnet build)
      ▼
IL - Intermediate Language (.dll)
      │  CLR - Common Language Runtime
      ▼
JIT compila para código de máquina na hora de executar
```

Por isso o mesmo `.dll` roda em Windows ou Linux: quem traduz para a máquina específica é o runtime.

> 💡 **Versões:** o .NET lança uma versão nova todo novembro. Versões **pares** (6, 8, 10) são **LTS** — suporte longo (3 anos). Para estudar e para empresas, prefira uma LTS. Este curso usa **.NET 8** e todo o código também funciona no .NET 9/10.

## 3. Instalando o ambiente

### 3.1 SDK do .NET

Baixe em **https://dotnet.microsoft.com/download** e instale o **SDK** (não só o Runtime).

Linux (Ubuntu):

```bash
sudo apt-get update && sudo apt-get install -y dotnet-sdk-8.0
```

Verifique:

```bash
dotnet --version
```

### 3.2 Editor

| Editor | Quando usar |
|---|---|
| **Visual Studio Code** + extensão **C# Dev Kit** | Leve, grátis, funciona em todo sistema. **Recomendado para o curso.** |
| **Visual Studio 2022 Community** | IDE completa (só Windows), ótima para iniciantes. |
| **JetBrains Rider** | IDE profissional multiplataforma (grátis para uso não comercial). |

## 4. Primeiro programa

```bash
dotnet new console -n OlaMundo
cd OlaMundo
dotnet run
```

Saída:

```
Hello, World!
```

Abra o arquivo `Program.cs`:

```csharp
// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
```

Só isso! Desde o C# 9 existem as **top-level statements**: você escreve o código direto, sem precisar declarar classe e método `Main`. Por baixo, o compilador gera algo assim:

```csharp
using System;

namespace OlaMundo;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }
}
```

Você vai ver as duas formas em projetos reais — é bom reconhecê-las.

### Anatomia

- `Console` → uma **classe** do .NET para lidar com o terminal.
- `.WriteLine(...)` → um **método** que escreve uma linha.
- `"Hello, World!"` → uma **string** (texto).
- `;` → toda instrução termina com ponto e vírgula.
- `//` → comentário de uma linha; `/* ... */` → comentário de várias linhas.

Altere para:

```csharp
Console.WriteLine("Olá, eu estou aprendendo C#!");
Console.WriteLine("Meu primeiro programa 🚀");
```

## 5. Estrutura de um projeto

```
OlaMundo/
├── OlaMundo.csproj   ← configuração do projeto (versão do .NET, pacotes)
├── Program.cs        ← código
├── bin/              ← saída da compilação (não vai pro Git)
└── obj/              ← arquivos temporários (não vai pro Git)
```

`OlaMundo.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>   <!-- usings comuns automáticos -->
    <Nullable>enable</Nullable>               <!-- avisos de null (módulo 09) -->
  </PropertyGroup>
</Project>
```

## 6. CLI `dotnet` — comandos essenciais

| Comando | Para quê |
|---|---|
| `dotnet new list` | Lista os modelos de projeto (console, webapi, xunit...) |
| `dotnet new console -n Nome` | Cria um projeto de console |
| `dotnet build` | Compila |
| `dotnet run` | Compila e executa |
| `dotnet watch` | Executa e recompila a cada alteração salva |
| `dotnet test` | Roda os testes |
| `dotnet add package Nome` | Instala um pacote NuGet |
| `dotnet new sln` / `dotnet sln add` | Cria uma *solution* que agrupa vários projetos |

> **NuGet** é o "npm do .NET": o repositório de pacotes em https://www.nuget.org.

## 7. Lendo erros do compilador

Remova o `;` do final e rode `dotnet build`:

```
Program.cs(1,46): error CS1002: ; expected
```

- `(1,46)` → linha 1, coluna 46.
- `CS1002` → código do erro (pesquise no Google: "CS1002").
- Erros (**error**) impedem a compilação; avisos (**warning**) não, mas devem ser levados a sério.

---

## 🏋️ Exercícios

1. Crie um projeto `Apresentacao` que imprime seu nome, sua idade e uma tecnologia que você quer aprender, cada um em uma linha.
2. Use `Console.Write` (sem *Line*) duas vezes seguidas. Qual a diferença para `WriteLine`?
3. Rode `dotnet new list` e anote 5 modelos que chamaram sua atenção.
4. Provoque 3 erros de compilação diferentes de propósito e anote os códigos (CSxxxx).

<details>
<summary>💡 Solução do exercício 1 e 2</summary>

```csharp
Console.WriteLine("Nome: Ana");
Console.WriteLine("Idade: 20");
Console.WriteLine("Quero aprender: C#");

Console.Write("Write não pula ");
Console.Write("linha.");   // tudo fica na mesma linha
Console.WriteLine();       // agora pula
```
</details>

## 🐾 Passo do projeto

Crie a pasta onde vai ficar o seu **Bicho Virtual** e um console que mostre o "logo" do jogo:

```csharp
Console.WriteLine("  /\\_/\\  ");
Console.WriteLine(" ( o.o ) ");
Console.WriteLine("  > ^ <  ");
Console.WriteLine("BICHO VIRTUAL");
```

> Repare no `\\`: dentro de strings, a barra invertida é um caractere especial e precisa ser "escapada". Veremos isso no módulo 01.

➡️ Próximo: [Módulo 01 — Variáveis, tipos e operadores](01-variaveis-tipos-operadores.md)
