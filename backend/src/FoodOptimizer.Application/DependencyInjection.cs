using FoodOptimizer.Application.Optimization;
using FoodOptimizer.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FoodOptimizer.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IMealPlanOptimizer, MealPlanOptimizer>();
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IOptimizationService, OptimizationService>();
        return services;
    }
}
