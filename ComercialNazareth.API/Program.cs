using ComercialNazareth.API.Data.Interfaces;
using ComercialNazareth.API.Data.Repositories;
using ComercialNazareth.API.Hubs;
using ComercialNazareth.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSignalR();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ComercialNazareth", policy =>
    {
        policy
            .WithOrigins("https://localhost:7244")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// =====================================================
// REPOSITORIES
// =====================================================

builder.Services.AddScoped<
    IVentaRepository,
    VentaRepository
>();

// =====================================================
// SERVICES
// =====================================================

builder.Services.AddScoped<
    IVentaService,
    VentaService
>();


var app = builder.Build();

app.UseHttpsRedirection();

app.UseCors("ComercialNazareth");

app.UseAuthorization();

app.MapControllers();

app.MapHub<DashboardHub>("/dashboardHub");

app.Run();