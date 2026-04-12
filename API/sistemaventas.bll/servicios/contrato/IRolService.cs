using sistemaventas.dto;

namespace sistemaventas.bll;

public interface IRolService
{
    Task<List<RolDTO>> Lista();

}
