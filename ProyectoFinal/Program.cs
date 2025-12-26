/*
    Program.cs
    Configuración principal de la aplicación ASP.NET Core.
    Define servicios, middleware, autenticación, sesión y rutas.
*/

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal.DAL;
using ProyectoFinal.Models;

// =======================
// Configuración y logging
// =======================
var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// =====================
// Registro de servicios
// =====================
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<IntercambioCulturalContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("IntercambioCulturalContext"))
           .EnableSensitiveDataLogging()
           .EnableDetailedErrors()
);
builder.Services.AddScoped<UserDAL>();
builder.Services.AddScoped<ActividadDAL>();
builder.Services.AddScoped<IdiomaDAL>();
builder.Services.AddScoped<MensajeDAL>();
builder.Services.AddScoped<RecetaDAL>();
builder.Services.AddScoped<PaisDAL>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = "CookieAuthentication";
}).AddCookie("CookieAuthentication", options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

// ===========================
// Configuración de middleware
// ===========================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

// =================================================
// Middleware global para control de perfil completo
// =================================================
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value?.ToLower() ?? string.Empty;
    bool isPublic =
        path.StartsWith("/css") || path.StartsWith("/js") || path.StartsWith("/img") || path.StartsWith("/lib") ||
        path.Contains("/account/login") || path.Contains("/account/register") ||
        path.Contains("/home/index") || path.Contains("/usuario/modificarperfil") ||
        path.StartsWith("/help");
    if (isPublic)
    {
        await next();
        return;
    }
    var sessionId = context.Session.GetInt32("IdUsuario");
    if (sessionId.HasValue)
    {
        var userDal = context.RequestServices.GetRequiredService<UserDAL>();
        var isComplete = await userDal.IsProfileCompleteAsync(sessionId.Value);
        context.Session.SetString("ProfileComplete", isComplete ? "true" : "false");
        context.Session.SetString("Controls", isComplete ? "true" : "false");
        if (!isComplete)
        {
            context.Response.Redirect($"/Usuario/ModificarPerfil?id={sessionId.Value}");
            return;
        }
    }
    else
    {
        context.Response.Redirect("/Home/Index");
        return;
    }
    await next();
});

app.UseAuthorization();

// ======================
// Configuración de rutas
// ======================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();