using Atapovich_Practica17.Data;
using Atapovich_Practica17.Models;
using Microsoft.EntityFrameworkCore;

namespace Atapovich_Practica17.Repositories
{
    /// <summary>
    /// реализация репозитория для работы с квизами
    /// </summary>
    public class QuizRepository : Repository<Quiz>, IQuizRepository
    {
        public QuizRepository(AppDbContext db) : base(db) { }

        public async Task<IEnumerable<Quiz>> GetAllWithDetailsAsync() =>
            await _db.Quizzes
                .Include(q => q.Author)
                .Include(q => q.Questions)
                .AsNoTracking()
                .ToListAsync();

        public async Task<Quiz?> GetByIdWithDetailsAsync(int id) =>
            await _db.Quizzes
                .Include(q => q.Author)
                .Include(q => q.Questions)
                    .ThenInclude(qq => qq.AnswerOptions)
                .FirstOrDefaultAsync(q => q.Id == id);
    }
}
