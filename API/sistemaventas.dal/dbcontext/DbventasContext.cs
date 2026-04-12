using Microsoft.EntityFrameworkCore;
using sistemaventas.model;

namespace sistemaventas.dal.dbcontext;

public partial class DbventasContext : DbContext
{
    public DbventasContext()
    {
    }

    public DbventasContext(DbContextOptions<DbventasContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categorium> Categoria { get; set; }

    public virtual DbSet<DetalleVentum> DetalleVenta { get; set; }

    public virtual DbSet<Menu> Menus { get; set; }

    public virtual DbSet<Menurol> Menurols { get; set; }

    public virtual DbSet<Numerodocumento> Numerodocumentos { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Rol> Rols { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Ventum> Venta { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categorium>(entity =>
        {
            entity.HasKey(e => e.Idcategoria).HasName("categoria_pkey");

            entity.ToTable("categoria");

            entity.Property(e => e.Idcategoria)
                .UseIdentityAlwaysColumn()
                .HasColumnName("idcategoria");
            entity.Property(e => e.Esactivo)
                .HasColumnType("boolean")
                .HasColumnName("esactivo");
            entity.Property(e => e.Fecharegistro)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecharegistro");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<DetalleVentum>(entity =>
        {
            entity.HasKey(e => e.Iddetalleventa).HasName("detalle_venta_pkey");

            entity.ToTable("detalle_venta");

            entity.Property(e => e.Iddetalleventa)
                .UseIdentityAlwaysColumn()
                .HasColumnName("iddetalleventa");
            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.Fecharegistro)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecharegistro");
            entity.Property(e => e.Idproducto).HasColumnName("idproducto");
            entity.Property(e => e.Idventa).HasColumnName("idventa");
            entity.Property(e => e.Precio)
                .HasPrecision(10, 2)
                .HasColumnName("precio");
            entity.Property(e => e.Subtotal)
                .HasPrecision(10, 2)
                .HasColumnName("subtotal");

            entity.HasOne(d => d.IdproductoNavigation).WithMany(p => p.DetalleVenta)
                .HasForeignKey(d => d.Idproducto)
                .HasConstraintName("detalle_venta_idproducto_fkey");

            entity.HasOne(d => d.IdventaNavigation).WithMany(p => p.DetalleVenta)
                .HasForeignKey(d => d.Idventa)
                .HasConstraintName("detalle_venta_idventa_fkey");
        });

        modelBuilder.Entity<Menu>(entity =>
        {
            entity.HasKey(e => e.Idmenu).HasName("menu_pkey");

            entity.ToTable("menu");

            entity.Property(e => e.Idmenu)
                .UseIdentityAlwaysColumn()
                .HasColumnName("idmenu");
            entity.Property(e => e.Icono)
                .HasMaxLength(50)
                .HasColumnName("icono");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
            entity.Property(e => e.Url)
                .HasMaxLength(50)
                .HasColumnName("url");
        });

        modelBuilder.Entity<Menurol>(entity =>
        {
            entity.HasKey(e => e.Idmenurol).HasName("menurol_pkey");

            entity.ToTable("menurol");

            entity.Property(e => e.Idmenurol)
                .UseIdentityAlwaysColumn()
                .HasColumnName("idmenurol");
            entity.Property(e => e.Icono)
                .HasMaxLength(50)
                .HasColumnName("icono");
            entity.Property(e => e.Idmenu).HasColumnName("idmenu");
            entity.Property(e => e.Idrol).HasColumnName("idrol");
            entity.Property(e => e.Url)
                .HasMaxLength(50)
                .HasColumnName("url");

            entity.HasOne(d => d.IdmenuNavigation).WithMany(p => p.Menurols)
                .HasForeignKey(d => d.Idmenu)
                .HasConstraintName("menurol_idmenu_fkey");

            entity.HasOne(d => d.IdrolNavigation).WithMany(p => p.Menurols)
                .HasForeignKey(d => d.Idrol)
                .HasConstraintName("menurol_idrol_fkey");
        });

        modelBuilder.Entity<Numerodocumento>(entity =>
        {
            entity.HasKey(e => e.Idnumerodocumento).HasName("numerodocumento_pkey");

            entity.ToTable("numerodocumento");

            entity.Property(e => e.Idnumerodocumento)
                .UseIdentityAlwaysColumn()
                .HasColumnName("idnumerodocumento");
            entity.Property(e => e.Fecharegistro)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecharegistro");
            entity.Property(e => e.Ultimonumero).HasColumnName("ultimonumero");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.Idproducto).HasName("producto_pkey");

            entity.ToTable("producto");

            entity.Property(e => e.Idproducto)
                .UseIdentityAlwaysColumn()
                .HasColumnName("idproducto");
            entity.Property(e => e.Codigo)
                .HasMaxLength(50)
                .HasColumnName("codigo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .HasColumnName("descripcion");
            entity.Property(e => e.Esactivo)
                .HasColumnType("boolean")
                .HasColumnName("esactivo");
            entity.Property(e => e.Fecharegistro)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecharegistro");
            entity.Property(e => e.Idcategoria).HasColumnName("idcategoria");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
            entity.Property(e => e.Preciocompra)
                .HasPrecision(10, 2)
                .HasDefaultValue(0m)
                .HasColumnName("preciocompra");
            entity.Property(e => e.Precioventa)
                .HasPrecision(10, 2)
                .HasDefaultValue(0m)
                .HasColumnName("precioventa");
            entity.Property(e => e.Stock).HasColumnName("stock");

            entity.HasOne(d => d.IdcategoriaNavigation).WithMany(p => p.Productos)
                .HasForeignKey(d => d.Idcategoria)
                .HasConstraintName("producto_idcategoria_fkey");
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.Idrol).HasName("rol_pkey");

            entity.ToTable("rol");

            entity.Property(e => e.Idrol)
                .UseIdentityAlwaysColumn()
                .HasColumnName("idrol");
            entity.Property(e => e.Fecharegistro)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecharegistro");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Idusuario).HasName("usuario_pkey");

            entity.ToTable("usuario");

            entity.Property(e => e.Idusuario)
                .UseIdentityAlwaysColumn()
                .HasColumnName("idusuario");
            entity.Property(e => e.Clave)
                .HasMaxLength(50)
                .HasColumnName("clave");
            entity.Property(e => e.Correo)
                .HasMaxLength(50)
                .HasColumnName("correo");
            entity.Property(e => e.Esactivo)
                .HasColumnType("boolean")
                .HasColumnName("esactivo");
            entity.Property(e => e.Fecharegistro)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecharegistro");
            entity.Property(e => e.Idrol).HasColumnName("idrol");
            entity.Property(e => e.Nombrecompleto)
                .HasMaxLength(50)
                .HasColumnName("nombrecompleto");

            entity.HasOne(d => d.IdrolNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.Idrol)
                .HasConstraintName("usuario_idrol_fkey");
        });

        modelBuilder.Entity<Ventum>(entity =>
        {
            entity.HasKey(e => e.Idventa).HasName("venta_pkey");

            entity.ToTable("venta");

            entity.Property(e => e.Idventa)
                .UseIdentityAlwaysColumn()
                .HasColumnName("idventa");
            entity.Property(e => e.Fecharegistro)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecharegistro");
            entity.Property(e => e.Numerodocumento)
                .HasMaxLength(50)
                .HasColumnName("numerodocumento");
            entity.Property(e => e.Tipopago)
                .HasPrecision(10, 2)
                .HasColumnName("tipopago");
            entity.Property(e => e.Total)
                .HasPrecision(10, 2)
                .HasColumnName("total");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
