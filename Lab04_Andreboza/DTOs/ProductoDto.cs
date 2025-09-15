namespace Lab04_Andreboza.DTOs
{
    public class ProductoDto
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }       // ahora nullable
        public int? CategoriaId { get; set; } // ahora nullable
    }
}