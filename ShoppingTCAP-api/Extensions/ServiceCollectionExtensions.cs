using ShoppingTCAP_api.Interfaces.Repositories;
using ShoppingTCAP_api.Interfaces.Services;
using ShoppingTCAP_api.Repositories;
using ShoppingTCAP_api.Services;

namespace ShoppingTCAP_api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddProjectServices(this IServiceCollection services)
        {
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IProductStockService, ProductStockService>();
            services.AddScoped<ICartService, CartService>();

            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IProductStockRepository, ProductStockRepository>();
            services.AddScoped<ICartRepository, CartRepository>();

            return services;
        }
    }
}
