using P1.Models;

namespace P1.Repositories.Interfaces;

public interface IPedidoRepository
{
    Task<IEnumerable<Pedido>> GetPedidosLastThirtyDaysAsync();
    Task<IEnumerable<Pedido>> GetPedidos();
    Task<Pedido?> GetPedidoById(int id);
    Task<bool> ExistsPedido(int id);
    Task<Pedido> CreatePedido(Pedido pedido);
    Task<Pedido> UpdatePedido(Pedido pedido);
    Task DeletePedido(Pedido pedido);
}
