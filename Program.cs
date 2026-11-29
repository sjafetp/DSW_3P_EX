using DSW_3P_EX.Repositories;
using Microsoft.AspNetCore.Identity;
using DSW_3P_EX.Models;
using DSW_3P_EX.Services;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var provider = builder.Configuration["PersistenceProvider"];
switch (provider)
{
    case "JSON":
        builder.Services.AddScoped<IEcommerceRepository, EcommerceJsonRepository>();
        break;
    default:
        throw new InvalidOperationException($"Proveedor de persistencia no valido: {provider}");
}

builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IDireccionService, DireccionService>();
builder.Services.AddScoped<ICarritoService, CarritoService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();
app.Run();