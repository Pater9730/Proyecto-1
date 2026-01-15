using P1.Models.Dtos;

namespace P1.Services.Interfaces;

public interface IPedidoService
{
    Task<IEnumerable<PersonaTopDto>> GetTopFive();
    Task<IEnumerable<PedidoDto>> GetPedidos();
    Task <PedidoDto> GetPedidoById (int id);
    Task<PedidoDto> Create (CreatePedidoDto pedidodto);
    Task<PedidoDto> Update (int id, UpdatePedidoDto pedidodto);
    Task Delete(int id);
}
