namespace Domain;

public class Detalle_venta
{
    public int IdDetalle_venta { get; set; }
    public Producto oProducto { get; set; }
    public decimal PrecioVenta { get; set; }
    public int cantidad { get; set; }
    public decimal Subtotal { get; set; }
    public string FechaRegistro { get; set; }
}
