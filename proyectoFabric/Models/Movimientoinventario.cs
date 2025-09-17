using System;
using System.Collections.Generic;

namespace proyectoFabric.Models;

public partial class Movimientoinventario
{
    public int IdMovimiento { get; set; }

    public int IdProducto { get; set; }

    public string Tipo { get; set; } = null!;

    public int Cantidad { get; set; }

    public DateTime? Fecha { get; set; }

    public string? Motivo { get; set; }

    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
