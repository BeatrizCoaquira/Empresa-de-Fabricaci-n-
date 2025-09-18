namespace S5Fabrica.DTOs
{
    public class ProduccionDto
    {
        public int IdProduccion { get; set; }
        public string? CodigoOrden { get; set; }
        public DateOnly? FechaInicio { get; set; }
        public DateOnly? FechaFin { get; set; }
        public string? Estado { get; set; }
        public int IdProducto { get; set; }
        public int? CantidadProgramada { get; set; }
        public int? CantidadProducida { get; set; }
        public string? NombreProducto { get; set; }
    }

    public class CreateProduccionDto
    {
        public string? CodigoOrden { get; set; }
        public DateOnly? FechaInicio { get; set; }
        public DateOnly? FechaFin { get; set; }
        public string? Estado { get; set; }
        public int IdProducto { get; set; }
        public int? CantidadProgramada { get; set; }
        public int? CantidadProducida { get; set; }
    }

    public class UpdateProduccionDto
    {
        public string? CodigoOrden { get; set; }
        public DateOnly? FechaInicio { get; set; }
        public DateOnly? FechaFin { get; set; }
        public string? Estado { get; set; }
        public int IdProducto { get; set; }
        public int? CantidadProgramada { get; set; }
        public int? CantidadProducida { get; set; }
    }
}
