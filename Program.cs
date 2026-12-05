using Microsoft.EntityFrameworkCore;
using TiendaApp.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// ODS 9 / SOLID (SRP): Middleware de monitoreo con una sola responsabilidad.
// Justificación: Medir tiempos de respuesta en tiempo real permite detectar cuellos de botella
// y escalar la infraestructura antes de que afecten la experiencia del cliente.
app.Use(async (context, next) =>
{
    var timer = System.Diagnostics.Stopwatch.StartNew();

    // Encabezado de rastreo para verificar el monitoreo desde herramientas de red
    context.Response.Headers.Append("X-Server-Performance", "Tracking");

    await next(); // Pasa la petición al siguiente middleware del pipeline HTTP

    timer.Stop();
    var elapsedMs = timer.ElapsedMilliseconds;

    Console.WriteLine($"[MONITOR] {context.Request.Method} {context.Request.Path} - {elapsedMs}ms");
});

// ODS 9: Sitemap XML dinámico generado al vuelo sin archivos físicos en disco.
// Justificación: Facilita que motores de búsqueda (Google, Bing) indexen las rutas clave
// de la tienda, aumentando la visibilidad orgánica del negocio.
app.Map("/sitemap.xml", appBuilder =>
{
    appBuilder.Run(async context =>
    {
        context.Response.ContentType = "application/xml";

        var sitemapContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<urlset xmlns=""http://www.sitemaps.org/schemas/sitemap/0.9"">
    <url><loc>https://laeconomica.com/</loc><priority>1.0</priority></url>
    <url><loc>https://laeconomica.com/Productos</loc><priority>0.8</priority></url>
    <url><loc>https://laeconomica.com/promociones-del-mes/barrio-norte</loc><priority>0.9</priority></url>
</urlset>";

        await context.Response.WriteAsync(sitemapContent);
    });
});

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

