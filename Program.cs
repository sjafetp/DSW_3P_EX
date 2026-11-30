using DSW_3P_EX.Repositories;
using Microsoft.AspNetCore.Identity;
using DSW_3P_EX.Models;
using DSW_3P_EX.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using DSW_3P_EX.Filters;
using Microsoft.EntityFrameworkCore;
using DSW_3P_EX.Data;
using System.Security.Claims;
using Microsoft.OpenApi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options => options.Filters.Add<ApiExceptionFilter>());
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer(
        (document, context, cancellationToken) =>
        {
            document.Components ??= new OpenApiComponents();

            document.Components.SecuritySchemes =
                new Dictionary<string, IOpenApiSecurityScheme>
                {
                    ["Bearer"] = new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT"
                    }
                };

            return Task.CompletedTask;
        });

    options.AddOperationTransformer(
        (operation, context, cancellationToken) =>
        {
            var metadata =
                context.Description.ActionDescriptor
                    .EndpointMetadata;

            bool requiereToken =
                metadata.OfType<IAuthorizeData>().Any()
                && !metadata.OfType<IAllowAnonymous>().Any();

            if (requiereToken)
            {
                operation.Security ??= [];

                operation.Security.Add(
                    new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference(
                            "Bearer",
                            context.Document
                        )] = []
                    }
                );
            }

            return Task.CompletedTask;
        });
});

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

// Esquema definitivo. La clave y la generacion de JWT.
var jwt = builder.Configuration.GetSection("Jwt");

var clave = new SymmetricSecurityKey(
    Convert.FromBase64String(
        jwt["Key"] ?? throw new InvalidOperationException(
            "Falta configurar Jwt:Key."
        )
    )
);

builder.Services
    .AddAuthentication(
        JwtBearerDefaults.AuthenticationScheme
    )
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwt["Issuer"],

                ValidateAudience = true,
                ValidAudience = jwt["Audience"],

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = clave,

                RequireSignedTokens = true,

                NameClaimType = ClaimTypes.Name,
                RoleClaimType = ClaimTypes.Role,

                ClockSkew = TimeSpan.Zero
            };
    });

builder.Services.AddAuthorization();

var origins = builder.Configuration
    .GetSection("Cors:Origins")
    .Get<string[]>()!;

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.Configure<ForwardedHeadersOptions>(
    options =>
    {
        options.ForwardedHeaders =
            ForwardedHeaders.XForwardedFor |
            ForwardedHeaders.XForwardedProto;
    }
);

var app = builder.Build();

app.UseForwardedHeaders();

AdminInicializador.Inicializar(
    app.Services,
    app.Configuration
);

if (app.Environment.IsDevelopment() ||
    app.Configuration.GetValue<bool>("Swagger:Enabled"))
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "DSW_3P_EX API v1"
        );
    });
}

app.UseRouting();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();