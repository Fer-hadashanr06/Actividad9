using Microsoft.EntityFrameworkCore;
using TiendaApp.Data;

var builder = WebApplication.CreateBuilder(args);

// Servicios (Inyección de Dependencias)
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// ============================================================
// MIDDLEWARE 1: MONITOREO DE RENDIMIENTO
// RECOMENDACIÓN SOLID: cumple el Principio de Responsabilidad
// Única (SRP): este componente SOLO mide tiempos; no conoce
// controladores, vistas ni base de datos.
// ODS 9 (Infraestructura): medir cada petición permite detectar
// páginas lentas ANTES de que afecten a los clientes de
// "La Económica" y planificar la escalabilidad con datos reales.
// FLUJO HTTP: Request -> [Monitor] -> siguiente componente -> Response
// ============================================================
app.Use(async (context, next) =>
{
    var timer = System.Diagnostics.Stopwatch.StartNew();

    // Encabezado de rastreo en la respuesta
    context.Response.Headers.Append("X-Server-Performance", "Tracking");

    await next(); // Pasamos la petición al siguiente componente del pipeline

    timer.Stop();
    var elapsedMs = timer.ElapsedMilliseconds;

    // Log de rendimiento en consola
    Console.WriteLine($"[MONITOR] {context.Request.Method} {context.Request.Path} - {elapsedMs}ms");
});

// ============================================================
// MIDDLEWARE 2: SITEMAP DINÁMICO (/sitemap.xml)
// No existe un archivo físico: el XML se genera "al vuelo".
// Visibilidad del negocio: Google y Bing descubren y indexan las
// páginas de Doña Martha sin que ella publique nada manualmente.
// Escalabilidad: en producción, las URL saldrían del
// ApplicationDbContext (LINQ), así el mapa crece con el catálogo.
// app.Map crea una RAMA del pipeline: solo se ejecuta para /sitemap.xml.
// ============================================================
app.Map("/sitemap.xml", appBuilder =>
{
    appBuilder.Run(async context =>
    {
        context.Response.ContentType = "application/xml";

        // Simulación de obtención de rutas desde la base de datos (LINQ)
        var sitemapContent = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<urlset xmlns=""http://www.sitemaps.org/schemas/sitemap/0.9"">
  <url><loc>https://laeconomica.com/</loc><priority>1.0</priority></url>
  <url><loc>https://laeconomica.com/Productos</loc><priority>0.8</priority></url>
  <url><loc>https://laeconomica.com/Ofertas</loc><priority>0.9</priority></url>
  <url><loc>https://laeconomica.com/promociones-del-mes/barrio-norte</loc><priority>0.9</priority></url>
</urlset>";

        await context.Response.WriteAsync(sitemapContent);
    });
});

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
