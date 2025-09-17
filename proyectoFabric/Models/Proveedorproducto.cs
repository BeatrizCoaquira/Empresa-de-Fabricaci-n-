using System;
using System.Collections.Generic;

namespace proyectoFabric.Models;

public partial class Proveedorproducto
{
    public int IdProveedorProducto { get; set; }

    public int IdProveedor { get; set; }

    public int IdProducto { get; set; }

    public decimal Precio { get; set; }

    public int? TiempoEntrega { get; set; }

    public virtual Producto IdProductoNavigation { get; set; } = null!;

    public virtual Proveedor IdProveedorNavigation { get; set; } = null!;
}
