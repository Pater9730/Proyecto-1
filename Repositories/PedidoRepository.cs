using Microsoft.EntityFrameworkCore;
using P1.Models;
using P1.Repositories.Interfaces;

namespace P1.Repositories;

public class PedidoRepository(Appdbcontext context) : IPedidoRepository
{
    private readonly Appdbcontext _context = context;

    public async Task<Pedido> CreatePedido(Pedido pedido)
    {
        await _context.Pedidos.AddAsync(pedido);
        await _context.SaveChangesAsync();
        return pedido;
    }

    public async Task DeletePedido(Pedido pedido)
    {
        _context.Pedidos.Remove(pedido);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsPedido(int personaid)
    {
        return await _context.Pedidos.AnyAsync(p => p.PersonaId == personaid);
    }

    public async Task<Pedido?> GetPedidoById(int id)
    {
        return await _context.Pedidos.FirstOrDefaultAsync(p =>p.Id == id);
    }

    public async Task<IEnumerable<Pedido>> GetPedidos()
    {
        return await _context.Pedidos.ToListAsync();
    }

    public async Task<IEnumerable<Pedido>> GetPedidosLastThirtyDaysAsync()
    {
        var fecha = DateTime.UtcNow.AddDays(-30);
        return await _context.Pedidos.Include(p => p.Persona) .Where(p => p.Fecha >= fecha) .ToListAsync();
    }
    public async Task <Pedido> UpdatePedido(Pedido pedido)
    {
        _context.Pedidos.Update(pedido);
        await _context.SaveChangesAsync();
        return pedido;
    }
}
