using Microsoft.AspNetCore.Http.HttpResults;
using P1.Models;
using P1.Models.Dtos;
using P1.Repositories.Interfaces;
using P1.Services.Interfaces;
using P1.Utilities.Exceptions;

namespace P1.Services;

public class PersonaService(IPersonaRepository personaRepository) : IPersonaService
{
    private readonly IPersonaRepository _personaRepository = personaRepository;

    public async Task<IEnumerable<PersonaDto>> GetPersonas()
    {
        var personas = await _personaRepository.GetPersona();
        return personas.Select(x=> new PersonaDto
        {
            Id = x.Id,
            Age = x.Age,
            Name = x.Name
        }) ;
    }

    public async Task<PersonaDto> GetIdByAsync(int id)
    {
        var persona = await _personaRepository.GetId(id);

        if (persona == null)
        {
            throw new ProjectException("La persona no existe");
        }
        return new PersonaDto
        {
            Id = persona.Id,
            Name = persona.Name,
            Age = persona.Age,
        };
    }

    public async Task<PersonaDto> Create(CreatePersonaDto personadto)
    {
        if (string.IsNullOrWhiteSpace(personadto.Name))
        {
            throw new ProjectException("El nombre es obligatorio");

        }
        if (personadto.Age < 18)
        {
            throw new ProjectException("La persona debe ser mayor de edad");
        }
        if (await _personaRepository.ExistsPersona(personadto.Name))
        {
            throw new ProjectException("La persona ya existe");
        }

        var persona = new Persona
        {
            
            Age = personadto.Age,
            Name = personadto.Name.Trim(),
        };

       var create = await _personaRepository.CreatePersona(persona);

        return new PersonaDto
        {
            Id = create.Id,
            Name = create.Name,
            Age = create.Age
        };
    }

    public async Task<PersonaDto> Update(int id, UpdatePersonaDto personadto)
    {
        if (string.IsNullOrWhiteSpace(personadto.Name))
        {
            throw new ProjectException("El nombre es obligatorio");
        }

        if (personadto.Age < 18)
        {
            throw new ProjectException("La persona debe ser mayor de edad");
        }

        var existpersona = await _personaRepository.GetId(id);

        if (existpersona == null)
        {
            throw new ProjectException("La persona no existe");
        }

        existpersona.Name = personadto.Name.Trim();
        existpersona.Age = personadto.Age;

        var update = await _personaRepository.UpdatePersona(existpersona);

        return new PersonaDto
        {
            Id = update.Id,
            Name = update.Name,
            Age = update.Age,
        };
    }
            

    public async Task Delete(int id)
    {
        var persona = await _personaRepository.GetId(id);

        if (persona == null)
        {
            throw new ProjectException("La persona no existe");
        }

        await _personaRepository.DeletePersona(persona);
        
    }
}
