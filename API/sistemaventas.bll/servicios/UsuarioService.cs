using Microsoft.EntityFrameworkCore;
using AutoMapper;
using sistemaventas.dal.repositories.contrato;
using sistemaventas.model;
using sistemaventas.dto;

namespace sistemaventas.bll;

public class UsuarioService : IUsuarioservice
{
    private readonly IGenericRepository<Usuario> _usuarioRepositorio;
    private readonly IMapper _mapper;

    public UsuarioService(IGenericRepository<Usuario> UsuarioRepositorio, IMapper mapper)
    {
        _usuarioRepositorio = UsuarioRepositorio;
        _mapper = mapper;
    }

    public async Task<List<UsuarioDTO>> Lista()
    {
        try
        {
            var queryUsuario = await _usuarioRepositorio.Consultar();
            var listUsuario = queryUsuario.Include(rol => rol.IdrolNavigation).ToListAsync();
            return _mapper.Map<List<UsuarioDTO>>(listUsuario);
        }
        catch
        {
            throw;
        }
    }
    public async Task<SesionDTO> ValidarCredenciales(string correo, string clave)
    {
        try
        {
            var queryUsuario = await _usuarioRepositorio.Consultar(u => u.Correo == correo && u.Clave == clave);

            if (queryUsuario == null)
            {
                throw new TaskCanceledException("Usuario no encontrado");
            }

            Usuario devolverUsuario = queryUsuario.Include(rol => rol.IdrolNavigation).First();
            return _mapper.Map<SesionDTO>(devolverUsuario);


        }
        catch
        {
            throw;
        }
    }
    public async Task<UsuarioDTO> Crear(UsuarioDTO modelo)
    {
        try
        {
            var usuarioCreado = await _usuarioRepositorio.Crear(_mapper.Map<Usuario>(modelo));

            if (usuarioCreado.Idusuario == 0)
            {
                throw new TaskCanceledException("No se pudo crear");
            }
            var query = await _usuarioRepositorio.Consultar(u => u.Idusuario == usuarioCreado.Idusuario);
            usuarioCreado = query.Include(rol => rol.IdrolNavigation).First();
            return _mapper.Map<UsuarioDTO>(usuarioCreado);
        }
        catch
        {
            throw;
        }
    }
    public async Task<bool> Editar(UsuarioDTO modelo)
    {
        try
        {
            var usuarioModelo = _mapper.Map<Usuario>(modelo);
            var usuarioEncontrado = await _usuarioRepositorio.Obtener(u => u.Idusuario == usuarioModelo.Idusuario);

            if (usuarioEncontrado == null)
            {
                throw new TaskCanceledException("El usuario no existe");
            }
            usuarioEncontrado.Nombrecompleto = usuarioModelo.Nombrecompleto;
            usuarioEncontrado.Correo = usuarioModelo.Correo;
            usuarioEncontrado.Idrol = usuarioModelo.Idrol;
            usuarioEncontrado.Clave = usuarioModelo.Clave;
            usuarioEncontrado.Esactivo = usuarioModelo.Esactivo;

            bool respuesta = await _usuarioRepositorio.Editar(usuarioEncontrado);

            if (!respuesta)
            {
                throw new TaskCanceledException("No se pudo editar");
            }
            return respuesta;
        }
        catch
        {
            throw;
        }
    }
    public async Task<bool> Eliminar(int idUsuario)
    {
        try
        {
            var usuarioEncontrado = await _usuarioRepositorio.Obtener(u => u.Idusuario == idUsuario);

            if (usuarioEncontrado == null)
            {
                throw new TaskCanceledException("El usuario ha sido encontrado");
            }
            bool respuesta = await _usuarioRepositorio.Eliminar(usuarioEncontrado);
            if (!respuesta)
            {
                throw new TaskCanceledException("No se pudo eliminar");
            }
            return respuesta;
        }
        catch
        {
            throw;
        }
    }
}
