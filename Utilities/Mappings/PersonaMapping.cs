using P1.Models;
using P1.Models.Dtos;

namespace P1.Utilities.Mappings;

public static class PersonaMapping
{
    
    public static Persona MapToDomain(this CreatePersonaDto personaDto)
    {
        return new Persona
        {
            Age = personaDto.Age,
            Name = personaDto.Name.Trim()
        };
    }

    public static PersonaDto MapToDto(this Persona persona)
    {
        return new PersonaDto
        {
            Id = persona.Id,
            Age = persona.Age,
            Name = persona.Name.Trim()
        };
    }   
}
