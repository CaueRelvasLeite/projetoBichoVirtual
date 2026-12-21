# Módulo 15 — Banco de dados com Entity Framework Core

> **Nível:** Profissional · **Tempo estimado:** 5 h

## 🎯 Objetivos

- Entender o que é um **ORM** e quando usá-lo.
- Configurar o **EF Core** com SQLite (e saber trocar por SQL Server/PostgreSQL).
- Mapear entidades com `DbContext` e Fluent API.
- Fazer consultas LINQ que viram SQL.
- Usar **migrations** para evoluir o banco.
- Conhecer relacionamentos, rastreamento e armadilhas de performance.

---

## 1. Banco relacional em 2 minutos

Dados ficam em **tabelas** (linhas e colunas). Cada linha tem uma **chave primária** (PK). Tabelas se relacionam por **chaves estrangeiras** (FK). A linguagem é **SQL**:

```sql
SELECT Nome, Saude FROM Bichinhos WHERE Saude < 40 ORDER BY Nome;
```

> Vale a pena estudar SQL básico por conta própria: SELECT, WHERE, JOIN, GROUP BY, INSERT, UPDATE, DELETE. Mesmo usando ORM, você vai precisar ler e otimizar SQL.

## 2. O que é um ORM?

**ORM** (*Object-Relational Mapper*) traduz entre **objetos C#** e **tabelas**. Você escreve LINQ, o EF Core gera SQL:

```csharp
var doentes = await db.Bichinhos.Where(b => b.Saude < 40).OrderBy(b => b.Nome).ToListAsync();
```

vira

```sql
SELECT ... FROM "Bichinhos" WHERE "Saude" < 40.0 ORDER BY "Nome"
```

Alternativas: **Dapper** (micro-ORM: você escreve o SQL, ele só mapeia — muito usado quando performance é crítica) e ADO.NET puro.

## 3. Configurando

```bash
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
# ou: Microsoft.EntityFrameworkCore.SqlServer / Npgsql.EntityFrameworkCore.PostgreSQL
dotnet tool install --global dotnet-ef
dotnet add package Microsoft.EntityFrameworkCore.Design   # no projeto de inicialização
```

### Entidades e DbContext

```csharp
public class Tutor
{
    public int Id { get; set; }                       // convenção: "Id" é a PK
    public string Nome { get; set; } = "";
    public List<Pet> Pets { get; set; } = [];         // 1 tutor : N pets
}

public class Pet
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public int TutorId { get; set; }                  // FK
    public Tutor Tutor { get; set; } = null!;         // navegação
}

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Tutor> Tutores => Set<Tutor>();
    public DbSet<Pet> Pets => Set<Pet>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Pet>(e =>
        {
            e.Property(p => p.Nome).HasMaxLength(50).IsRequired();
            e.HasIndex(p => p.Nome);
            e.HasOne(p => p.Tutor).WithMany(t => t.Pets).HasForeignKey(p => p.TutorId);
        });
    }
}
```

### Registrando no ASP.NET Core

```csharp
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Padrao")));
```

`DbContext` é registrado como **Scoped**: um por requisição.

## 4. CRUD

```csharp
// CREATE
var ana = new Tutor { Nome = "Ana" };
ana.Pets.Add(new Pet { Nome = "Rex" });
db.Tutores.Add(ana);
await db.SaveChangesAsync();          // ← só aqui o SQL é executado (INSERTs)

// READ
var tutor = await db.Tutores.FindAsync(1);                       // pela PK
var comPets = await db.Tutores.Include(t => t.Pets)              // carrega relacionados (JOIN)
                              .FirstOrDefaultAsync(t => t.Nome == "Ana");
var nomes = await db.Pets.Where(p => p.Nome.StartsWith("R"))
                         .Select(p => p.Nome)                    // projeção: traz só o necessário
                         .ToListAsync();

// UPDATE
tutor!.Nome = "Ana Maria";            // o EF detecta a mudança (change tracking)
await db.SaveChangesAsync();          // UPDATE só das colunas alteradas

// DELETE
db.Pets.Remove(pet);
await db.SaveChangesAsync();

// Operações em massa (EF Core 7+), sem carregar os objetos
await db.Pets.Where(p => p.TutorId == 1).ExecuteDeleteAsync();
await db.Pets.Where(p => p.Nome == "").ExecuteUpdateAsync(s => s.SetProperty(p => p.Nome, "Sem nome"));
```

### Change Tracking

O `DbContext` "lembra" dos objetos que carregou e, no `SaveChanges`, compara com o original para gerar os `UPDATE`s. Para consultas **somente leitura**, desligue para ganhar performance:

```csharp
var lista = await db.Pets.AsNoTracking().ToListAsync();
```

## 5. Migrations — versionando o banco

O schema do banco evolui junto com o código. Migrations são "commits" do banco:

