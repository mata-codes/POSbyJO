using AutoMapper;
using sistemaventas.dal.repositories.contrato;
using sistemaventas.dto;
using sistemaventas.model;
namespace sistemaventas.bll;

public class MenuService : IMenuService
{

    private readonly IGenericRepository<Usuario> _usuarioRepositorio;
    private readonly IGenericRepository<Menurol> _menuRolRepositorio;
    private readonly IGenericRepository<Menu> _menuRepositorio;
    private readonly IMapper _mapper;

    public MenuService(IGenericRepository<Usuario> usuarioRepositorio,
                       IGenericRepository<Menurol> menuRolRepositorio,
               IGenericRepository<Menu> menuRepositorio,
               IMapper maper
            )
    {
        _usuarioRepositorio = usuarioRepositorio;
        _menuRolRepositorio = menuRolRepositorio;
        _menuRepositorio = menuRepositorio;
        _mapper = maper;
    }

    public async Task<List<MenuDTO>> listaMenus(int idUsuario)
    {
        IQueryable<Usuario> tbUsuario = await _usuarioRepositorio.Consultar(u => u.Idusuario == idUsuario);
        IQueryable<Menurol> tbMenuRol = await _menuRolRepositorio.Consultar();
        IQueryable<Menu> tbMenu = await _menuRepositorio.Consultar();
        try
        {

            IQueryable<Menu> tbResultado = (from u in tbUsuario
                                            join mr in tbMenuRol on u.Idrol equals mr.Idrol
                                            join m in tbMenu on mr.Idmenu equals m.Idmenu
                                            select m).AsQueryable();

            var listaResultado = tbResultado.ToList();
            return _mapper.Map<List<MenuDTO>>(listaResultado);
        }
        catch
        {
            throw;
        }

    }

}
