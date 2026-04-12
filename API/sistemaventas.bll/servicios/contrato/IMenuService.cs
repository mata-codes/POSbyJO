using sistemaventas.dto;

namespace sistemaventas.bll;

public interface IMenuService
{
    Task<List<MenuDTO>> listaMenus(int idUsuario);
}
