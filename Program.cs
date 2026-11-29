var builder = WebApplication.CreateBuilder(args);

// Registro de controladores
builder.Services.AddControllers();

// Documentación OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// OpenAPI en desarrollo
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Mapeo de controladores
app.MapControllers();

app.Run();