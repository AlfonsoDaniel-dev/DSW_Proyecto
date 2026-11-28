using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DSW_Proyecto.DTOs;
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

    public UsuarioDTO Registrar(RegistroDTO registro)
    {
        ArgumentNullException.ThrowIfNull(registro);

        var correo = Validaciones.NormalizarCorreo(registro.Correo);

        Validaciones.Requerido(registro.Nombre, "nombre");
        Validaciones.Longitud(registro.Nombre, "nombre", 100);
        Validaciones.Requerido(registro.Apellidos, "apellidos");
        Validaciones.Longitud(registro.Apellidos, "apellidos", 150);
        Validaciones.Correo(correo);
        Validaciones.Telefono(registro.Telefono);
        ValidarContrasena(registro.Contrasena, registro.ConfirmarContrasena);

        if (_usuarioRepository.ExisteCorreo(correo))
        {
            throw new InvalidOperationException("Ya existe una cuenta registrada con ese correo.");
        }

        var usuario = new Usuario
        {
            Nombre = registro.Nombre.Trim(),
            Apellidos = registro.Apellidos.Trim(),
            Correo = correo,
            Telefono = registro.Telefono.Trim(),
            Rol = Rol.Cliente,
            FechaRegistro = DateTime.UtcNow
        };
        usuario.ContrasenaHash = _passwordHasher.HashPassword(usuario, registro.Contrasena);

        _usuarioRepository.Agregar(usuario);

        return UsuarioDTO.DesdeEntidad(usuario);
    }

    public LoginRespuestaDTO? IniciarSesion(LoginDTO login)
    {
        ArgumentNullException.ThrowIfNull(login);

        Validaciones.Requerido(login.Correo, "correo");
        Validaciones.Requerido(login.Contrasena, "contraseña");

        var correo = Validaciones.NormalizarCorreo(login.Correo);
        var usuario = _usuarioRepository.ObtenerPorCorreo(correo);

        if (usuario == null)
        {
            _passwordHasher.HashPassword(new Usuario(), login.Contrasena);
            return null;
        }

        var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.ContrasenaHash, login.Contrasena);
        if (resultado == PasswordVerificationResult.Failed)
        {
            return null;
        }

        if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
        {
            usuario.ContrasenaHash = _passwordHasher.HashPassword(usuario, login.Contrasena);
            _usuarioRepository.Actualizar(usuario);
        }

        return GenerarToken(usuario);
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

    private LoginRespuestaDTO GenerarToken(Usuario usuario)
    {
        var clave = _configuration["JWT_KEY"]
            ?? throw new InvalidOperationException("JWT_KEY no está definida en .env");
        var emisor = _configuration["JWT_ISSUER"] ?? "DSW_Proyecto";
        var audiencia = _configuration["JWT_AUDIENCE"] ?? "DSW_Proyecto.Clientes";
        var minutos = int.TryParse(_configuration["JWT_EXPIRATION_MINUTES"], out var valor) && valor > 0 ? valor : 120;

        var expiracion = DateTime.UtcNow.AddMinutes(minutos);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Email, usuario.Correo),
            new Claim(ClaimTypes.Role, usuario.Rol.ToString()),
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
            expires: expiracion,
            signingCredentials: credenciales);

        return new LoginRespuestaDTO
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiraEnUtc = expiracion,
            Usuario = UsuarioDTO.DesdeEntidad(usuario)
        };
    }
}
