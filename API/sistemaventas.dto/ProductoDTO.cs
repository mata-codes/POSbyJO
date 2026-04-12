namespace sistemaventas.dto;

public class ProductoDTO
{
    public int Idproducto { get; set; }

    public string? Codigo { get; set; }

    public string? Nombre { get; set; }

    public string? Descripcion { get; set; }

    public int? Idcategoria { get; set; }

    public string? DescripcionCategoria { get; set; }
    public int Stock { get; set; }

    public string? Preciocompra { get; set; }

    public decimal? Precioventa { get; set; }

    public int? Esactivo { get; set; }


}
