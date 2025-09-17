using System;
using System.Collections.Generic;

namespace proyectoFabric.Models;

public partial class Etapaproduccion
{
    public int IdEtapa { get; set; }

    public string NombreEtapa { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<Produccionetapa> Produccionetapas { get; set; } = new List<Produccionetapa>();
}
