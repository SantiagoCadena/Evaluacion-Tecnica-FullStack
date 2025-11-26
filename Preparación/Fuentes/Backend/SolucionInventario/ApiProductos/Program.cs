using Microsoft.EntityFrameworkCore;
using ApiProductos.Datos;

var builder = WebApplication.CreateBuilder(args);

// 1. CONFIGURACIÓN DE BASE DE DATOS
// Leemos la cadena de conexión del archivo appsettings.json
var connectionString = builder.Configuration.GetConnectionString("CadenaConexionSQL");

// Inyectamos el Contexto (Entity Framework) para que esté disponible en toda la app
builder.Services.AddDbContext<ContextoInventario>(options => 
    options.UseSqlServer(connectionString));

// 2. CONFIGURACIÓN DE CORS (Importante para que React no falle después)
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTodo", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
// Configuración para Swagger (la pantalla de pruebas)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configuración del Pipeline de peticiones
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("PermitirTodo"); // Activar los permisos para React

app.UseAuthorization();

app.MapControllers();

app.Run();


/*
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
*/