using System;
using System.Collections.Generic;

namespace proyectoFabric.Models;

public partial class Proveedor
{
    public int IdProveedor { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Contacto { get; set; }

    public string? Telefono { get; set; }

    public string? Email { get; set; }

    public string? Direccion { get; set; }

    public virtual ICollection<Evaluacionproveedor> Evaluacionproveedors { get; set; } = new List<Evaluacionproveedor>();

    public virtual ICollection<Proveedorproducto> Proveedorproductos { get; set; } = new List<Proveedorproducto>();
}
