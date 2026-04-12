using sistemaventas.model;
namespace sistemaventas.dal.repositories.contrato;

public interface IVentaRepository : IGenericRepository<Ventum>
{
    Task<Ventum> Registrar(Ventum Modelo);


}
