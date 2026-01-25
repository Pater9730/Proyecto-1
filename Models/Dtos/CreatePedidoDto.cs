namespace P1.Models.Dtos
{
    public class CreatePedidoDto
    {
        
        public int PersonaId { get; set; }
        public decimal Price { get; set; }
        public DateTime Fecha { get; set; }
        public string Producto { get; set; } = string.Empty;
    }
}
