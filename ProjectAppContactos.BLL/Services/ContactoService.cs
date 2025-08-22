using Microsoft.EntityFrameworkCore;
using ProjectAppContactos.BLL.Mappers;
using ProjectAppContactos.DAL.DataContext;
using ProjectAppContactos.DAL.Repositories;
using ProjectAppContactos.Models;
using ProjectAppContactos.Models.Dtos.Common;
using ProjectAppContactos.Models.Dtos.Contacto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectAppContactos.BLL.Services
{
    public class ContactoService : IContactoService
    {
        private readonly IGenericRepository<Contacto> _repository;
        private readonly AppDbContext _dbContext;
        public ContactoService(
            IGenericRepository<Contacto> repository,
            AppDbContext dbContext)
        {
            _repository = repository;
            _dbContext = dbContext;
        }
        public async Task<ResponseDto<ContactoResponseDto>> Delete(Guid id)
        {
            var response = await _repository.Delete(id);

            if (response == 200)
            {
                return new ResponseDto<ContactoResponseDto>
                {
                    Data = null,
                    Message = "Registro borrado correctamente",
                    StatusCode = response,
                    Status = true
                };

            }
            return new ResponseDto<ContactoResponseDto>
            {
                Data = null,
                Message = "Error al borrar el registro",
                StatusCode = response,
                Status = false
            };
        }

        public async Task<ResponseDto<ContactoResponseDto>> Get(Guid id)
        {
            var contacto = await _repository.Get(id);
            return new ResponseDto<ContactoResponseDto>
            {
                Data = ContactoMapper.EntityToDto(contacto),
                Message = "Registro obtenido correctamente",
                Status = true,
                StatusCode = 200
            };
        }

        public async Task<ResponseDto<IQueryable<ContactoResponseDto>>> GetAll()
        {
            var contactos = await _repository.GetAll();
            var contactosDto = contactos.Select(contacto => ContactoMapper.EntityToDto(contacto));
            return new ResponseDto<IQueryable<ContactoResponseDto>>
            {
                Data = contactosDto,
                Message = "Registros obtenidos correctamente",
                Status = true,
                StatusCode = 200
            };
        }

        public async Task<ResponseDto<ContactoResponseDto>> Insert(CreateContactoDto dto)
        {
            var contacto = ContactoMapper.CreateDtoToEntity(dto);
            var response = await _repository.Insert(contacto);

            if(response == 200)
            {
                return new ResponseDto<ContactoResponseDto>
                {
                    Data = ContactoMapper.EntityToDto(contacto),
                    Message = "Registro guardado correctamente",
                    Status = true,
                    StatusCode = response
                };
            }
            return new ResponseDto<ContactoResponseDto>
            {
                Data = null,
                Message = "Registro no guardado",
                Status = false,
                StatusCode = response
            };
        }

        public async Task<ResponseDto<ContactoResponseDto>> Update(UpdateContactoDto dto, Guid id)
        {
            var contacto = await _repository.Get(id);
            if (contacto is null) 
            {
                return new ResponseDto<ContactoResponseDto>
                {
                    Data = null,
                    Message = "Registro no encontrado",
                    Status = false,
                    StatusCode = 404
                };
            }

            contacto = ContactoMapper.UpdateDtoToEntity(dto, contacto);
            var response =  await _repository.Update(contacto);

            if (response == 200)
            {
                return new ResponseDto<ContactoResponseDto>
                {
                    Data = ContactoMapper.EntityToDto(contacto),
                    Message = "Registro actualizado correctamente",
                    Status = true,
                    StatusCode = response
                };
            }
            return new ResponseDto<ContactoResponseDto>
            {
                Data = null,
                Message = "Contacto registrado correctamente",
                Status = false,
                StatusCode = response
            };
        }
        public async Task<ResponseDto<IQueryable<ContactoResponseDto>>> GetByName(string name)
        {
            List<Contacto> contactos = await _dbContext.Contactos.
                Where(c => c.Nombre.ToLower().Contains(name.ToLower()))
                .ToListAsync();

            var contactosDto = contactos.Select(contacto => ContactoMapper.EntityToDto(contacto)).AsQueryable();
            return new ResponseDto<IQueryable<ContactoResponseDto>>
            {
                Data = contactosDto,
                Message = "Registros obtenidos correctamente",
                Status = true,
                StatusCode = 200
            };
        }
    }
}
