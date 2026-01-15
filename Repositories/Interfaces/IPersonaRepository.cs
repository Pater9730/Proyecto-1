using P1.Models;

namespace P1.Repositories.Interfaces;

public interface IPersonaRepository
{
    Task<IEnumerable<Persona>> GetPersona();
    Task <Persona?> GetId(int id);
    Task<bool> ExistsPersona(string name);
    Task<Persona> CreatePersona(Persona persona);
    Task<Persona> UpdatePersona(Persona persona);
    Task DeletePersona(Persona persona);
}
