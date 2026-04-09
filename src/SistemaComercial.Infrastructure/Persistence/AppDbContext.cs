using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Domain.Common;
using SistemaComercial.Domain.Entities.Clientes;
using SistemaComercial.Domain.Entities.Compras;
using SistemaComercial.Domain.Entities.Configuracion;
using SistemaComercial.Domain.Entities.Inventario;
using SistemaComercial.Domain.Entities.Proveedores;
using SistemaComercial.Domain.Entities.Seguridad;

namespace SistemaComercial.Infrastructure.Persistence;

public class AppDbContext : DbContext, IAppDbContext
{
    private readonly ICurrentUserService _currentUser;

    public AppDbContext(DbContextOptions<AppDbContext> options, ICurrentUserService currentUser)
        : base(options)
    {
        _currentUser = currentUser;
    }

    // Configuracion
    public DbSet<EmpresaConfig> EmpresaConfigs => Set<EmpresaConfig>();
    public DbSet<Sucursal> Sucursales => Set<Sucursal>();
    public DbSet<Bodega> Bodegas => Set<Bodega>();
    public DbSet<ListaPrecio> ListasPrecios => Set<ListaPrecio>();

    // Seguridad
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<AuditoriaLog> AuditoriaLogs => Set<AuditoriaLog>();

    // Inventario
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Marca> Marcas => Set<Marca>();
    public DbSet<UnidadMedida> UnidadesMedida => Set<UnidadMedida>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<ProductoComponente> ProductoComponentes => Set<ProductoComponente>();
    public DbSet<InventarioStock> InventarioStocks => Set<InventarioStock>();
    public DbSet<MovimientoInventario> MovimientosInventario => Set<MovimientoInventario>();

    // Clientes
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<ClienteDireccion> ClienteDirecciones => Set<ClienteDireccion>();
    public DbSet<ClienteContacto> ClienteContactos => Set<ClienteContacto>();

    // Proveedores
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<ProveedorProducto> ProveedorProductos => Set<ProveedorProducto>();

    // Compras
    public DbSet<OrdenCompra> OrdenesCompra => Set<OrdenCompra>();
    public DbSet<OrdenCompraLinea> OrdenCompraLineas => Set<OrdenCompraLinea>();
    public DbSet<RecepcionCompra> RecepcionesCompra => Set<RecepcionCompra>();
    public DbSet<RecepcionCompraLinea> RecepcionCompraLineas => Set<RecepcionCompraLinea>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Soft delete filters ───────────────────────────────
        modelBuilder.Entity<Sucursal>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Bodega>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<ListaPrecio>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Usuario>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Rol>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<EmpresaConfig>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Categoria>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Marca>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<UnidadMedida>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Producto>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<InventarioStock>().HasQueryFilter(e => !e.IsDeleted);

        modelBuilder.Entity<Cliente>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<ClienteDireccion>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<ClienteContacto>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Proveedor>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<ProveedorProducto>().HasQueryFilter(e => !e.IsDeleted);

        // ── Soft delete Compras ───────────────────────────────────
        modelBuilder.Entity<OrdenCompra>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<OrdenCompraLinea>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<RecepcionCompra>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<RecepcionCompraLinea>().HasQueryFilter(e => !e.IsDeleted);

