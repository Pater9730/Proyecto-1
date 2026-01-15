using P1.Models;
using P1.Models.Dtos;
using P1.Repositories.Interfaces;
using P1.Services.Interfaces;
using P1.Utilities.Exceptions;

namespace P1.Services;

public class PedidoService(IPedidoRepository pedidoRepository) : IPedidoService
{
    private readonly IPedidoRepository _pedidoRepository = pedidoRepository;
    public async Task<IEnumerable<PersonaTopDto>> GetTopFive()
    {
        var pedidos = await _pedidoRepository.GetPedidosLastThirtyDaysAsync();

        var topPersonas = pedidos.Where(p => p.Persona != null) .GroupBy(p => p.Persona!).Select(g => new PersonaTopDto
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

        return pedidos.Select(y => new PedidoDto
        {
            Id = y.Id,
            PersonaId = y.PersonaId,
            Producto = y.Producto,
            FechaPedido = y.Fecha,
            Price = y.Price,
           
        });
    }
    public async Task<PedidoDto> GetPedidoById(int id)
    {
        var pedido = await _pedidoRepository.GetPedidoById(id);

        if (pedido == null)
        {
            throw new ProjectException("El pedido no existe");
        }
        return new PedidoDto
        {
            Id = pedido.Id,
            PersonaId = pedido.PersonaId,
            Producto = pedido.Producto,
            FechaPedido = pedido.Fecha,
            Price = pedido.Price,
           
        };
    }
    public async Task<PedidoDto> Create(CreatePedidoDto pedidodto)
    {
        if (string.IsNullOrWhiteSpace(pedidodto.Producto))
        {
            throw new ProjectException("Debe existir un nombre de producto");
        }

        var pedido = new Pedido
        {
            PersonaId = pedidodto.PersonaId,
            Producto = pedidodto.Producto.Trim(),
            Fecha = pedidodto.Fecha,
            Price = pedidodto.Price


        };
        
        var create = await _pedidoRepository.CreatePedido(pedido);

        return new PedidoDto
        {
            Id = create.Id,
            PersonaId = create.PersonaId,
            Producto = create.Producto.Trim(),
            FechaPedido = create.Fecha,
            Price = create.Price
            

        };

    }
    public async Task<PedidoDto> Update(int id, UpdatePedidoDto pedidodto)
    {
        if (string.IsNullOrWhiteSpace(pedidodto.Producto))
        {
            throw new ProjectException("Debe existir un nombre de producto");
        }

        var existpedido = await _pedidoRepository.GetPedidoById(id);

        if (existpedido == null)
        {
            throw new ProjectException("El pedido no existe");
        }
        
        existpedido.Producto = pedidodto.Producto.Trim();
        existpedido.Fecha = pedidodto.Fecha;
        existpedido.Price = pedidodto.Price;


        var update = await _pedidoRepository.UpdatePedido(existpedido);

        return new PedidoDto
        {
            Id = update.Id,
            PersonaId = update.PersonaId,
            Producto = update.Producto.Trim(),
            FechaPedido = update.Fecha,
            Price = update.Price,
            
        };
    }
    public async Task Delete(int id)
    {
        var pedido = await _pedidoRepository.GetPedidoById(id);

        if (pedido == null)
        {
            throw new ProjectException("El pedido no existe");
        }

        await _pedidoRepository.DeletePedido(pedido);
    }
}
