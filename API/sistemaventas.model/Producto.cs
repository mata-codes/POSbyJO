using System.Collections;

namespace sistemaventas.model;

public partial class Producto
{
    public int Idproducto { get; set; }

    public string? Codigo { get; set; }

    public string? Nombre { get; set; }

    public string? Descripcion { get; set; }

    public int? Idcategoria { get; set; }

    public int Stock { get; set; }

    public decimal? Preciocompra { get; set; }

    public decimal? Precioventa { get; set; }

    public bool Esactivo { get; set; }

    public DateTime? Fecharegistro { get; set; }

    public virtual ICollection<DetalleVentum> DetalleVenta { get; set; } = new List<DetalleVentum>();

    public virtual Categorium? IdcategoriaNavigation { get; set; }
}
