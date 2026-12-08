using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Http.Features;
using ComercialNazareth.Data.Interfaces;
using ComercialNazareth.Data.Repositories;
using ComercialNazareth.Models;
using ComercialNazareth.Services;
using QuestPDF.Infrastructure;
using System.Data;

var builder = WebApplication.CreateBuilder(args);

// =====================================================
// MVC
// =====================================================

builder.Services.AddControllersWithViews();

// Límite único para imágenes de productos (crear y editar).
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 50L * 1024 * 1024;
});


// =====================================================
// AUTENTICACIÓN POR COOKIES
// =====================================================

builder.Services
    .AddAuthentication(
        CookieAuthenticationDefaults.AuthenticationScheme
    )
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";

        options.AccessDeniedPath =
            "/Auth/AccessDenied";

        options.ExpireTimeSpan =
            TimeSpan.FromMinutes(30);

        options.SlidingExpiration = true;

        options.Cookie.HttpOnly = true;

        options.Cookie.IsEssential = true;
    });


// =====================================================
// PASSWORD HASHER
// =====================================================

builder.Services.AddScoped<
    IPasswordHasher<Usuario>,
    PasswordHasher<Usuario>
>();


// =====================================================
// REPOSITORIES
// =====================================================

builder.Services.AddScoped<
    IProductoRepository,
    ProductoRepository
>();

builder.Services.AddScoped<
    ICategoriaRepository,
    CategoriaRepository
>();

builder.Services.AddScoped<
    IMarcaRepository,
    MarcaRepository
>();

builder.Services.AddScoped<
    IClienteRepository,
    ClienteRepository
>();

builder.Services.AddScoped<
    IUsuarioRepository,
    UsuarioRepository
>();

builder.Services.AddScoped<
    IVentaRepository,
    VentaRepository
>();

builder.Services.AddScoped<
    IReporteRepository,
    ReporteRepository
>();

builder.Services.AddScoped<ICompraRepository, CompraRepository>();

builder.Services.AddHttpClient<IReniecService, ReniecService>(
    client =>
    {
        client.BaseAddress =
            new Uri(
                builder.Configuration["ReniecApi:BaseUrl"]!
        );

    client.Timeout = TimeSpan.FromSeconds(10);

    client.DefaultRequestHeaders.Add(
        "Accept",
        "application/json"
    );
});

QuestPDF.Settings.License = LicenseType.Community;

// =====================================================
// CREAR APLICACIÓN
// =====================================================

var app = builder.Build();


// =====================================================
// PIPELINE HTTP
// =====================================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");

    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

// Primero autenticación
app.UseAuthentication();

// Después autorización
app.UseAuthorization();


// =====================================================
// RUTA PRINCIPAL
// =====================================================

// Al abrir "/" comienza en Login
app.MapControllerRoute(
    name: "default",
    pattern:
        "{controller=Auth}/{action=Login}/{id?}"
);

app.Run();
