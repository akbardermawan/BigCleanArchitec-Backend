



using Domain.Product.Repositories;

using Infrastructure.Logging;
using Infrastructure.Persistance.Context;
using Infrastructure.Persistance.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.DependencyInjection
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddInfrastructureService(
           this IServiceCollection services,
           IConfiguration config)
        {

            //DbContext
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    config.GetConnectionString("DefaultConnection"),
                     b => b.MigrationsAssembly("Infrastructure")));

    
            //Logging Registration
            services.AddInfrastructureLogging(config);



            //Repositories
            services.AddScoped<IProductRepository, ProductRepository>();



            return services;
        }
    }
}
 