        // ── Relaciones Configuracion ──────────────────────────
        modelBuilder.Entity<Bodega>()
            .HasOne(b => b.Sucursal)
            .WithMany()
            .HasForeignKey(b => b.SucursalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Usuario>()
            .HasOne(u => u.Rol)
            .WithMany(r => r.Usuarios)
            .HasForeignKey(u => u.RolId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Usuario>()
            .HasOne(u => u.Sucursal)
            .WithMany(s => s.Usuarios)
            .HasForeignKey(u => u.SucursalId)
            .OnDelete(DeleteBehavior.SetNull);

        // ── Relaciones Inventario ─────────────────────────────
        modelBuilder.Entity<Categoria>()
            .HasOne(c => c.CategoriaPadre)
            .WithMany(c => c.Subcategorias)
            .HasForeignKey(c => c.CategoriaPadreId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Producto>()
            .HasOne(p => p.Categoria)
            .WithMany()
            .HasForeignKey(p => p.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Producto>()
            .HasOne(p => p.Marca)
            .WithMany()
            .HasForeignKey(p => p.MarcaId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Producto>()
            .HasOne(p => p.UnidadMedida)
            .WithMany()
            .HasForeignKey(p => p.UnidadMedidaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProductoComponente>()
            .HasOne(pc => pc.ProductoKit)
            .WithMany(p => p.Componentes)
            .HasForeignKey(pc => pc.ProductoKitId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProductoComponente>()
            .HasOne(pc => pc.Componente)
            .WithMany()
            .HasForeignKey(pc => pc.ProductoComponenteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProductoComponente>()
            .HasOne(pc => pc.UnidadMedida)
            .WithMany()
            .HasForeignKey(pc => pc.UnidadMedidaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InventarioStock>()
            .HasOne(s => s.Producto)
            .WithMany(p => p.Stocks)
            .HasForeignKey(s => s.ProductoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<InventarioStock>()
            .HasOne(s => s.Bodega)
            .WithMany()
            .HasForeignKey(s => s.BodegaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MovimientoInventario>()
            .HasOne(m => m.Producto)
            .WithMany(p => p.Movimientos)
            .HasForeignKey(m => m.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MovimientoInventario>()
            .HasOne(m => m.Bodega)
            .WithMany()
            .HasForeignKey(m => m.BodegaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MovimientoInventario>()
            .HasOne(m => m.BodegaDestino)
            .WithMany()
            .HasForeignKey(m => m.BodegaDestinoId)
            .OnDelete(DeleteBehavior.Restrict);

        // ── Índices únicos ────────────────────────────────────
        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Username).IsUnique();
        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<Sucursal>()
            .HasIndex(s => s.Codigo).IsUnique();
        modelBuilder.Entity<Bodega>()
            .HasIndex(b => b.Codigo).IsUnique();
        modelBuilder.Entity<Producto>()
            .HasIndex(p => p.SKU).IsUnique();
        modelBuilder.Entity<InventarioStock>()
            .HasIndex(s => new { s.ProductoId, s.BodegaId }).IsUnique();

        // ── Precisión decimales ───────────────────────────────
        modelBuilder.Entity<EmpresaConfig>()
            .Property(e => e.PorcentajeIVA).HasPrecision(5, 2);
        modelBuilder.Entity<EmpresaConfig>()
            .Property(e => e.MontoMaxDescuentoSinAutorizacion).HasPrecision(18, 2);
        modelBuilder.Entity<EmpresaConfig>()
            .Property(e => e.PorcentajeMaxDescuentoSinAutorizacion).HasPrecision(5, 2);

        // ── Relaciones Clientes ───────────────────────────────
        modelBuilder.Entity<Cliente>()
            .HasMany(c => c.Direcciones)
            .WithOne(d => d.Cliente)
            .HasForeignKey(d => d.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Cliente>()
            .HasMany(c => c.Contactos)
            .WithOne(ct => ct.Cliente)
            .HasForeignKey(ct => ct.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Cliente>()
            .HasOne(c => c.ListaPrecio)
            .WithMany()
            .HasForeignKey(c => c.ListaPrecioId)
            .OnDelete(DeleteBehavior.SetNull);

        // ── Relaciones Proveedores ────────────────────────────
        modelBuilder.Entity<ProveedorProducto>()
            .HasOne(pp => pp.Proveedor)
            .WithMany(p => p.ProductosProveedor)
            .HasForeignKey(pp => pp.ProveedorId)
            .OnDelete(DeleteBehavior.Cascade);

        // ── Índices Clientes ──────────────────────────────────
        modelBuilder.Entity<Cliente>()
            .HasIndex(c => c.NIT);

        // ── Precisión decimales Clientes ──────────────────────
        modelBuilder.Entity<Cliente>()
            .Property(c => c.LimiteCredito).HasPrecision(18, 2);
        modelBuilder.Entity<Cliente>()
            .Property(c => c.SaldoPendiente).HasPrecision(18, 2);
        modelBuilder.Entity<Cliente>()
            .Property(c => c.TotalComprasHistorico).HasPrecision(18, 2);

        modelBuilder.Entity<ProveedorProducto>()
            .Property(p => p.PrecioUltimo).HasPrecision(18, 4);
        modelBuilder.Entity<ProveedorProducto>()
            .Property(p => p.PrecioPromedio).HasPrecision(18, 4);


        // ── Relaciones Compras ────────────────────────────────────
        modelBuilder.Entity<OrdenCompra>()
            .HasOne(oc => oc.Proveedor)
            .WithMany()
            .HasForeignKey(oc => oc.ProveedorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrdenCompra>()
            .HasOne(oc => oc.Sucursal)
            .WithMany()
            .HasForeignKey(oc => oc.SucursalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrdenCompra>()
            .HasOne(oc => oc.BodegaDestino)
            .WithMany()
            .HasForeignKey(oc => oc.BodegaDestinoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrdenCompra>()
            .HasOne(oc => oc.AprobadoPor)
            .WithMany()
            .HasForeignKey(oc => oc.AprobadoPorId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<OrdenCompraLinea>()
            .HasOne(l => l.OrdenCompra)
            .WithMany(oc => oc.Lineas)
            .HasForeignKey(l => l.OrdenCompraId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrdenCompraLinea>()
            .HasOne(l => l.Producto)
            .WithMany()
            .HasForeignKey(l => l.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RecepcionCompra>()
            .HasOne(r => r.OrdenCompra)
            .WithMany(oc => oc.Recepciones)
            .HasForeignKey(r => r.OrdenCompraId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RecepcionCompraLinea>()
            .HasOne(rl => rl.RecepcionCompra)
            .WithMany(r => r.Lineas)
            .HasForeignKey(rl => rl.RecepcionCompraId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<RecepcionCompraLinea>()
            .HasOne(rl => rl.OrdenCompraLinea)
            .WithMany()
            .HasForeignKey(rl => rl.OrdenCompraLineaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RecepcionCompraLinea>()
            .HasOne(rl => rl.Producto)
            .WithMany()
            .HasForeignKey(rl => rl.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        // ── Índices Compras ───────────────────────────────────────
        modelBuilder.Entity<OrdenCompra>()
            .HasIndex(oc => oc.NumeroOC).IsUnique();
        modelBuilder.Entity<RecepcionCompra>()
            .HasIndex(r => r.NumeroRecepcion).IsUnique();

        // ── Precisión decimales Compras ───────────────────────────
        foreach (var p in new[]
        {
    modelBuilder.Entity<OrdenCompra>().Property(x => x.Subtotal),
    modelBuilder.Entity<OrdenCompra>().Property(x => x.TotalIVA),
    modelBuilder.Entity<OrdenCompra>().Property(x => x.Total),
    modelBuilder.Entity<OrdenCompraLinea>().Property(x => x.CantidadOrdenada),
    modelBuilder.Entity<OrdenCompraLinea>().Property(x => x.CantidadRecibida),
    modelBuilder.Entity<OrdenCompraLinea>().Property(x => x.PrecioUnitario),
    modelBuilder.Entity<OrdenCompraLinea>().Property(x => x.Subtotal),
    modelBuilder.Entity<RecepcionCompra>().Property(x => x.TotalRecepcion),
    modelBuilder.Entity<RecepcionCompraLinea>().Property(x => x.CantidadRecibida),
    modelBuilder.Entity<RecepcionCompraLinea>().Property(x => x.CantidadOrdenada),
    modelBuilder.Entity<RecepcionCompraLinea>().Property(x => x.CostoUnitario),
    modelBuilder.Entity<RecepcionCompraLinea>().Property(x => x.CostoTotal),
    modelBuilder.Entity<RecepcionCompraLinea>().Property(x => x.DiferenciaCosto),
}) p.HasPrecision(18, 4);

        // ── Seed cliente consumidor final ─────────────────────
        modelBuilder.Entity<Cliente>().HasData(new
        {
            Id = 1,
            NIT = "CF",
            EsConsumidorFinal = true,
            Nombre = "Consumidor Final",
            Tipo = SistemaComercial.Domain.Enums.TipoCliente.Individual,
            Segmento = SistemaComercial.Domain.Enums.SegmentoCliente.Regular,
            Estado = SistemaComercial.Domain.Enums.EstadoCliente.Activo,
            CreatedByUserId = 1,
            RazonSocial = (string?)null,
            Email = (string?)null,
            Telefono = (string?)null,
            Celular = (string?)null,
            TieneCredito = false,
            LimiteCredito = 0m,
            DiasCredito = 0,
            SaldoPendiente = 0m,
            ListaPrecioId = (int?)null,
            UltimaCompra = (DateTime?)null,
            TotalComprasHistorico = 0m,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = (DateTime?)null,
            UpdatedByUserId = (int?)null,
            DeletedAt = (DateTime?)null,
            DeletedByUserId = (int?)null
        });

        foreach (var prop in new[]
        {
            modelBuilder.Entity<Producto>().Property(p => p.PrecioCosto),
            modelBuilder.Entity<Producto>().Property(p => p.PrecioVenta),
            modelBuilder.Entity<Producto>().Property(p => p.PrecioMinimo),
            modelBuilder.Entity<Producto>().Property(p => p.CostoPromedio),
            modelBuilder.Entity<Producto>().Property(p => p.StockMinimo),
            modelBuilder.Entity<Producto>().Property(p => p.StockMaximo),
        }) prop.HasPrecision(18, 4);

        modelBuilder.Entity<InventarioStock>()
            .Property(s => s.Cantidad).HasPrecision(18, 4);
        modelBuilder.Entity<InventarioStock>()
            .Property(s => s.CantidadReservada).HasPrecision(18, 4);

        modelBuilder.Entity<MovimientoInventario>()
            .Property(m => m.Cantidad).HasPrecision(18, 4);
        modelBuilder.Entity<MovimientoInventario>()
            .Property(m => m.CostoUnitario).HasPrecision(18, 4);
        modelBuilder.Entity<MovimientoInventario>()
            .Property(m => m.CostoTotal).HasPrecision(18, 4);
        modelBuilder.Entity<MovimientoInventario>()
            .Property(m => m.SaldoResultante).HasPrecision(18, 4);
        modelBuilder.Entity<MovimientoInventario>()
            .Property(m => m.CostoPromedioResultante).HasPrecision(18, 4);

        modelBuilder.Entity<ProductoComponente>()
            .Property(pc => pc.Cantidad).HasPrecision(18, 4);

        // ── Seeds ─────────────────────────────────────────────
        modelBuilder.Entity<Rol>().HasData(
            new { Id = 1, Nombre = "SuperAdmin", Descripcion = "Acceso total al sistema", CreatedByUserId = 1, CreatedAt = DateTime.UtcNow, IsDeleted = false },
            new { Id = 2, Nombre = "Admin", Descripcion = "Administrador de la empresa", CreatedByUserId = 1, CreatedAt = DateTime.UtcNow, IsDeleted = false },
            new { Id = 3, Nombre = "Gerente", Descripcion = "Gerente de sucursal", CreatedByUserId = 1, CreatedAt = DateTime.UtcNow, IsDeleted = false },
            new { Id = 4, Nombre = "Cajero", Descripcion = "Operador de caja", CreatedByUserId = 1, CreatedAt = DateTime.UtcNow, IsDeleted = false },
            new { Id = 5, Nombre = "Vendedor", Descripcion = "Vendedor", CreatedByUserId = 1, CreatedAt = DateTime.UtcNow, IsDeleted = false },
            new { Id = 6, Nombre = "Bodeguero", Descripcion = "Control de inventario", CreatedByUserId = 1, CreatedAt = DateTime.UtcNow, IsDeleted = false }
        );

        modelBuilder.Entity<EmpresaConfig>().HasData(
            new
            {
                Id = 1,
                NombreEmpresa = "Mi Empresa GT",
                NIT = "1234567-8",
                Direccion = "Ciudad de Guatemala",
                Telefono = "2222-3333",
                Email = "info@miempresa.com.gt",
                PorcentajeIVA = 12m,
                Moneda = "GTQ",
                DecimalesMoneda = 2,
                CreatedByUserId = 1,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false,
                IVAIncluidoEnPrecio = false,
                PermitirInventarioNegativo = false,
                MontoMaxDescuentoSinAutorizacion = 0m,
                PorcentajeMaxDescuentoSinAutorizacion = 10m,
                DiasAlertaVencimientoProducto = 30,
                LogoUrl = (string?)null,
                RegimenFiscal = (string?)null,
                CertificadorFEL = (string?)null,
                UpdatedAt = (DateTime?)null,
                UpdatedByUserId = (int?)null,
                DeletedAt = (DateTime?)null,
                DeletedByUserId = (int?)null
            }
        );

        modelBuilder.Entity<UnidadMedida>().HasData(
            new { Id = 1, Nombre = "Unidad", Abreviatura = "UN", Activa = true, CreatedByUserId = 1, CreatedAt = DateTime.UtcNow, IsDeleted = false },
            new { Id = 2, Nombre = "Docena", Abreviatura = "DOC", Activa = true, CreatedByUserId = 1, CreatedAt = DateTime.UtcNow, IsDeleted = false },
            new { Id = 3, Nombre = "Caja", Abreviatura = "CJ", Activa = true, CreatedByUserId = 1, CreatedAt = DateTime.UtcNow, IsDeleted = false },
            new { Id = 4, Nombre = "Kilogramo", Abreviatura = "KG", Activa = true, CreatedByUserId = 1, CreatedAt = DateTime.UtcNow, IsDeleted = false },
            new { Id = 5, Nombre = "Litro", Abreviatura = "LT", Activa = true, CreatedByUserId = 1, CreatedAt = DateTime.UtcNow, IsDeleted = false },
            new { Id = 6, Nombre = "Metro", Abreviatura = "MT", Activa = true, CreatedByUserId = 1, CreatedAt = DateTime.UtcNow, IsDeleted = false }
        );
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        int userId = _currentUser.IsAuthenticated ? _currentUser.UserId : 1;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.CreatedByUserId = userId;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    entry.Entity.UpdatedByUserId = userId;
                    break;
                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.DeletedAt = DateTime.UtcNow;
                    entry.Entity.DeletedByUserId = userId;
                    break;
            }
        }
        return await base.SaveChangesAsync(ct);
    }
}