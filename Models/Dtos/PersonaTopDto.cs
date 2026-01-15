namespace P1.Models.Dtos
{
    public class PersonaTopDto
    {
        public string Nombre { get; set; } = string.Empty;
        public int CantidadPedidos { get; set; }
        public decimal Total { get; set; }
    }
}
