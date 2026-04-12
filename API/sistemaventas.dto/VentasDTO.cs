namespace sistemaventas.dto;

public class VentasDTO
{

    public int Idventa { get; set; }

    public string? Numerodocumento { get; set; }

    public string? Tipopago { get; set; }

    public string? TotalTexto { get; set; }

    public string? Fecharegistro { get; set; }


    public virtual ICollection<DetalleVentasDTO>? DetalleVenta { get; set; }
}
