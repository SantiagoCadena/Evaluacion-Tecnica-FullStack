using ApiTransacciones.Datos;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. BASE DE DATOS
var connectionString = builder.Configuration.GetConnectionString("CadenaConexionSQL");
builder.Services.AddDbContext<ContextoTransacciones>(options =>
    options.UseSqlServer(connectionString));

// 2. CLIENTE HTTP
// Registramos un cliente llamado "ClienteProductos" que ya sabe a dónde llamar.
// Usamos el puerto 5042
builder.Services.AddHttpClient("ClienteProductos", client =>
{
    client.BaseAddress = new Uri("http://localhost:5042/");
});

// 3. CORS (Para que React entre después)
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTodo", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configuración del entorno de desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("PermitirTodo");
app.UseAuthorization();
app.MapControllers();

app.Run();