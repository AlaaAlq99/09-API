
using E_Commerce.Application.Contracts;
using E_Commerce.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace E_Commerce.Application.Extentions
{
    public static class ApplicationServicesRegestration
    {
        public static IServiceCollection AddApplicationServices (this IServiceCollection services)
        {
            //كده هيدور علي اي بروفايل عندك
            services.AddAutoMapper(c => { }, typeof(ApplicationServicesRegestration).Assembly);
            services.AddScoped<IProductServices, ProductServices>();
            services.AddScoped<IBasketServices, BasketServices>();
            services.AddSingleton<ICasheService, CasheServices>();
            services.AddScoped<IAuthanticationService, AuthanticationService>();
            return services;
        }
    }
}
