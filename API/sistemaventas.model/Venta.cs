
namespace sistemaventas.model;

public partial class Ventum
{
    public int Idventa { get; set; }

    public string? Numerodocumento { get; set; }

    public decimal? Tipopago { get; set; }

    public decimal? Total { get; set; }

    public DateTime? Fecharegistro { get; set; }

    public virtual ICollection<DetalleVentum> DetalleVenta { get; set; } = new List<DetalleVentum>();
}
