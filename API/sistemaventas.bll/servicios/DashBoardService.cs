using System.Globalization;
using AutoMapper;
using sistemaventas.dal.repositories.contrato;
using sistemaventas.dto;
using sistemaventas.model;
namespace sistemaventas.bll;

public class DashBoardService : IDashBoardService
{
    private readonly IVentaRepository _VentaRepositorio;
    private readonly IGenericRepository<Producto> _productoRepositorio;
    private readonly IMapper _mapper;

    public DashBoardService(IVentaRepository ventaRepositorio,
            IGenericRepository<Producto> productoRepositorio,
            IMapper mapper)
    {
        _VentaRepositorio = ventaRepositorio;
        _productoRepositorio = productoRepositorio;
        _mapper = mapper;
    }
    private IQueryable<Ventum> retornarVentas(IQueryable<Ventum> tablaVenta, int cantidadDias)
    {
        DateTime? ultimaFecha = tablaVenta.OrderByDescending(v => v.Fecharegistro).Select(v => v.Fecharegistro).First();
        ultimaFecha = ultimaFecha.Value.AddDays(cantidadDias);

        return tablaVenta.Where(v => v.Fecharegistro.Value.Date >= ultimaFecha.Value.Date);
    }
    private async Task<int> TotalVentasUltimaSemana()
    {

        int totalVentas = 0;
        IQueryable<Ventum> _ventaQuery = await _VentaRepositorio.Consultar();

        if (_ventaQuery.Count() > 0)
        {
            var tablaVenta = retornarVentas(_ventaQuery, -7);
            totalVentas = tablaVenta.Count();

        }
        return totalVentas;

    }

    private async Task<string> TotalIngresosUltimaSemana()
    {

        decimal? resultado = 0;
        IQueryable<Ventum> _ventaQuery = await _VentaRepositorio.Consultar();

        if (_ventaQuery.Count() > 0)
        {
            var tablaVenta = retornarVentas(_ventaQuery, -7);
            resultado = tablaVenta.Select(v => v.Total).Sum(v => v.Value);
        }
        return Convert.ToString(resultado, new CultureInfo("es-DO"));
    }
    private async Task<int> totalProductos()
    {
        int totalProd = 0;
        IQueryable<Producto> Productos = await _productoRepositorio.Consultar();
        totalProd = Productos.Count();
        return totalProd;
    }
    private async Task<Dictionary<string, int>> ventasUltimaSemana()
    {
        var resultado = new Dictionary<string, int>();
        IQueryable<Ventum> ventaQuery = await _VentaRepositorio.Consultar();

        if (ventaQuery.Count() > 0)
        {
            var tablaVenta = retornarVentas(ventaQuery, -7)
                .GroupBy(v => v.Fecharegistro.Value.Date)
        .OrderBy(g => g.Key)
        .Select(dv => new { fecha = dv.Key.ToString("dd/MM/yyyy"), total = dv.Count() })
        .ToDictionary(keySelector: r => r.fecha, elementSelector: r => r.total);
            resultado = tablaVenta;
        }
        return resultado;
    }

    public async Task<DashBoardDTO> Resumen()
    {
        var vmDashBoard = new DashBoardDTO();
        try
        {
            vmDashBoard.TotalVentas = await TotalVentasUltimaSemana();
            vmDashBoard.TotalIngresos = await TotalIngresosUltimaSemana();
            vmDashBoard.TotalProductos = await totalProductos();

            List<VentasSemanaDTO> listaVentaSemana = new List<VentasSemanaDTO>();

            foreach (KeyValuePair<string, int> item in await ventasUltimaSemana())
            {
                listaVentaSemana.Add(new VentasSemanaDTO()
                {
                    Fecha = item.Key,
                    Total = item.Value
                });
            }
            vmDashBoard.VentasUltimaSemana = listaVentaSemana;

        }
        catch
        {
            throw;
        }

        return vmDashBoard;
    }

}
