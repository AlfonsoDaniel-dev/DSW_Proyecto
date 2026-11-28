using System.Net.Mail;
using System.Text.RegularExpressions;

namespace DSW_Proyecto.services;

public static class Validaciones
{
    public static void Requerido(string? valor, string campo)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new ArgumentException($"El campo {campo} es obligatorio.");
        }
    }

    public static void Longitud(string? valor, string campo, int maximo)
    {
        if (valor != null && valor.Trim().Length > maximo)
        {
            throw new ArgumentException($"El campo {campo} no puede tener más de {maximo} caracteres.");
        }
    }

    public static string NormalizarCorreo(string? correo)
    {
        return (correo ?? "").Trim().ToLowerInvariant();
    }

    public static void Correo(string correo)
    {
        Requerido(correo, "correo");
        Longitud(correo, "correo", 150);

        if (!MailAddress.TryCreate(correo, out var direccion) || direccion.Address != correo || !correo.Contains('.'))
        {
            throw new ArgumentException("El correo no tiene un formato válido.");
        }
    }

    public static void Telefono(string? telefono)
    {
        Requerido(telefono, "teléfono");

        if (!Regex.IsMatch(telefono!.Trim(), @"^\+?[0-9]{10,15}$"))
        {
            throw new ArgumentException("El teléfono debe tener entre 10 y 15 dígitos.");
        }
    }

    public static bool EsUrlValida(string? url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}
