using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SmartRestaurant.Application.Interfaces;
using SmartRestaurant.Application.Interfaces.Services;
using SmartRestaurant.Application.Services;
using System.Reflection;

namespace SmartRestaurant.Application
{
    public static class ServiceRegistration
    {
        public static void AddApplicationLayerIoc(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            // Aquí registrarás los servicios de negocio conforme se vayan creando
            // Ejemplo: services.AddTransient<IReservationService, ReservationService>();
            services.AddScoped<ReservationService>();
            services.AddScoped<IInventoryService, InventoryService>();
            services.AddScoped<IInventoryMovementService, InventoryMovementService>();
            services.AddScoped<IProductIngredientService, ProductIngredientService>();
            services.AddScoped<IInventoryConsumptionService, InventoryConsumptionService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IDailySaleService, DailySaleService>();
            services.AddScoped<IInvoiceService, InvoiceService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<ITableService, TableService>();
            services.AddScoped<ITableAvailabilityService, TableAvailabilityService>();
            services.AddScoped<ICategoryService, CategoryService>();
        }
    }
}