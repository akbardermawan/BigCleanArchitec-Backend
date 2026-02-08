

using Application.Common.Behaviors;
using Application.Product.Commands.Create;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Application.DependencyInjection
{
    public static class ServiceRegistration
    {

        public static IServiceCollection AddApplicationService(this IServiceCollection services)
        {

            // MediatR
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(CreateProductCommand).Assembly);
            });

            // FluentValidation
            services.AddValidatorsFromAssembly(typeof(CreateProductValidator).Assembly);

            //PipeLine
            services.AddTransient(
               typeof(IPipelineBehavior<,>),
               typeof(ValidationBehavior<,>)
           );



            return services;
        }

    }
}
