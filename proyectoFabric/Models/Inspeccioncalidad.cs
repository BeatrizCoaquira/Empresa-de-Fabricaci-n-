using System;
using System.Collections.Generic;

namespace proyectoFabric.Models;

public partial class Inspeccioncalidad
{
    public int IdInspeccion { get; set; }

    public int IdProduccionEtapa { get; set; }

    public DateTime? FechaInspeccion { get; set; }

    public string? Inspector { get; set; }

    public string? Resultado { get; set; }

    public string? Observaciones { get; set; }

    public virtual Produccionetapa IdProduccionEtapaNavigation { get; set; } = null!;

    public virtual ICollection<Productodefectuoso> Productodefectuosos { get; set; } = new List<Productodefectuoso>();
}
