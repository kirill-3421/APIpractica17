using Atapovich_Practica17.DTO;
using Atapovich_Practica17.Services;
using Microsoft.AspNetCore.Mvc;

namespace Atapovich_Practica17.Controllers
{
    /// <summary>
    /// контроллер для работы с вопросами
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class QuestionsController : ControllerBase
    {
        private readonly IQuestionService _service;

        public QuestionsController(IQuestionService service) => _service = service;

        /// <summary>
        /// получить список всех вопросов
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<QuestionDto>>> GetAll()
        {
            var questions = await _service.GetAllAsync();
            return Ok(questions);
        }

        /// <summary>
        /// получить вопрос по айди
        /// </summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<QuestionDto>> GetById(int id)
        {
            var question = await _service.GetByIdAsync(id);
            return Ok(question);
        }

        /// <summary>
        /// создать новый вопрос
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<QuestionDto>> Create(CreateQuestionDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// обновить существующий вопрос
        /// </summary>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateQuestionDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return NoContent();
        }

        /// <summary>
        /// удалить вопрос по айди
        /// </summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
