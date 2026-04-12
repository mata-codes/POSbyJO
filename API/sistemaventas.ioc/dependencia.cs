using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using sistemaventas.dal.dbcontext;
using sistemaventas.dal.repositories;
using sistemaventas.dal.repositories.contrato;
using sistemaventas.utility;
using sistemaventas.bll;
using sistemaventas.bll.servicios;

namespace sistemaventas.ioc;

public static class Dependencia
{

    public static void InyectarDependencias(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<DbventasContext>(options =>
                    options.UseNpgsql(
                        configuration.GetConnectionString("connection")));
        services.AddTransient(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IVentaRepository, VentaRepository>();

        services.AddAutoMapper(cfg => { }, typeof(AutoMapperProfile));
        services.AddScoped<IRolService, RolService>();
        services.AddScoped<IUsuarioservice, UsuarioService>();
        services.AddScoped<ICategoriaService, CategoriaService>();
        services.AddScoped<IProductoService, ProductoService>();
        services.AddScoped<IVentaService, VentaService>();
        services.AddScoped<IDashBoardService, DashBoardService>();
        services.AddScoped<IMenuService, MenuService>();
    }

}

