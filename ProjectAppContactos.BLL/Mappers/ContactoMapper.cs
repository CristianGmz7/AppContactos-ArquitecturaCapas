using ProjectAppContactos.Models;
using ProjectAppContactos.Models.Dtos.Contacto;

namespace ProjectAppContactos.BLL.Mappers
{
    public static class ContactoMapper
    {
        public static ContactoResponseDto? EntityToDto(Contacto? contacto)
        {

            if(contacto is null)
            {
                return null;
            }

            return new ContactoResponseDto
            {
                Id = contacto.Id,
                Nombre = contacto.Nombre,
                Telefono = contacto.Telefono,
                FechaNacimiento = contacto.FechaNacimiento,
            };
        } 

        public static Contacto CreateDtoToEntity(CreateContactoDto dto)
        {
            return new Contacto
            {
                Id = new Guid(),
                Nombre = dto.Nombre,
                Telefono = dto.Telefono,
                FechaNacimiento = dto.FechaNacimiento,
                FechaRegistro = DateTime.Now
            };
        }
        public static Contacto UpdateDtoToEntity(UpdateContactoDto dto, Contacto existingEntity)
        {
            existingEntity.Nombre = dto.Nombre;
            existingEntity.Telefono = dto.Telefono;
            existingEntity.FechaNacimiento = dto.FechaNacimiento;
            return existingEntity;
        }
    }
}
