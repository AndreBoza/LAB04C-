using Microsoft.EntityFrameworkCore;
using Lab04_Andreboza.Models;
using Lab04_Andreboza.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------
// 🔹 Configuración de servicios
// ----------------------------

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core con MySQL (usa el connection string de appsettings.json)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<TiendadbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Controladores (para trabajar con API estilo REST)
builder.Services.AddControllers();

// ----------------------------
// 🔹 Inyección de dependencias (UnitOfWork y repositorios genéricos)
// ----------------------------
// No es necesario registrar cada repositorio individual si usamos UnitOfWork genérico
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var app = builder.Build();

// ----------------------------
// 🔹 Middleware
// ----------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

// Mapea controladores
app.MapControllers();

app.Run();