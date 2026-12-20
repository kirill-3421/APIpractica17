using Atapovich_Practica17.DTO;
using Atapovich_Practica17.Services;
using Microsoft.AspNetCore.Mvc;

namespace Atapovich_Practica17.Controllers
{
    /// <summary>
    /// контроллер для работы с пользователями
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;
        public UsersController(IUserService service) => _service = service;

        /// <summary>
        /// получить список всех пользователей
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAll() =>
            Ok(await _service.GetAllAsync());

        /// <summary>
        /// получить пользователя по айди
        /// </summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserDto>> GetById(int id) =>
            Ok(await _service.GetByIdAsync(id));

        /// <summary>
        /// создать нового пользователя
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<UserDto>> Create(CreateUserDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// обновить существующего пользователя
        /// </summary>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateUserDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return NoContent();
        }

        /// <summary>
        /// удалить пользователя по айди
        /// </summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
