# Módulo 10 — Arquivos, `using` e JSON

> **Nível:** Intermediário · **Tempo estimado:** 3 h

## 🎯 Objetivos

- Ler e gravar arquivos de texto.
- Trabalhar com caminhos e pastas de forma multiplataforma.
- Entender `IDisposable` e `using`.
- Serializar e desserializar objetos em **JSON** com `System.Text.Json`.

---

## 1. Arquivos de texto — o jeito fácil

```csharp
string caminho = "notas.txt";

File.WriteAllText(caminho, "Primeira linha\n");          // cria/sobrescreve
File.AppendAllText(caminho, "Mais uma linha\n");         // acrescenta
File.WriteAllLines("lista.txt", ["maçã", "banana"]);

string tudo = File.ReadAllText(caminho);
string[] linhas = File.ReadAllLines("lista.txt");

bool existe = File.Exists(caminho);
File.Copy(caminho, "copia.txt", overwrite: true);
File.Delete("copia.txt");
```

> Para arquivos grandes, `File.ReadLines` (sem *All*) lê **linha a linha** sob demanda, sem carregar tudo na memória.

## 2. Caminhos e pastas

Nunca monte caminhos com `"pasta" + "\\" + "arquivo"` — Windows usa `\`, Linux/macOS usam `/`.

```csharp
string pasta = Path.Combine(AppContext.BaseDirectory, "dados");   // ✅ multiplataforma
Directory.CreateDirectory(pasta);                                // não falha se já existir
string arquivo = Path.Combine(pasta, "save.json");

Path.GetFileName(arquivo);            // save.json
Path.GetExtension(arquivo);           // .json
Path.GetFileNameWithoutExtension(arquivo);
Path.GetTempPath();                   // pasta temporária do sistema

foreach (var f in Directory.GetFiles(pasta, "*.json"))
    Console.WriteLine(f);

// Pasta de dados do usuário (bom lugar para saves de jogos)
string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
```

## 3. `IDisposable` e `using`

Arquivos, conexões de banco e de rede são **recursos externos** que precisam ser liberados. Classes assim implementam `IDisposable`. O `using` garante o `Dispose()` **mesmo se der exceção**:

```csharp
// Declaração using (C# 8) — libera no fim do bloco/método
using var escritor = new StreamWriter("log.txt", append: true);
escritor.WriteLine($"{DateTime.Now}: programa iniciado");

// Bloco using clássico
using (var leitor = new StreamReader("log.txt"))
{
    string? linha;
    while ((linha = leitor.ReadLine()) is not null)
        Console.WriteLine(linha);
}
```

Equivale a:

```csharp
var leitor = new StreamReader("log.txt");
try { /* ... */ }
finally { leitor.Dispose(); }
```

## 4. JSON com `System.Text.Json`

JSON é o formato padrão para trocar dados (APIs, configurações, saves).

```json
{
  "nome": "Rex",
  "idade": 3,
  "vacinado": true,
  "brinquedos": ["bola", "osso"]
}
```

### Serializar (objeto → JSON) e desserializar (JSON → objeto)

```csharp
using System.Text.Json;

public record Pet(string Nome, int Idade, bool Vacinado, List<string> Brinquedos);

var rex = new Pet("Rex", 3, true, ["bola", "osso"]);

string json = JsonSerializer.Serialize(rex);
// {"Nome":"Rex","Idade":3,"Vacinado":true,"Brinquedos":["bola","osso"]}

Pet? copia = JsonSerializer.Deserialize<Pet>(json);
Console.WriteLine(copia);   // Pet { Nome = Rex, ... }
```

### Opções

```csharp
using System.Text.Json.Serialization;

var opcoes = new JsonSerializerOptions
{
    WriteIndented = true,                                   // JSON "bonito"
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,      // Nome → nome
    Converters = { new JsonStringEnumConverter() },         // enum como texto
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
};

string bonito = JsonSerializer.Serialize(rex, opcoes);
```

> 💡 Crie o `JsonSerializerOptions` **uma vez** (campo `static readonly`) e reutilize — criá-lo a cada chamada é lento.

### Atributos

```csharp
public class Usuario
{
    [JsonPropertyName("user_name")] public string Nome { get; set; } = "";
    [JsonIgnore] public string Senha { get; set; } = "";     // nunca vai pro JSON
}
```

### Lendo/gravando listas em arquivo

```csharp
var pets = new List<Pet> { rex, new("Mimi", 2, false, []) };

