using DSW_Proyecto.models;
using DSW_Proyecto.services;
using Microsoft.AspNetCore.Identity;

namespace DSW_Proyecto.data;

public static class InicializadorDatos
{
    public static void CrearAdministrador(IServiceProvider servicios)
    {
        using var scope = servicios.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<PostgresContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("InicializadorDatos");

        if (context.Usuarios.Any(u => u.Rol == Rol.Administrador))
        {
            return;
        }

        var correo = Validaciones.NormalizarCorreo(configuration["ADMIN_CORREO"]);
        var contrasena = configuration["ADMIN_CONTRASENA"];

        if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(contrasena))
        {
            logger.LogWarning("No hay administrador: define ADMIN_CORREO y ADMIN_CONTRASENA en .env.");
            return;
        }

        if (context.Usuarios.Any(u => u.Correo == correo))
        {
            logger.LogWarning("No se creó el administrador: el correo {Correo} ya pertenece a otra cuenta.", correo);
            return;
        }

        var administrador = new Usuario
        {
            Nombre = "Administrador",
            Apellidos = "Sistema",
            Correo = correo,
            Telefono = "0000000000",
            Rol = Rol.Administrador,
            FechaRegistro = DateTime.UtcNow
        };
        administrador.ContrasenaHash = hasher.HashPassword(administrador, contrasena);

        context.Usuarios.Add(administrador);
        context.SaveChanges();

        logger.LogInformation("Administrador {Correo} creado.", correo);
    }
}
