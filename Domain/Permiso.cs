namespace Domain;

public class Permiso
{
    public int IdPermiso { get; set; }
    public Rol oRol { get; set; }
    public string NombreMenu { get; set; }
    public string FechaRegistro { get; set; }

}
