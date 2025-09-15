namespace Lab04_Andreboza.DTOs
{
    public class PagoDto
    {
        public int PagoId { get; set; }
        public int OrdenId { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaPago { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
    }
}