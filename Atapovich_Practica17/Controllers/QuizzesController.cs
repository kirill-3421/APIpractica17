using Atapovich_Practica17.Data;
using Atapovich_Practica17.DTO;
using Atapovich_Practica17.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Atapovich_Practica17.Controllers
{
    /// <summary>
    /// контроллер для работы с квизами
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class QuizzesController : ControllerBase
    {
        private readonly IQuizService _service;
        public QuizzesController(IQuizService service) => _service = service;

        /// <summary>
        /// получить список всех квизов
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<QuizDto>>> GetAll() =>
            Ok(await _service.GetAllAsync());

        /// <summary>
        /// получить квиз по айди
        /// </summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<QuizDetailsDto>> GetById(int id) =>
            Ok(await _service.GetByIdAsync(id));

        /// <summary>
        /// создать новый квиз
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<QuizDto>> Create(CreateQuizDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// обновить существующий квиз
        /// </summary>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateQuizDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return NoContent();
        }

        /// <summary>
        /// удалить квиз по айди
        /// </summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
