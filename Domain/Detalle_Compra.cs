namespace Domain;

public class Detalle_Compra
{
    public int IdDetalleCompra { get; set; }
    public Compra oCompra { get; set; }
    public Producto oProducto { get; set; }
    public decimal PrecioCompra { get; set; }
    public decimal PrecioVenta { get; set; }
    public int cantidad { get; set; }
    public decimal MontoTotal { get; set; }
    public string FechaRegistro { get; set; }

}
