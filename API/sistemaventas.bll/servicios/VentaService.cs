using Microsoft.EntityFrameworkCore;
using AutoMapper;
using sistemaventas.dal.repositories.contrato;
using sistemaventas.dto;
using System.Globalization;
using sistemaventas.model;

namespace sistemaventas.bll;

public class VentaService : IVentaService
{

    private readonly IVentaRepository _VentaRepositorio;
    private readonly IGenericRepository<DetalleVentum> _detalleVentaRepositorio;
    private readonly IMapper _mapper;

    public VentaService(IVentaRepository ventaRepositorio,
            IGenericRepository<DetalleVentum> detalleVentaRepositorio,
            IMapper mapper)
    {
        _VentaRepositorio = ventaRepositorio;
        _detalleVentaRepositorio = detalleVentaRepositorio;
        _mapper = mapper;
    }

    public async Task<VentasDTO> Registrar(VentasDTO modelo)
    {
        try
        {
            var ventaGenerada = await _VentaRepositorio.Registrar(_mapper.Map<Ventum>(modelo));

            if (ventaGenerada == null)
            {
                throw new TaskCanceledException("No se pudo crear venta;");
            }
            return _mapper.Map<VentasDTO>(ventaGenerada);

        }
        catch
        {
            throw;
        }
    }
    public async Task<List<VentasDTO>> Historial(string BuscarPor,
            string NumeroVenta,
            string fechaInicio,
            string fechaFin)
    {
        IQueryable<Ventum> query = await _VentaRepositorio.Consultar();
        var listaResultado = new List<Ventum>();
        try
        {
            if (BuscarPor == "fecha")
            {
                DateTime fetch_inicio = DateTime.ParseExact(fechaInicio, "dd/MM/yy", new CultureInfo("es-DO"));
                DateTime fetch_fin = DateTime.ParseExact(fechaFin, "dd/MM/yy", new CultureInfo("es-DO"));

                listaResultado = await query.Where(v =>
                        v.Fecharegistro.Value.Date >= fetch_inicio.Date &&
                        v.Fecharegistro.Value.Date <= fetch_fin.Date
                        )
                    .Include(dv => dv.DetalleVenta)
                    .ThenInclude(p => p.IdproductoNavigation)
                    .ToListAsync();
            }
            else
            {

                listaResultado = await query.Where(v =>
                        v.Numerodocumento == NumeroVenta)
                    .Include(dv => dv.DetalleVenta)
                    .ThenInclude(p => p.IdproductoNavigation)
                    .ToListAsync();
            }

        }
        catch
        {
            throw;

        }
        return _mapper.Map<List<VentasDTO>>(listaResultado);
    }
    public async Task<List<ReporteDTO>> Reporte(string fechaInicio, string fechaFin)
    {

        IQueryable<DetalleVentum> query = await _detalleVentaRepositorio.Consultar();
        var listaResultado = new List<DetalleVentum>();
        try
        {

            DateTime fetch_inicio = DateTime.ParseExact(fechaInicio, "dd/MM/yy", new CultureInfo("es-DO"));
            DateTime fetch_fin = DateTime.ParseExact(fechaFin, "dd/MM/yy", new CultureInfo("es-DO"));

            listaResultado = await query
        .Include(p => p.IdproductoNavigation)
        .Include(v => v.IdventaNavigation)
        .Where(v =>
                    v.Fecharegistro.Value.Date >= fetch_inicio.Date &&
                    v.Fecharegistro.Value.Date <= fetch_fin.Date
                    )
                .ToListAsync();
        }
        catch
        {
            throw;
        }
        return _mapper.Map<List<ReporteDTO>>(listaResultado);

    }

}
