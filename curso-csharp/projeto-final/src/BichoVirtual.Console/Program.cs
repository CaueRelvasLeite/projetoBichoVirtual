using System.Text;
using BichoVirtual.Console;
using BichoVirtual.Dominio.Servicos;
using BichoVirtual.Infraestrutura.Json;

Console.OutputEncoding = Encoding.UTF8;

// Composição manual das dependências (a API usa o container de DI do ASP.NET).
var caminho = Path.Combine(AppContext.BaseDirectory, "dados", "bichinhos.json");
var repositorio = new JsonBichinhoRepositorio(caminho);
var cuidador = new CuidadorDeBichinhos(repositorio, TimeProvider.System);

var jogo = new Jogo(cuidador, repositorio);
await jogo.ExecutarAsync();
