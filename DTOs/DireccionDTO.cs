namespace DSW_Proyecto.DTOs;

public class DireccionDTO
{
    public int Id { get; set; }
    public string Calle { get; set; } = "";
    public string Numero { get; set; } = "";
    public string Colonia { get; set; } = "";
    public string Ciudad { get; set; } = "";
    public string Estado { get; set; } = "";
    public string CodigoPostal { get; set; } = "";
    public string? Referencias { get; set; }
    public bool EsPredeterminada { get; set; }
}
