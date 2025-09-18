using System;
using System.Collections.Generic;

namespace S5Fabrica.Models;

public partial class Evaluacionproveedor
{
    public int IdEvaluacion { get; set; }

    public int IdProveedor { get; set; }

    public DateOnly? Fecha { get; set; }

    public int? Puntaje { get; set; }

    public string? Comentarios { get; set; }

    public virtual Proveedor IdProveedorNavigation { get; set; } = null!;
}