```bash
dotnet ef migrations add Inicial          # gera código C# com o CREATE TABLE
dotnet ef database update                 # aplica no banco

# Mudou a entidade (nova propriedade)?
dotnet ef migrations add AdicionaApelido
dotnet ef database update

dotnet ef migrations script               # gera SQL para o DBA revisar/aplicar em produção
```

> `Database.EnsureCreated()` (usado no projeto final por simplicidade) cria o banco do zero, mas **não evolui** um banco existente. Em produção, use migrations.

## 6. Mapeando entidades ricas (encapsuladas)

O EF Core consegue trabalhar com entidades de **domínio rico** — `private set`, construtor privado, propriedades calculadas:

```csharp
public sealed class Bichinho
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; } = "";
    public Humor Humor => /* calculado */;

    private Bichinho() { }                  // o EF usa este construtor
    public Bichinho(string nome, ...) { }   // o seu código usa este
}
```

```csharp
bichinho.Property(b => b.Especie).HasConversion<string>();   // enum salvo como texto
bichinho.Ignore(b => b.Humor);                                // calculado: não vira coluna
bichinho.Property(b => b.Id).ValueGeneratedNever();          // o domínio gera o Guid
```

## 7. ⚠️ Armadilhas de performance

### N+1 queries

```csharp
// ❌ 1 query para tutores + 1 query POR tutor (lazy loading) = N+1
foreach (var t in await db.Tutores.ToListAsync())
    Console.WriteLine(t.Pets.Count);

// ✅ Uma query só
var tutores = await db.Tutores.Include(t => t.Pets).ToListAsync();
// ✅✅ Melhor ainda: projete só o que precisa
var resumo = await db.Tutores.Select(t => new { t.Nome, Qtd = t.Pets.Count }).ToListAsync();
```

### Trazer a tabela inteira para filtrar em memória

```csharp
// ❌ ToList() antes do Where: baixa TUDO e filtra em C#
var r = db.Pets.ToList().Where(p => p.Nome == "Rex");
// ✅ Where antes: o filtro vai para o SQL
var r2 = await db.Pets.Where(p => p.Nome == "Rex").ToListAsync();
```

`IQueryable<T>` (ainda não executado, vira SQL) x `IEnumerable<T>` (já em memória). Entender essa diferença é o que separa júnior de pleno em .NET.

### Veja o SQL gerado

```csharp
var sql = db.Pets.Where(p => p.Nome == "Rex").ToQueryString();
```

Ou ative o log `Microsoft.EntityFrameworkCore.Database.Command` em `Information`.

## 8. Padrão Repository com EF Core?

O `DbContext` já é uma implementação de *Unit of Work* + *Repository*. Muitos times usam o `DbContext` direto nos serviços. Outros (como neste projeto) mantêm um repositório para que o **domínio não dependa do EF Core**. Ambos são defensáveis — entenda os trade-offs.

---

## 🏋️ Exercícios

1. Transforme a API de tarefas do módulo 14 para usar EF Core + SQLite, com migrations.
2. Adicione uma entidade `Categoria` (1:N com `Tarefa`) e um endpoint que lista tarefas com o nome da categoria (use projeção).
3. Use `ToQueryString()` para ver o SQL de 3 consultas diferentes.

## 🐾 Passo do projeto

O projeto final persiste em SQLite com EF Core:

- [`BichoVirtualDbContext.cs`](../projeto-final/src/BichoVirtual.Infraestrutura/Dados/BichoVirtualDbContext.cs) — mapeamento com Fluent API (enum como string, propriedades ignoradas, tamanho máximo).
- [`EfBichinhoRepositorio.cs`](../projeto-final/src/BichoVirtual.Infraestrutura/Dados/EfBichinhoRepositorio.cs) — implementa a **mesma** `IBichinhoRepositorio` do JSON, usando `ExecuteDeleteAsync` e change tracking.
- [`DependencyInjection.cs`](../projeto-final/src/BichoVirtual.Infraestrutura/DependencyInjection.cs) — `AddBichoVirtualComSqlite(...)` registra tudo.

**Desafio profissional:** substitua `EnsureCreated()` por migrations:

```bash
cd projeto-final
dotnet tool install --global dotnet-ef
dotnet add src/BichoVirtual.Api package Microsoft.EntityFrameworkCore.Design --version 8.0.11
dotnet ef migrations add Inicial --project src/BichoVirtual.Infraestrutura --startup-project src/BichoVirtual.Api
```

E troque no `Program.cs`: `contexto.Database.Migrate();`

**Desafio 2:** crie a entidade `Tutor` (1:N com `Bichinho`) para que cada pessoa tenha seus próprios bichinhos.

➡️ Próximo: [Módulo 16 — Projeto final: Bicho Virtual](16-projeto-final-bicho-virtual.md)
