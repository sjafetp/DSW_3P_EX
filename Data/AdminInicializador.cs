using Microsoft.AspNetCore.Identity;
using DSW_3P_EX.Models;
using DSW_3P_EX.Repositories;

namespace DSW_3P_EX.Data;

public static class AdminInicializador
{
    public static void Inicializar(
        IServiceProvider services,
        IConfiguration configuration)
    {
        var email = configuration["Auth:AdminEmail"];

        var password = configuration["Auth:AdminPassword"];

        if (string.IsNullOrWhiteSpace(email) &&
            string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Completa las credenciales del administrador."
            );
        }

        email = email.Trim().ToLowerInvariant();

        using var scope = services.CreateScope();

        var repository = scope.ServiceProvider
            .GetRequiredService<IEcommerceRepository>();

        var hasher = scope.ServiceProvider
            .GetRequiredService<IPasswordHasher<Usuario>>();

        repository.EjecutarEnTransaccion(() =>
        {
            var existente = repository
                .ObtenerTodos<Usuario>()
                .FirstOrDefault(u => u.Email == email);

            if (existente != null)
            {
                if (existente.Rol != "Administrador" ||
                    !existente.Activo)
                {
                    throw new InvalidOperationException(
                        "El correo ya pertenece a otra cuenta."
                    );
                }

                return false;
            }

            var admin = new Usuario
            {
                Nombre = "Administrador",
                Apellidos = "Tienda",
                Email = email,
                Telefono = "0000000000",
                Rol = "Administrador"
            };

            admin.PasswordHash = hasher.HashPassword(
                admin,
                password
            );

            repository.Agregar(admin);

            return true;
        });
    }
}