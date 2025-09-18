namespace S5Fabrica.DTOs
{
    public class ProductoDto
    {
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string? UnidadMedida { get; set; }
        public decimal CostoUnitario { get; set; }
    }

    public class CreateProductoDto
    {
        public string NombreProducto { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string? UnidadMedida { get; set; }
        public decimal CostoUnitario { get; set; }
    }

    public class UpdateProductoDto
    {
        public string NombreProducto { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string? UnidadMedida { get; set; }
        public decimal CostoUnitario { get; set; }
    }
}
