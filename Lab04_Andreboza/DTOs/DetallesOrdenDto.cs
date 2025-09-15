namespace Lab04_Andreboza.DTOs
{
    public class DetallesOrdenDto
    {
        public int DetalleId { get; set; }
        public int OrdenId { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
    }
}