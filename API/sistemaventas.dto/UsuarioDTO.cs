
namespace sistemaventas.dto;

public class UsuarioDTO
{
    public int Idusuario { get; set; }

    public string? Nombrecompleto { get; set; }

    public string? Correo { get; set; }

    public string? RolDescripcion { get; set; }

    public string? Clave { get; set; }

    public int? Idrol { get; set; }

    public int? Esactivo { get; set; }
}
