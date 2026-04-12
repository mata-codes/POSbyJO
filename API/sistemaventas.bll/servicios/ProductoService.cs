using AutoMapper;
using sistemaventas.dal.repositories.contrato;
using sistemaventas.dto;
using sistemaventas.model;
namespace sistemaventas.bll;

public class ProductoService : IProductoService
{

    private readonly IGenericRepository<Producto> _productoRepositorio;
    private readonly IMapper _mapper;

    public ProductoService(IGenericRepository<Producto> ProductoRepositorio, IMapper mapper)
    {
        _productoRepositorio = ProductoRepositorio;
        _mapper = mapper;
    }

    public async Task<List<ProductoDTO>> Lista()
    {
        try
        {
            var queryProducto = await _productoRepositorio.Consultar();
            var ListaProductos = queryProducto.Select(cat => cat.IdcategoriaNavigation).ToList();
            return _mapper.Map<List<ProductoDTO>>(ListaProductos);
        }
        catch
        {
            throw;
        }
    }
    public async Task<ProductoDTO> Crear(ProductoDTO modelo)
    {
        try
        {
            var productoCreado = await _productoRepositorio.Crear(_mapper.Map<Producto>(modelo));

            if (productoCreado.Idproducto == 0)
            {
                throw new TaskCanceledException("No se pudo Crear");
            }
            return _mapper.Map<ProductoDTO>(productoCreado);
        }
        catch
        {
            throw;
        }
    }
    public async Task<bool> Editar(ProductoDTO modelo)
    {
        try
        {
            var productoModelo = _mapper.Map<Producto>(modelo);
            var productoEncontrado = await _productoRepositorio.Obtener(u => u.Idproducto == productoModelo.Idproducto);

            if (productoEncontrado == null)
            {
                throw new TaskCanceledException("El producto no existe");
            }
            productoEncontrado.Nombre = productoModelo.Nombre;
            productoEncontrado.Idcategoria = productoModelo.Idcategoria;
            productoEncontrado.Stock = productoModelo.Stock;
            productoEncontrado.Preciocompra = productoModelo.Preciocompra;
            productoEncontrado.Precioventa = productoModelo.Precioventa;
            productoEncontrado.Esactivo = productoModelo.Esactivo;

            bool respuesta = await _productoRepositorio.Editar(productoEncontrado);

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
    public async Task<bool> Eliminar(int idProducto)
    {
        try
        {
            var productoEncontrado = await _productoRepositorio.Obtener(u => u.Idproducto == idProducto);

            if (productoEncontrado == null)
            {
                throw new TaskCanceledException("El producto ha sido encontrado");
            }
            bool respuesta = await _productoRepositorio.Eliminar(productoEncontrado);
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



