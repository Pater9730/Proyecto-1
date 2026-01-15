namespace P1.Models.Dtos
{
    public class PedidoDto
    {
        public int Id { get; set; }
        public int PersonaId{ get; set; }
        public DateTime FechaPedido { get; set; }
        public string Producto { get; set; } = string.Empty;
        public decimal Price { get; set;} 

    }
}
