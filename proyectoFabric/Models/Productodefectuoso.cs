using System;
using System.Collections.Generic;

namespace proyectoFabric.Models;

public partial class Productodefectuoso
{
    public int IdDefecto { get; set; }

    public int IdInspeccion { get; set; }

    public int IdProducto { get; set; }

    public string? DescripcionDefecto { get; set; }

    public int? CantidadDefectuosa { get; set; }

    public virtual Inspeccioncalidad IdInspeccionNavigation { get; set; } = null!;

    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
