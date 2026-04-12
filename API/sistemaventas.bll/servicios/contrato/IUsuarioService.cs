using sistemaventas.dto;

namespace sistemaventas.bll;

public interface IUsuarioservice
{
    Task<List<UsuarioDTO>> Lista();
    Task<SesionDTO> ValidarCredenciales(string correo, string clave);
    Task<UsuarioDTO> Crear(UsuarioDTO modelo);
    Task<bool> Editar(UsuarioDTO modelo);
    Task<bool> Eliminar(int idUsuario);

}
