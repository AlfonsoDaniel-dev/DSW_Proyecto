using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DSW_Proyecto.models;
using DSW_Proyecto.repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace DSW_Proyecto.services;

public class AutenticacionService : IAutenticacionService
{
    private const int LongitudMinimaContrasena = 8;

    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasher<Usuario> _passwordHasher;
    private readonly IConfiguration _configuration;

    public AutenticacionService(IUsuarioRepository usuarioRepository, IPasswordHasher<Usuario> passwordHasher, IConfiguration configuration)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }

    public Usuario Registrar(Usuario datos, string contrasena, string confirmarContrasena)
    {
        ArgumentNullException.ThrowIfNull(datos);

        var correo = Validaciones.NormalizarCorreo(datos.Correo);

        Validaciones.Requerido(datos.Nombre, "nombre");
        Validaciones.Longitud(datos.Nombre, "nombre", 100);
        Validaciones.Requerido(datos.Apellidos, "apellidos");
        Validaciones.Longitud(datos.Apellidos, "apellidos", 150);
        Validaciones.Correo(correo);
        Validaciones.Telefono(datos.Telefono);
        ValidarContrasena(contrasena, confirmarContrasena);

        if (_usuarioRepository.ExisteCorreo(correo))
        {
            throw new InvalidOperationException("Ya existe una cuenta registrada con ese correo.");
        }

        var usuario = new Usuario
        {
            Nombre = datos.Nombre.Trim(),
            Apellidos = datos.Apellidos.Trim(),
            Correo = correo,
            Telefono = datos.Telefono.Trim(),
            Rol = "Cliente",
            FechaRegistro = DateTime.UtcNow
        };
        usuario.ContrasenaHash = _passwordHasher.HashPassword(usuario, contrasena);

        _usuarioRepository.Agregar(usuario);

        return usuario;
    }

    public Usuario? IniciarSesion(string correo, string contrasena)
    {
        Validaciones.Requerido(correo, "correo");
        Validaciones.Requerido(contrasena, "contraseña");

        var usuario = _usuarioRepository.ObtenerPorCorreo(Validaciones.NormalizarCorreo(correo));

        if (usuario == null)
        {
            _passwordHasher.HashPassword(new Usuario(), contrasena);
            return null;
        }

        var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.ContrasenaHash, contrasena);
        if (resultado == PasswordVerificationResult.Failed)
        {
            return null;
        }

        if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
        {
            usuario.ContrasenaHash = _passwordHasher.HashPassword(usuario, contrasena);
            _usuarioRepository.Actualizar(usuario);
        }

        return usuario;
    }

    public string GenerarToken(Usuario usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);

        var clave = _configuration["JWT_KEY"]
            ?? throw new InvalidOperationException("JWT_KEY no está definida en .env");
        var emisor = _configuration["JWT_ISSUER"] ?? "DSW_Proyecto";
        var audiencia = _configuration["JWT_AUDIENCE"] ?? "DSW_Proyecto.Clientes";
        var minutos = int.TryParse(_configuration["JWT_EXPIRATION_MINUTES"], out var valor) && valor > 0 ? valor : 120;

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Email, usuario.Correo),
            new Claim(ClaimTypes.Role, usuario.Rol),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var credenciales = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: emisor,
            audience: audiencia,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(minutos),
            signingCredentials: credenciales);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static void ValidarContrasena(string contrasena, string confirmacion)
    {
        Validaciones.Requerido(contrasena, "contraseña");

        if (contrasena.Length < LongitudMinimaContrasena)
        {
            throw new ArgumentException($"La contraseña debe tener al menos {LongitudMinimaContrasena} caracteres.");
        }

        if (contrasena != confirmacion)
        {
            throw new ArgumentException("Las contraseñas no coinciden.");
        }
    }
}
