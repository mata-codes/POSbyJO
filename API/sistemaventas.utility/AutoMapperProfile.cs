using AutoMapper;
using sistemaventas.dto;
using sistemaventas.model;
namespace sistemaventas.utility;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        #region Rol
        CreateMap<Rol, RolDTO>().ReverseMap();
        #endregion Rol

        #region Menu
        CreateMap<Menu, MenuDTO>().ReverseMap();
        #endregion Menu

        #region Usuario
        CreateMap<Usuario, UsuarioDTO>()
        .ForMember(
                destino => destino.RolDescripcion,
                opt => opt.MapFrom(
                    origen => origen.IdrolNavigation.Nombre
                    )
                )
        .ForMember(
                destino => destino.Esactivo,
                opt => opt.MapFrom(
                    origen => origen.Esactivo == true ? 1 : 0
                    )
                );
        CreateMap<Usuario, SesionDTO>()
        .ForMember(
                destino => destino.RolDescripcion,
                opt => opt.MapFrom(
                    origen => origen.IdrolNavigation.Nombre
                    )
                );
        CreateMap<UsuarioDTO, Usuario>()
            .ForMember(
                    destino => destino.IdrolNavigation,
                    opt => opt.Ignore()
                )
             .ForMember(
                    destino => destino.Esactivo,
                    opt => opt.MapFrom(
                        origen => origen.Esactivo == 1 ? true : false
                        )
            );
        #endregion Usuario

        #region Categoria
        CreateMap<Categorium, CategoriaDTO>().ReverseMap();
        #endregion Categoria

        #region Producto
        CreateMap<Producto, ProductoDTO>()
        .ForMember(
                destino => destino.DescripcionCategoria,
                opt => opt.MapFrom(
                    origen => origen.IdcategoriaNavigation.Nombre
                    )
              )
        .ForMember(
                destino => destino.Preciocompra,
                opt => opt.MapFrom(
                    origen => Convert.ToString(origen.Preciocompra.Value)
                    )
                )
    .ForMember(
                destino => destino.Precioventa,
                opt => opt.MapFrom(
                    origen => Convert.ToString(origen.Precioventa.Value)
                    )
                )

        .ForMember(
                destino => destino.Esactivo,
                opt => opt.MapFrom(
                    origen => origen.Esactivo == true ? 1 : 0
                    )
                );

        CreateMap<ProductoDTO, Producto>()
            .ForMember(
                destino => destino.IdcategoriaNavigation,
                opt => opt.Ignore()
              )
            .ForMember(
                destino => destino.Preciocompra,
                opt => opt.MapFrom(
                    origen => Convert.ToDecimal(origen.Preciocompra))
                )

        .ForMember(
                destino => destino.Precioventa,
                opt => opt.MapFrom(
                    origen => Convert.ToDecimal(origen.Precioventa)
                    )
        )
        .ForMember(
                destino => destino.Esactivo,
                opt => opt.MapFrom(
                    origen => origen.Esactivo == 1 ? true : false
                    )
                );
        #endregion Producto

        #region Ventas
        CreateMap<Ventum, VentasDTO>()
    .ForMember(
                destino => destino.TotalTexto,
                opt => opt.MapFrom(
                    origen => (origen.Total ?? 0).ToString()
                    )
                )
    .ForMember(
                destino => destino.Fecharegistro,
                opt => opt.MapFrom(
                    origen => origen.Fecharegistro.Value.ToString("dd/MM/YYYY")
                    )
                );
        CreateMap<VentasDTO, Ventum>()
        .ForMember(
                    destino => destino.Total,
                    opt => opt.MapFrom(
                        origen => Convert.ToDecimal(origen.TotalTexto)
                        )
                    );
        #endregion Ventas


        #region DetalleVenta
        CreateMap<DetalleVentum, DetalleVentasDTO>()
        .ForMember(
                destino => destino.DescripcionProducto,
                opt => opt.MapFrom(
                    origen => origen.IdproductoNavigation.Nombre
                    )
                )
        .ForMember(
                destino => destino.Preciotexto,
                opt => opt.MapFrom(
                    origen => Convert.ToString(origen.Precio.Value)
                    )
                )
            .ForMember(
                destino => destino.Subtotaltexto,
                opt => opt.MapFrom(
                    origen => Convert.ToString(origen.Subtotal.Value)
                    )
                );
        CreateMap<DetalleVentasDTO, DetalleVentum>()
            .ForMember(
                    destino => destino.Precio,
                    opt => opt.MapFrom(
                        origen => Convert.ToDecimal(origen.Preciotexto))
                    )
            .ForMember(
                    destino => destino.Subtotal,
                    opt => opt.MapFrom(
                        origen => Convert.ToDecimal(origen.Subtotaltexto))
                    );
        #endregion DetalleVenta

        #region Reporte
        CreateMap<DetalleVentum, ReporteDTO>()
        .ForMember(
                destino => destino.FechaRegistro,
                opt => opt.MapFrom(
                    origen => origen.IdventaNavigation.Fecharegistro.Value.ToString("dd/MM/YYYY")
                    )
                )
        .ForMember(
                destino => destino.NumeroDocumento,
                opt => opt.MapFrom(
                    origen => origen.IdventaNavigation.Numerodocumento
                    )
                )
        .ForMember(
                destino => destino.TipoPago,
                opt => opt.MapFrom(
                    origen => origen.IdventaNavigation.Tipopago
                    )
                )
        .ForMember(
                destino => destino.TotalVenta,
                opt => opt.MapFrom(
                    origen => Convert.ToString(origen.IdventaNavigation.Total.Value)
                    )
                )
        .ForMember(
                destino => destino.Producto,
                opt => opt.MapFrom(
                    origen => origen.IdproductoNavigation.Nombre
                    )
                )
        .ForMember(
                destino => destino.Precio,
                opt => opt.MapFrom(
                    origen => Convert.ToString(origen.Precio.Value)
                    )
                )
        .ForMember(
                destino => destino.Total,
                opt => opt.MapFrom(
                    origen => Convert.ToString(origen.Subtotal.Value)
                    )
                );
        #endregion Reporte
    }
}
