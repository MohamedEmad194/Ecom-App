using Ecom.Core.Intefaces;
using Ecom.infrastructure.Data;
using Ecom.infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ecom.infrastructure
{
    public static class InfrastructureRegistration
    {
        public static IServiceCollection infrastructureConfiguration(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddScoped  (typeof(Core.Intefaces.IGenricRepository<>), typeof(Repositories.GenricRepository<>));
            //Apply UnitOfWork
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            //Apply DbContext
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("Ecom"));
            });
            return services;
        }
    }
}
