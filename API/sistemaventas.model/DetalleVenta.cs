namespace sistemaventas.model;

public partial class DetalleVentum
{
    public int Iddetalleventa { get; set; }

    public int? Idventa { get; set; }

    public int? Idproducto { get; set; }

    public decimal? Precio { get; set; }

    public int? Cantidad { get; set; }

    public decimal? Subtotal { get; set; }

    public DateTime? Fecharegistro { get; set; }

    public virtual Producto? IdproductoNavigation { get; set; }

    public virtual Ventum? IdventaNavigation { get; set; }
}
