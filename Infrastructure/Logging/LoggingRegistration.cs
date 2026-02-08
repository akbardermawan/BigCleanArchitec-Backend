

using Application.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;

namespace Infrastructure.Logging
{
    //untuk mendaftarkan logging ke program.cs
   public static class LoggingRegistration
    {
        public static IServiceCollection AddInfrastructureLogging(
           this IServiceCollection services,
           IConfiguration configuration)
        {
           

            services.AddLogging(builder =>
            {
                builder.ClearProviders();
                builder.AddSerilog();
            });

            services.AddScoped(typeof(IAppLogger<>), typeof(AppLogger<>));

            return services;
        }
    }
}
