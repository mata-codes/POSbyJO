using AutoMapper;
using sistemaventas.dal.repositories.contrato;
using sistemaventas.dto;
using sistemaventas.model;

namespace sistemaventas.bll;

public class CategoriaService : ICategoriaService
{
    private readonly IGenericRepository<Categorium> _CategoriaRepositorio;
    private readonly IMapper _mapper;

    public CategoriaService(IGenericRepository<Categorium> CategoriaRepositorio, IMapper mapper)
    {
        _CategoriaRepositorio = CategoriaRepositorio;
        _mapper = mapper;
    }
    public async Task<List<CategoriaDTO>> Lista()
    {
        try
        {
            var listaCategorias = await _CategoriaRepositorio.Consultar();
            return _mapper.Map<List<CategoriaDTO>>(listaCategorias.ToList());

        }
        catch
        {
            throw;
        }
    }

}
