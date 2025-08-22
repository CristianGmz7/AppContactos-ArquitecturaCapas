using Microsoft.AspNetCore.Mvc;
using ProjectAppContactos.BLL.Services;
using ProjectAppContactos.Models;
using ProjectAppContactos.Models.Dtos.Common;
using ProjectAppContactos.Models.Dtos.Contacto;

namespace ProjectAppContactos.API.Controllers
{
    [Route("api/contacto")]
    [ApiController]
    public class ContactoController : ControllerBase
    {
        private readonly IContactoService _contactoService;
        public ContactoController(IContactoService contactoService)
        {
            _contactoService = contactoService;
        }

        [HttpGet]
        public async Task<ActionResult<ResponseDto<IQueryable<ContactoResponseDto>>>> GetAll()
        {
            var response = await _contactoService.GetAll();
            return StatusCode(response.StatusCode, response);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseDto<ContactoResponseDto>>> GetById(Guid id)
        {
            var response = await _contactoService.Get(id);
            return StatusCode(response.StatusCode, response);
        }
        [HttpGet("name/{name}")]
        public async Task<ActionResult<ResponseDto<IQueryable<ContactoResponseDto>>>> GetByName(string name)
        {
            var response = await _contactoService.GetByName(name);
            return StatusCode(response.StatusCode, response);
        }
        [HttpPost]
        public async Task<ActionResult<ResponseDto<ContactoResponseDto>>> Insert(CreateContactoDto dto)
        {
            var response = await _contactoService.Insert(dto);
            return StatusCode(response.StatusCode, response);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<ResponseDto<ContactoResponseDto>>> Update(UpdateContactoDto dto, Guid id)
        {
            var response = await _contactoService.Update(dto, id);
            return StatusCode(response.StatusCode, response);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<ResponseDto<ContactoResponseDto>>> Delete(Guid id)
        {
            var response = await _contactoService.Delete(id);
            return StatusCode(response.StatusCode, response);
        }
    }
}
