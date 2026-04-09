using Microsoft.EntityFrameworkCore;
using SistemaComercial.Domain.Entities.Clientes;
using SistemaComercial.Domain.Entities.Compras;
using SistemaComercial.Domain.Entities.Configuracion;
using SistemaComercial.Domain.Entities.Inventario;
using SistemaComercial.Domain.Entities.Proveedores;
using SistemaComercial.Domain.Entities.Seguridad;

namespace SistemaComercial.Application.Common.Interfaces;

public interface IAppDbContext
{
    // Configuracion
    DbSet<EmpresaConfig> EmpresaConfigs { get; }
    DbSet<Sucursal> Sucursales { get; }
    DbSet<Bodega> Bodegas { get; }
    DbSet<ListaPrecio> ListasPrecios { get; }

    // Seguridad
    DbSet<Usuario> Usuarios { get; }
    DbSet<Rol> Roles { get; }
    DbSet<AuditoriaLog> AuditoriaLogs { get; }

    // Inventario
    DbSet<Categoria> Categorias { get; }
    DbSet<Marca> Marcas { get; }
    DbSet<UnidadMedida> UnidadesMedida { get; }
    DbSet<Producto> Productos { get; }
    DbSet<ProductoComponente> ProductoComponentes { get; }
    DbSet<InventarioStock> InventarioStocks { get; }
    DbSet<MovimientoInventario> MovimientosInventario { get; }

    // Clientes
    DbSet<Cliente> Clientes { get; }
    DbSet<ClienteDireccion> ClienteDirecciones { get; }
    DbSet<ClienteContacto> ClienteContactos { get; }

    // Proveedores
    DbSet<Proveedor> Proveedores { get; }
    DbSet<ProveedorProducto> ProveedorProductos { get; }

    // Compras
    DbSet<OrdenCompra> OrdenesCompra { get; }
    DbSet<OrdenCompraLinea> OrdenCompraLineas { get; }
    DbSet<RecepcionCompra> RecepcionesCompra { get; }
    DbSet<RecepcionCompraLinea> RecepcionCompraLineas { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}