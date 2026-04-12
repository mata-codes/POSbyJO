using AutoMapper;
using sistemaventas.dal.repositories.contrato;
using sistemaventas.dto;
using sistemaventas.model;
namespace sistemaventas.bll.servicios;

public class RolService : IRolService
{
    private readonly IGenericRepository<Rol> _rolRepositorio;
    private readonly IMapper _mapper;

    public RolService(IGenericRepository<Rol> RolRepositorio, IMapper mapper)
    {
        _rolRepositorio = RolRepositorio;
        _mapper = mapper;
    }
    public async Task<List<RolDTO>> Lista()
    {
        try
        {
            var listaRoles = await _rolRepositorio.Consultar();
            return _mapper.Map<List<RolDTO>>(listaRoles.ToList());

        }
        catch
        {
            throw;
        }
    }
}
