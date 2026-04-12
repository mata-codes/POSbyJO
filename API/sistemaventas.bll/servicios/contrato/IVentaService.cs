using sistemaventas.dto;

namespace sistemaventas.bll;

public interface IVentaService
{
    Task<VentasDTO> Registrar(VentasDTO modelo);
    Task<List<VentasDTO>> Historial(string BuscarPor, string NumeroVenta, string fechaInicio, string FechaFin);
    Task<List<ReporteDTO>> Reporte(string fechaInicio, string FechaFin);

}
