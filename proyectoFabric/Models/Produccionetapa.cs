using System;
using System.Collections.Generic;

namespace proyectoFabric.Models;

public partial class Produccionetapa
{
    public int IdProduccionEtapa { get; set; }

    public int IdProduccion { get; set; }

    public int IdEtapa { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public string? Estado { get; set; }

    public virtual Etapaproduccion IdEtapaNavigation { get; set; } = null!;

    public virtual Produccion IdProduccionNavigation { get; set; } = null!;

    public virtual ICollection<Inspeccioncalidad> Inspeccioncalidads { get; set; } = new List<Inspeccioncalidad>();
}
