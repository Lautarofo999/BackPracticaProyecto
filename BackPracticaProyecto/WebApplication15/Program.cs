using Microsoft.EntityFrameworkCore;
using CDatos.Contexts;
using CLogica.Contracts;
using CLogica.Implementations;
using CDatos.Contracts;
using CDatos.Implementations;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");  

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddScoped<IRepositorioProducto, RepositorioProducto>();
builder.Services.AddScoped<IRepositorioCelularNuevo, RepositorioCelularNuevo>();
builder.Services.AddScoped<IRepositorioCelularUsado, RepositorioCelularUsado>();
builder.Services.AddScoped<IRepositorioCliente, RepositorioCliente>();
builder.Services.AddScoped<IRepositorioNotebook, RepositorioNotebook>(); 
builder.Services.AddScoped<IRepositorioPedido, RepositorioPedido>();
builder.Services.AddScoped<IRepositorioAdministrador, RepositorioAdministrador>();


builder.Services.AddScoped<ILogicaProducto, LogicaProducto>();
builder.Services.AddScoped<ILogicaCelularNuevo, LogicaCelularNuevo>();
builder.Services.AddScoped<ILogicaCelularUsado, LogicaCelularUsado>();
builder.Services.AddScoped<ILogicaPedido, LogicaPedido>();
builder.Services.AddScoped<ILogicaCliente, LogicaCliente>();
builder.Services.AddScoped<ILogicaNotebook, LogicaNotebook>();
builder.Services.AddScoped<ILogicaAdministrador, LogicaAdministrador>();



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
