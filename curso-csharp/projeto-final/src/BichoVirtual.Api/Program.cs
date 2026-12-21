using BichoVirtual.Api;
using BichoVirtual.Infraestrutura;
using BichoVirtual.Infraestrutura.Dados;

var builder = WebApplication.CreateBuilder(args);

// ---------- Serviços (Injeção de Dependência) ----------
var connectionString = builder.Configuration.GetConnectionString("BichoVirtual")
    ?? "Data Source=bichovirtual.db";

builder.Services.AddBichoVirtualComSqlite(connectionString);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));

var app = builder.Build();

// ---------- Banco de dados ----------
// Para fins didáticos criamos o banco automaticamente.
// Em produção, prefira migrations: dotnet ef migrations add Inicial
using (var escopo = app.Services.CreateScope())
{
    var contexto = escopo.ServiceProvider.GetRequiredService<BichoVirtualDbContext>();
    contexto.Database.EnsureCreated();
}

// ---------- Pipeline HTTP ----------
app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
app.MapBichinhosEndpoints();

app.Run();

// Necessário para os testes de integração (WebApplicationFactory<Program>).
public partial class Program;
