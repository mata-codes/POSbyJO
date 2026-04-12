using sistemaventas.dal.repositories.contrato;
using sistemaventas.dal.dbcontext;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
namespace sistemaventas.dal.repositories;

public class GenericRepository<TModelo> :
IGenericRepository<TModelo>
    where TModelo : class
{
    private readonly DbventasContext _dbcontext;
    public GenericRepository(DbventasContext dbcontext)
    {
        _dbcontext = dbcontext;
    }

    public async Task<TModelo> Obtener(Expression<Func<TModelo, bool>> filtro)
    {
        try
        {
            IQueryable<TModelo> query = _dbcontext.Set<TModelo>();

            if (filtro != null)
            {
                query = query.Where(filtro);
            }

            TModelo? modelo = await query.FirstOrDefaultAsync();
            return modelo;
        }

        catch
        {

            throw;
        }

    }
    public async Task<TModelo> Crear(TModelo modelo)
    {
        try
        {
            _dbcontext.Set<TModelo>().Add(modelo);
            await _dbcontext.SaveChangesAsync();
            return modelo;
        }
        catch
        {
            throw;
        }
    }

    public async Task<bool> Editar(TModelo modelo)
    {
        try
        {
            _dbcontext.Set<TModelo>().Update(modelo);
            await _dbcontext.SaveChangesAsync();
            return true;
        }
        catch
        {
            throw;
        }
    }
    public async Task<bool> Eliminar(TModelo modelo)
    {
        try
        {
            _dbcontext.Set<TModelo>().Remove(modelo);
            await _dbcontext.SaveChangesAsync();
            return true;
        }
        catch
        {
            throw;
        }
    }
    public async Task<IQueryable<TModelo>> Consultar(Expression<Func<TModelo, bool>>? filtro = null)
    {
        try
        {
            IQueryable<TModelo> queryModelo = filtro == null ? _dbcontext.Set<TModelo>() : _dbcontext.Set<TModelo>().Where(filtro);
            return queryModelo;

        }
        catch
        {
            throw;
        }
    }


}
