using P1.Models.Dtos;

namespace P1.Services.Interfaces;

public interface IPersonaService
{
    Task<IEnumerable<PersonaDto>> GetPersonas();
    Task<PersonaDto> GetIdByAsync (int id);
    Task<PersonaDto> Create (CreatePersonaDto personadto);
    Task<PersonaDto> Update (int id , UpdatePersonaDto personadto);
    Task Delete (int id);

}
