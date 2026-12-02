using DSW_Proyecto.models;
using DSW_Proyecto.repositories;
using Microsoft.AspNetCore.Identity;

namespace DSW_Proyecto.data;

public static class InicializadorDatos
{
    public static void CrearAdministrador(IServiceProvider servicios, IConfiguration configuracion)
    {
        using var alcance = servicios.CreateScope();
        var usuarioRepository = alcance.ServiceProvider.GetRequiredService<IUsuarioRepository>();
        var passwordHasher = alcance.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>();

        if (usuarioRepository.ExisteAdministrador())
        {
            return;
        }

        var correo = configuracion["ADMIN_CORREO"];
        var contrasena = configuracion["ADMIN_CONTRASENA"];

        if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(contrasena))
        {
            throw new InvalidOperationException("ADMIN_CORREO y ADMIN_CONTRASENA deben estar definidas en .env para crear el administrador.");
        }

        var administrador = new Usuario
        {
            Nombre = "Administrador",
            Apellidos = "General",
            Correo = correo.Trim().ToLowerInvariant(),
            Telefono = "0000000000",
            Rol = "Administrador",
            FechaRegistro = DateTime.UtcNow
        };
        administrador.ContrasenaHash = passwordHasher.HashPassword(administrador, contrasena);

        usuarioRepository.Agregar(administrador);
    }
}
