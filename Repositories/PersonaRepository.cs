using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using P1.Models;
using P1.Repositories.Interfaces;

namespace P1.Repositories;

public class PersonaRepository(Appdbcontext context) : IPersonaRepository
{
    private readonly Appdbcontext _context = context;
    public async Task<IEnumerable<Persona>> GetPersona()
    {
        return await _context.Personas.ToListAsync();
    }

    public async Task<Persona?> GetId(int id)
    {
        return await _context.Personas.FirstOrDefaultAsync(x => x.Id == id);
  
    }
    public async Task<bool> ExistsPersona(string name)
    {
        return await _context.Personas.AnyAsync(x =>
            string.Equals(x.Name, name, StringComparison.InvariantCulture));
    }
    public async Task<Persona> CreatePersona(Persona persona)
    {
        await _context.Personas.AddAsync(persona);
        await _context.SaveChangesAsync();
        return persona;
    }
    public async Task<Persona> UpdatePersona(Persona persona)
    {
        _context.Personas.Update(persona);
        await _context.SaveChangesAsync();
        return persona;
    }
    public async Task DeletePersona(Persona persona)
    {
        _context.Personas.Remove(persona);
        await _context.SaveChangesAsync();
    }
}
