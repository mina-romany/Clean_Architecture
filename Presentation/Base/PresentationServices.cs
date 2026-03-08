using Application.Interfaces;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Presentation.Middlewares;

namespace Presentation.Base
{
    public static class PresentationServices
    {
        public static IServiceCollection AddPresentationServices(this IServiceCollection services)
        {
            services.AddScoped<GlobalExceptionHandler>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IActiveDirectoryService, ActiveDirectoryService>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();

            return services;
        }
    }
}