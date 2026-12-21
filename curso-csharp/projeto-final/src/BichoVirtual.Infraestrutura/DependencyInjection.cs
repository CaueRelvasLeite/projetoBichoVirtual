using BichoVirtual.Dominio;
using BichoVirtual.Dominio.Servicos;
using BichoVirtual.Infraestrutura.Dados;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BichoVirtual.Infraestrutura;

/// <summary>Métodos de extensão para registrar tudo no container de DI.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddBichoVirtualComSqlite(
        this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<BichoVirtualDbContext>(o => o.UseSqlite(connectionString));
        services.AddScoped<IBichinhoRepositorio, EfBichinhoRepositorio>();
        services.AddScoped<CuidadorDeBichinhos>();
        services.AddSingleton(TimeProvider.System);
        return services;
    }
}
