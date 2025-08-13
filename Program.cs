using BlazorServer.Data;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Http.Features;
using TIENDA.Services;

var builder = WebApplication.CreateBuilder(args);

// Configuración para archivos grandes
builder.Services.Configure<IISServerOptions>(options =>
{
    options.MaxRequestBodySize = 10 * 1024 * 1024; // 10MB
});

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 10 * 1024 * 1024; // 10MB
});

// Servicios para Blazor Server
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddSingleton<WeatherForecastService>();

// Servicio para consumir la API interna
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddHttpClient<UsuarioService>();

// Servicios de la aplicación
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IClasificacionService, ClasificacionService>();
builder.Services.AddScoped<IMarcaService, MarcaService>();
builder.Services.AddScoped<IRubroFamiliaService, RubroFamiliaService>();
builder.Services.AddScoped<ITipoService, TipoService>();
builder.Services.AddScoped<IProveedorService, ProveedorService>();
builder.Services.AddScoped<IListaPrecioService, ListaPrecioService>();
builder.Services.AddScoped<IPresentacionService, PresentacionService>();

// Habilitar controladores API
builder.Services.AddControllers();

var app = builder.Build();

// Configuración del pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts(); // Seguridad HTTPS
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Mapear controladores API (ej: api/usuarios)
app.MapControllers();

// Mapear Blazor Server (interfaz)
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
