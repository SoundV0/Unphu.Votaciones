using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Unphu.Votaciones.Data;
using Unphu.Votaciones.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------- CADENA DE CONEXIÓN ----------
var connectionString = builder.Configuration.GetConnectionString("VotingConnection");

if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("No se encontró la cadena de conexión 'VotingConnection'. Revisa appsettings.json o secrets.json.");
}

builder.Services.AddDbContext<VotingDbContext>(options =>
    options.UseSqlServer(connectionString)
);
 
// ---------- CORS PARA REACT (localhost:3009) ----------
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
        policy =>
        {
            policy
                .WithOrigins("http://localhost:3009")   // React
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
});

// ---------- AUTH COOKIE ----------
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
    });

// MVC
builder.Services.AddControllersWithViews();

// ---------- SERVICIOS PARA TOKEN Y CORREO ----------
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddSingleton<IEmailSender, SmtpEmailSender>();
builder.Services.AddHostedService<OutboxEmailWorker>();

// ---------- BUILD APP ----------
var app = builder.Build();

// ---------- PIPELINE ----------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseCors(MyAllowSpecificOrigins);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
