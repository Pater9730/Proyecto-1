using P1.Models.Dtos;

namespace P1.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public int PersonaId { get; set; }
        public decimal Total { get; set; }
        public DateTime Fecha { get; set; }

        public Persona? Persona { get; set; }
        public string Producto { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public void UpdatePedido(UpdatePedidoDto updatePedidoDto)
        {
            Price = updatePedidoDto.Price;
            Fecha = updatePedidoDto.Fecha;
            Producto = updatePedidoDto.Producto.Trim();
        }

    }
}
