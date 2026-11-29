using DSW_3P_EX.Repositories;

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

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();
app.Run();