File.WriteAllText("pets.json", JsonSerializer.Serialize(pets, opcoes));

var carregados = JsonSerializer.Deserialize<List<Pet>>(File.ReadAllText("pets.json"), opcoes) ?? [];
```

### JSON dinâmico (sem classe)

```csharp
using System.Text.Json.Nodes;

var no = JsonNode.Parse("""{ "cidade": "Recife", "temp": 31 }""")!;
Console.WriteLine(no["cidade"]);              // Recife
int temp = no["temp"]!.GetValue<int>();
```

## 5. Problema: entidades com `private set`

`System.Text.Json` precisa conseguir **escrever** nas propriedades ao desserializar. Uma entidade bem encapsulada (com `private set` e validação no construtor) dificulta isso. Soluções:

1. **DTO/snapshot** ✅: um `record` só com dados, separado da entidade. A entidade sabe se converter (`ParaDados()`) e se reconstruir (`Restaurar(dados)`).
2. Atributos `[JsonInclude]` e `[JsonConstructor]` — mais rápido, mas "suja" o domínio com detalhes de serialização.

O projeto final usa a opção 1. É um padrão muito comum: **o formato de armazenamento não deve ditar o design do domínio**.

---

## 🏋️ Exercícios

1. **Diário:** um programa que pergunta "Como foi seu dia?" e acrescenta a resposta com data/hora num arquivo. Opção de listar todas as entradas.
2. **Lista de tarefas persistente:** pegue o exercício de lista do módulo 04, transforme as tarefas em `record Tarefa(string Titulo, bool Concluida)` e salve/carregue em JSON ao abrir/fechar.
3. Leia um arquivo CSV (`nome;nota`) e gere um JSON com a média de cada aluno.

<details>
<summary>💡 Esqueleto do 2</summary>

```csharp
using System.Text.Json;

const string Arquivo = "tarefas.json";
var opcoes = new JsonSerializerOptions { WriteIndented = true };

List<Tarefa> tarefas = File.Exists(Arquivo)
    ? JsonSerializer.Deserialize<List<Tarefa>>(File.ReadAllText(Arquivo)) ?? []
    : [];

// ... menu: adicionar, concluir (tarefas[i] = tarefas[i] with { Concluida = true }), listar ...

File.WriteAllText(Arquivo, JsonSerializer.Serialize(tarefas, opcoes));

record Tarefa(string Titulo, bool Concluida);
```
</details>

## 🐾 Passo do projeto — salvar o jogo 💾

1. Crie o snapshot:

```csharp
public sealed record BichinhoDados(
    Guid Id, string Nome, Especie Especie,
    double Saciedade, double Energia, double Felicidade, double Higiene, double Saude,
    bool Dormindo, TimeSpan Idade, DateTimeOffset NascidoEm, DateTimeOffset UltimaAtualizacao);
```

2. Na entidade:

```csharp
public BichinhoDados ParaDados() => new(Id, Nome, Especie, Saciedade, /* ... */);

public static Bichinho Restaurar(BichinhoDados d) => new Bichinho
{
    Id = d.Id,
    Nome = ValidarNome(d.Nome),       // continua validando ao carregar!
    Saciedade = Limitar(d.Saciedade),
    // ...
};
```

3. Um repositório que implementa `IBichinhoRepositorio` gravando em JSON. Pontos de atenção que a versão final trata (veja [`JsonBichinhoRepositorio.cs`](../projeto-final/src/BichoVirtual.Infraestrutura/Json/JsonBichinhoRepositorio.cs)):
   - Enum gravado como texto (`"Dragao"` em vez de `2`) — o arquivo continua legível e não quebra se a ordem do enum mudar.
   - Escrita **atômica**: grava num `.tmp` e depois renomeia, para não corromper o save se o programa cair no meio.
   - Arquivo inexistente = lista vazia (primeira execução).

Agora, ao fechar e abrir o jogo, seu bichinho continua lá — **e sentiu sua falta**, porque `UltimaAtualizacao` foi salvo e o tempo que passou é aplicado ao carregar.

➡️ Próximo: [Módulo 11 — Programação assíncrona](11-async-await.md)
