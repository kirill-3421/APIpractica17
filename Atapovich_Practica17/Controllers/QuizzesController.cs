using Atapovich_Practica17.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Atapovich_Practica17.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuizzesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public QuizzesController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var quizzes = await _db.Quizzes
                .Include(q => q.Author)
                .Include(q => q.Questions)
                .AsNoTracking()
                .ToListAsync();

            return Ok(quizzes);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var quiz = await _db.Quizzes
                .Include(q => q.Author)
                .Include(q => q.Questions)
                    .ThenInclude(qq => qq.AnswerOptions)
                .FirstOrDefaultAsync(q => q.Id == id);

            return quiz is null ? NotFound() : Ok(quiz);
        }
    }
}
