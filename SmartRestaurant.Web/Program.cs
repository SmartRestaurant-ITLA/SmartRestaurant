
using SmartRestaurant.Application;
using SmartRestaurant.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Registro de servicios.

builder.Services.AddControllersWithViews();

builder.Services.AddPersistenceLayerIoc(
    builder.Configuration
);

builder.Services.AddApplicationLayerIoc();

var app = builder.Build();

// Configuración de la aplicación.

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// Home como página de inicio del sistema.

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
