using System;

namespace Lab04_Andreboza.DTOs
{
    public class OrdenDto
    {
        public int OrdenId { get; set; } // Para GET y PUT
        public int ClienteId { get; set; }
        public DateTime? FechaOrden { get; set; } // Nullable para no romper asignación
        public decimal Total { get; set; }
    }
}