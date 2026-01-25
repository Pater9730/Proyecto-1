using P1.Models.Dtos;

namespace P1.Models
{
    public class Persona
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public List<Pedido> Pedidos { get; set; } = new List<Pedido>();

        public void ActualizarPersona(UpdatePersonaDto updatePersonaDto)
        {
            Name = updatePersonaDto.Name.Trim();
            Age = updatePersonaDto.Age;
        }
    }
}
