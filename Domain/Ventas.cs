namespace Domain;

public class Ventas
{
    public int IdVentas { get; set; }
    public Usuario oUsuario { get; set; }
    public string TipoDocumento { get; set; }
    public string NumeroDocumento { get; set; }
    public string DocumentoCliente { get; set; }
    public string NombreCliente { get; set; }
    public List<Detalle_venta> oVenta { get; set; }
    public decimal MontoPago { get; set; }
    public decimal MontoCambio { get; set; }
    public decimal MontoTotal { get; set; }
    public string FechaRegistro { get; set; }

}
