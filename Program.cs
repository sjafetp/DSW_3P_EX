using DSW_3P_EX.Repositories;
using Microsoft.AspNetCore.Identity;
using DSW_3P_EX.Models;
using DSW_3P_EX.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using DSW_3P_EX.Filters;
using Microsoft.EntityFrameworkCore;
using DSW_3P_EX.Data;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options => options.Filters.Add<ApiExceptionFilter>());
builder.Services.AddOpenApi();

var provider = builder.Configuration["PersistenceProvider"];

switch (provider)
{
    case "JSON":

        builder.Services.AddScoped<
            IEcommerceRepository,
            EcommerceJsonRepository>();

        break;

    case "SQLServer":

        builder.Services.AddDbContext<AppDbContext>(
            options => options.UseSqlServer(
                builder.Configuration.GetConnectionString(
                    "SqlServerConnection"
                )
            )
        );

        builder.Services.AddScoped<
            IEcommerceRepository,
            EcommerceSqlRepository>();

        break;

    case "PostgreSQL":

        builder.Services.AddDbContext<PostgreSqlDbContext>(
            options => options.UseNpgsql(
                builder.Configuration.GetConnectionString(
                    "PostgreSqlConnection"
                )
            )
        );

        builder.Services.AddScoped<
            IEcommerceRepository,
            EcommercePostgreSqlRepository>();

        break;

    default:

        throw new InvalidOperationException(
            $"Proveedor de persistencia no valido: {provider}"
        );
}

builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IDireccionService, DireccionService>();
builder.Services.AddScoped<ICarritoService, CarritoService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

// Esquema definitivo. La clave y la generacion de JWT se agregaran en su etapa.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        RequireSignedTokens = true,
        ValidateLifetime = true
    };
});
builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "DSW_3P_EX API v1"));
}

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();