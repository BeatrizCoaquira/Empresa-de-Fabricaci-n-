using System;
using System.Collections.Generic;

namespace proyectoFabric.Models;

public partial class Producto
{
    public int IdProducto { get; set; }

    public string NombreProducto { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public string? UnidadMedida { get; set; }

    public decimal CostoUnitario { get; set; }

    public virtual ICollection<Inventario> Inventarios { get; set; } = new List<Inventario>();

    public virtual ICollection<Movimientoinventario> Movimientoinventarios { get; set; } = new List<Movimientoinventario>();

    public virtual ICollection<Produccion> Produccions { get; set; } = new List<Produccion>();

    public virtual ICollection<Productodefectuoso> Productodefectuosos { get; set; } = new List<Productodefectuoso>();

    public virtual ICollection<Proveedorproducto> Proveedorproductos { get; set; } = new List<Proveedorproducto>();
}
