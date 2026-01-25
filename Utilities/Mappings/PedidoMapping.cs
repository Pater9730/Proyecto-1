using Microsoft.AspNetCore.Http.HttpResults;
using P1.Models;
using P1.Models.Dtos;

namespace P1.Utilities.Mappings
{
    public static class PedidoMapping
    {
        public static Pedido MapToDomain(this CreatePedidoDto pedidoDto)
        {
            return new Pedido
            {
                PersonaId = pedidoDto.PersonaId,
                Price = pedidoDto.Price,
                Fecha = pedidoDto.Fecha,
                Producto = pedidoDto.Producto.Trim()
            };
        }

        public static PedidoDto MapDto(this Pedido pedido)
        {
            return new PedidoDto
            {
                Id = pedido.Id,
                PersonaId = pedido.PersonaId,
                Producto = pedido.Producto.Trim(),
                FechaPedido = pedido.Fecha,
                Price = pedido.Price
            };
        }
    }
}
