using BankApi.Data;
using BankApi.Services.Implementacion;
using BankApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//cadena de conexión
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

//DbContext
builder.Services.AddDbContext<BankDbContext>(options =>
    options.UseSqlite(connectionString));

//DI
builder.Services.AddScoped<IClienteService, ClienteServices>();
builder.Services.AddScoped<ICuentaBancariaService, CuentaBancariaService>();
builder.Services.AddScoped<ITransaccionService, TransaccionService>();
builder.Services.AddScoped<ICalculadoraInteresService, CalculadoraInteresService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
