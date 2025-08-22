namespace ProjectAppContactos.Models.Dtos.Contacto
{
    public class ContactoResponseDto
    {
        public Guid Id { get; set; }
        public required string Nombre { get; set; }
        public required string Telefono { get; set; }
        public DateTime? FechaNacimiento { get; set; }
    }
}
