using Microsoft.EntityFrameworkCore;
using ProyectoGestor_VenturaEspejo_FAFA.Components;
using ProyectoGestor_VenturaEspejo_FAFA.Data;
using ProyectoGestor_VenturaEspejo_FAFA.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// LO AÑADIDO PARA CONECTAR CON SQL SERVER
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContextFactory<ConexionBD>(options =>
    options.UseSqlServer(connectionString));

// *********************

// Esto hace que 'UsuarioIniciado' sea como una variable global 
// que dura mientras el usuario no cierre el navegador
builder.Services.AddSingleton<NotificadorService>();
builder.Services.AddScoped<UsuarioIniciado>();


var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

//AÑADIDO TAMBIEN
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ConexionBD>();
    // Esto revisa si la tabla Tarjetas existe, y si no, la crea por ti en el servidor 'localhost'
    context.Database.EnsureCreated();
}
// *****************
app.Run();
