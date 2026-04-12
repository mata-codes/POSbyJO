using sistemaventas.dto;
namespace sistemaventas.bll;

public interface IDashBoardService
{
    Task<DashBoardDTO> Resumen();


}
