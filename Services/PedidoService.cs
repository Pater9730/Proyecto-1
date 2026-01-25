using P1.Models.Dtos;
using P1.Repositories.Interfaces;
using P1.Services.Interfaces;
using P1.Utilities.Exceptions;
using P1.Utilities.Mappings;

namespace P1.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidoRepository;

    public PedidoService(IPedidoRepository pedidoRepository)
    {
        _pedidoRepository = pedidoRepository;
    }

    public async Task<IEnumerable<PersonaTopDto>> GetTopFive()
    {
        var pedidos = await _pedidoRepository.GetPedidosLastThirtyDaysAsync();

        var topPersonas = pedidos.Where(p => p.Persona != null).GroupBy(p => p.Persona!).Select(g => new PersonaTopDto
        {
            Nombre = g.Key.Name,
            CantidadPedidos = g.Count(),
            Total = g.Sum(x => x.Price)
        }).OrderByDescending(p => p.Total).Take(5).ToList();

        return topPersonas;
    }
    public async Task<IEnumerable<PedidoDto>> GetPedidos()
    {
        var pedidos = await _pedidoRepository.GetPedidos();

        return pedidos.Select(y => y.MapDto());

    }
    public async Task<PedidoDto> GetPedidoById(int id)
    {
        var pedido = await _pedidoRepository.GetPedidoById(id);

        if (pedido == null)
        {
            throw new ProjectException("El pedido no existe");
        }
        return pedido.MapDto();

    }
    public async Task<PedidoDto> Create(CreatePedidoDto pedidodto)
    {
        if (string.IsNullOrWhiteSpace(pedidodto.Producto))
        {
            throw new ProjectException("Debe existir un nombre de producto");
        }

        var pedido = pedidodto.MapToDomain();

        var create = await _pedidoRepository.CreatePedido(pedido);

        return create.MapDto();


    }
    public async Task<PedidoDto> Update(int id, UpdatePedidoDto pedidodto)
    {
        if (string.IsNullOrWhiteSpace(pedidodto.Producto))
        {
            throw new ProjectException("Debe existir un nombre de producto");
        }

        var existpedido = await _pedidoRepository.GetPedidoById(id) ?? throw new ProjectException("El pedido no existe"); ;

        existpedido.UpdatePedido(pedidodto);

        var update = await _pedidoRepository.UpdatePedido(existpedido);

        return update.MapDto();
    }


    public async Task Delete(int id)
    {
        var pedido = await _pedidoRepository.GetPedidoById(id) ?? throw new ProjectException("El pedido no existe");
        await _pedidoRepository.DeletePedido(pedido);
    }
}
