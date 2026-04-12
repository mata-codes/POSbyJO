using sistemaventas.dto;
namespace sistemaventas.bll;

public interface ICategoriaService
{

    Task<List<CategoriaDTO>> Lista();
}
