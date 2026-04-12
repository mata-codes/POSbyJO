using sistemaventas.dal.dbcontext;
using sistemaventas.dal.repositories.contrato;
using sistemaventas.model;
namespace sistemaventas.dal.repositories;

public class VentaRepository : GenericRepository<Ventum>, IVentaRepository
{
    private readonly DbventasContext _dbcontext;
    public VentaRepository(DbventasContext dbcontext) : base(dbcontext)
    {
        _dbcontext = dbcontext;
    }
    public async Task<Ventum> Registrar(Ventum modelo)
    {
        Ventum ventaGenerada = new Ventum();
        using (var transaction = _dbcontext.Database.BeginTransaction())
        {
            try
            {
                foreach (DetalleVentum dv in modelo.DetalleVenta)
                {
                    Producto producto_encontrado = _dbcontext.Productos.Where(p => p.Idproducto == dv.Idproducto).First();
                    producto_encontrado.Stock = producto_encontrado.Stock - dv.Cantidad ?? 0;
                    _dbcontext.Productos.Update(producto_encontrado);
                }
                await _dbcontext.SaveChangesAsync();

                Numerodocumento correlativo = _dbcontext.Numerodocumentos.First();
                correlativo.Ultimonumero += 1;
                correlativo.Fecharegistro = DateTime.Now;
                _dbcontext.Numerodocumentos.Update(correlativo);
                await _dbcontext.SaveChangesAsync();

                int CantidadDigitos = 4;
                string ceros = string.Concat(Enumerable.Repeat("0", CantidadDigitos));
                string numeroVenta = ceros + correlativo.Ultimonumero.ToString();
                numeroVenta = numeroVenta.Substring(numeroVenta.Length - CantidadDigitos, CantidadDigitos);

                modelo.Numerodocumento = numeroVenta;
                await _dbcontext.AddAsync(modelo);
                await _dbcontext.SaveChangesAsync();

                ventaGenerada = modelo;
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;

            }

            return ventaGenerada;

        }
    }



}
