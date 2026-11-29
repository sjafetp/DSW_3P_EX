using System.Net.Mail;
using Microsoft.AspNetCore.Identity;
using DSW_3P_EX.DTOs;
using DSW_3P_EX.Models;
using DSW_3P_EX.Repositories;

namespace DSW_3P_EX.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IEcommerceRepository _repository;
    private readonly IPasswordHasher<Usuario> _hasher;
    public UsuarioService(IEcommerceRepository repository, IPasswordHasher<Usuario> hasher)
    {
        _repository = repository;
        _hasher = hasher;
    }

    public UsuarioDto Registrar(RegistroDto dto)
    {
        ValidarDatos(dto.Nombre, dto.Apellidos, dto.Email, dto.Telefono);
        if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password != dto.ConfirmarPassword)
            throw new ArgumentException("Las contraseñas son obligatorias y deben coincidir.");

        return _repository.EjecutarEnTransaccion(() =>
        {
            string email = dto.Email.Trim().ToLowerInvariant();
            ValidarCorreoUnico(email);
            var usuario = new Usuario
            {
                Nombre = dto.Nombre.Trim(), Apellidos = dto.Apellidos.Trim(),
                Email = email, Telefono = dto.Telefono.Trim(), Rol = "Cliente"
            };
            usuario.PasswordHash = _hasher.HashPassword(usuario, dto.Password);
            _repository.Agregar(usuario);
            _repository.Agregar(new Carrito { UsuarioId = usuario.Id });
            return Mapear(usuario);
        });
    }

    public UsuarioDto? ValidarCredenciales(LoginDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password)) return null;
        var usuario = _repository.ObtenerTodos<Usuario>()
            .FirstOrDefault(u => u.Email == dto.Email.Trim().ToLowerInvariant() && u.Activo);
        if (usuario == null) return null;
        return _hasher.VerifyHashedPassword(usuario, usuario.PasswordHash, dto.Password)
            == PasswordVerificationResult.Failed ? null : Mapear(usuario);
    }

    public UsuarioDto? ObtenerPerfil(int usuarioId)
    {
        var usuario = _repository.ObtenerPorId<Usuario>(usuarioId);
        return usuario == null || !usuario.Activo ? null : Mapear(usuario);
    }

    public UsuarioDto? ActualizarPerfil(int usuarioId, PerfilActualizarDto dto)
    {
        return _repository.EjecutarEnTransaccion<UsuarioDto?>(() =>
        {
            var usuario = _repository.ObtenerPorId<Usuario>(usuarioId);
            if (usuario == null || !usuario.Activo) return null;
            ValidarDatos(dto.Nombre, dto.Apellidos, dto.Email, dto.Telefono);
            string email = dto.Email.Trim().ToLowerInvariant();
            ValidarCorreoUnico(email, usuarioId);
            usuario.Nombre = dto.Nombre.Trim();
            usuario.Apellidos = dto.Apellidos.Trim();
            usuario.Email = email;
            usuario.Telefono = dto.Telefono.Trim();
            _repository.Actualizar(usuario);
            return Mapear(usuario);
        });
    }

    private static void ValidarDatos(string nombre, string apellidos, string email, string telefono)
    {
        if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellidos) ||
            string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(telefono))
            throw new ArgumentException("Nombre, apellidos, correo y telefono son obligatorios.");
        if (email.Trim().Length > 254 || !MailAddress.TryCreate(email.Trim(), out var correo) ||
            correo.Address != email.Trim())
            throw new ArgumentException("Correo electronico invalido.");
    }

    private void ValidarCorreoUnico(string email, int id = 0)
    {
        if (_repository.ObtenerTodos<Usuario>().Any(u => u.Id != id && u.Email == email))
            throw new ConflictoException("El correo ya esta registrado.");
    }

    private static UsuarioDto Mapear(Usuario u) => new(u.Id, u.Nombre, u.Apellidos,
        u.Email, u.Telefono, u.Rol, u.FechaRegistro, u.Activo);
}