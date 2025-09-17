using System;
using System.Collections.Generic;

namespace proyectoFabric.Models;

public partial class Produccion
{
    public int IdProduccion { get; set; }

    public string? CodigoOrden { get; set; }

    public DateOnly? FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public string? Estado { get; set; }

    public int IdProducto { get; set; }

    public int? CantidadProgramada { get; set; }

    public int? CantidadProducida { get; set; }

    public virtual Producto IdProductoNavigation { get; set; } = null!;

    public virtual ICollection<Produccionetapa> Produccionetapas { get; set; } = new List<Produccionetapa>();
}
