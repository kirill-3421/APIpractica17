using Atapovich_Practica17.DTO;
using Atapovich_Practica17.Services;
using Microsoft.AspNetCore.Mvc;

namespace Atapovich_Practica17.Controllers
{
    /// <summary>
    /// контроллер для работы с вариантами ответов
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AnswerOptionsController : ControllerBase
    {
        private readonly IAnswerOptionService _service;

        public AnswerOptionsController(IAnswerOptionService service) => _service = service;

        /// <summary>
        /// получить список всех вариантов ответов
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AnswerOptionDto>>> GetAll()
        {
            var options = await _service.GetAllAsync();
            return Ok(options);
        }

        /// <summary>
        /// получить вариант ответа по айди
        /// </summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<AnswerOptionDto>> GetById(int id)
        {
            var option = await _service.GetByIdAsync(id);
            return Ok(option);
        }

        /// <summary>
        /// создать новый вариант ответа
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<AnswerOptionDto>> Create(CreateAnswerOptionDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// обновить существующий вариант ответа
        /// </summary>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateAnswerOptionDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return NoContent();
        }

        /// <summary>
        /// удалить вариант ответа по айди
        /// </summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
