namespace Domain;

public class Compra
{
    public int IdCompra { get; set; }
    public Usuario oUsuario { get; set; }
    public Proveedor oProveedor { get; set; }
    public List<Detalle_Compra> oDetalleCompra { get; set; }
    public string TipoDocumento { get; set; }
    public string NumeroDocumento { get; set; }
    public decimal MontoTotal { get; set; }
    public string FechaRegistro { get; set; }

}
