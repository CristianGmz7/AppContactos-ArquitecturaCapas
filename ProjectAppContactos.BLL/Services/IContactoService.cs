using ProjectAppContactos.Models.Dtos.Common;
using ProjectAppContactos.Models.Dtos.Contacto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectAppContactos.BLL.Services
{
    public interface IContactoService
    {
        Task<ResponseDto<ContactoResponseDto>> Insert(CreateContactoDto dto);
        Task<ResponseDto<ContactoResponseDto>> Update(UpdateContactoDto dto, Guid id);
        Task<ResponseDto<ContactoResponseDto>> Delete(Guid id);
        Task<ResponseDto<ContactoResponseDto>> Get(Guid id);
        Task<ResponseDto<IQueryable<ContactoResponseDto>>> GetAll();
        Task<ResponseDto<IQueryable<ContactoResponseDto>>> GetByName(string name);
        //aqui se pueden listar todas las operaciones adicionales que se requieran
        //como paginacion, inner joins con otras tablas etc
    }
}
