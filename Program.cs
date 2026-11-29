using System.Security.Claims;
using System.Text;
using DSW_Proyecto.data;
using DSW_Proyecto.models;
using DSW_Proyecto.repositories;
using DSW_Proyecto.services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(args);

// ── Base de datos (PostgreSQL en Docker) ──
// Primero .env (DB_CONNECTION_STRING); si no existe, ConnectionStrings:PostgresConnection de appsettings.
var connectionString = builder.Configuration["DB_CONNECTION_STRING"];
if (string.IsNullOrWhiteSpace(connectionString))
{
    connectionString = builder.Configuration.GetConnectionString("PostgresConnection");
}
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "No hay cadena de conexión. Define DB_CONNECTION_STRING en .env (ver .env.example) y levanta Postgres con 'docker compose up -d'.");
}

builder.Services.AddDbContext<PostgresContext>(options =>
    options.UseNpgsql(connectionString));

// ── Repositorios ──
builder.Services.AddScoped<IUsuarioRepository, UsuarioPostgreSqlRepository>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaPostgreSqlRepository>();
builder.Services.AddScoped<IProductoRepository, ProductoPostgreSqlRepository>();
builder.Services.AddScoped<IDireccionRepository, DireccionPostgreSqlRepository>();
builder.Services.AddScoped<ICarritoRepository, CarritoPostgreSqlRepository>();
builder.Services.AddScoped<IPedidoRepository, PedidoPostgreSqlRepository>();

// ── Servicios ──
builder.Services.AddScoped<IAutenticacionService, AutenticacionService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IDireccionService, DireccionService>();
builder.Services.AddScoped<ICarritoService, CarritoService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<IResumenService, ResumenService>();

builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

// ── Autenticación JWT ──
// Debe usar la misma clave, emisor y audiencia con que AutenticacionService firma los tokens.
var jwtKey = builder.Configuration["JWT_KEY"];
if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException("JWT_KEY no está definida en .env o tiene menos de 32 caracteres.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["JWT_ISSUER"] ?? "DSW_Proyecto",
            ValidateAudience = true,
            ValidAudience = builder.Configuration["JWT_AUDIENCE"] ?? "DSW_Proyecto.Clientes",
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = ClaimTypes.NameIdentifier,
            RoleClaimType = ClaimTypes.Role
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

CrearAdministradorInicial(app);

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// El registro público siempre crea usuarios "Cliente". Si aún no hay ningún administrador
// y ADMIN_CORREO / ADMIN_CONTRASENA están en .env, se crea uno al arrancar.
static void CrearAdministradorInicial(WebApplication app)
{
    var correo = Validaciones.NormalizarCorreo(app.Configuration["ADMIN_CORREO"]);
    var contrasena = app.Configuration["ADMIN_CONTRASENA"];
    if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(contrasena))
    {
        return;
    }

    using var scope = app.Services.CreateScope();
    var usuarios = scope.ServiceProvider.GetRequiredService<IUsuarioRepository>();

    if (usuarios.ExisteAdministrador())
    {
        return;
    }

    if (usuarios.ExisteCorreo(correo))
    {
        app.Logger.LogWarning("No se creó el administrador: el correo {Correo} ya está registrado.", correo);
        return;
    }

    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>();
    var admin = new Usuario
    {
        Nombre = "Administrador",
        Apellidos = "del Sistema",
        Correo = correo,
        Telefono = "0000000000",
        Rol = "Administrador"
    };
    admin.ContrasenaHash = hasher.HashPassword(admin, contrasena);

    usuarios.Agregar(admin);
    app.Logger.LogInformation("Administrador inicial creado: {Correo}", correo);
}
