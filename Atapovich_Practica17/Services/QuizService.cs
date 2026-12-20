using Atapovich_Practica17.DTO;
using Atapovich_Practica17.Repositories;

namespace Atapovich_Practica17.Services
{
    public class QuizService : IQuizService
    {
        private readonly IUnitOfWork _uow;

        public QuizService(IUnitOfWork uow) => _uow = uow;

        public async Task<IEnumerable<QuizDto>> GetAllAsync()
        {
            var quizzes = await _uow.Quizzes.GetAllWithDetailsAsync();
            return quizzes.Select(q => q.ToDto());
        }

        public async Task<QuizDetailsDto> GetByIdAsync(int id)
        {
            var quiz = await _uow.Quizzes.GetByIdWithDetailsAsync(id);
            if (quiz is null) throw new KeyNotFoundException($"Квиз с ID {id} не найден.");
            return quiz.ToDetailsDto();
        }

        public async Task<QuizDto> CreateAsync(CreateQuizDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ArgumentException("Поле 'Title' обязательно для заполнения.");

            var author = await _uow.Users.GetByIdAsync(dto.AuthorId);
            if (author is null)
                throw new ArgumentException($"Автор с ID {dto.AuthorId} не найден.");

            var quiz = dto.ToEntity();
            await _uow.Quizzes.AddAsync(quiz);
            quiz.Author = author;
            return quiz.ToDto();
        }

        public async Task UpdateAsync(int id, UpdateQuizDto dto)
        {
            var quiz = await _uow.Quizzes.GetByIdAsync(id);
            if (quiz is null) throw new KeyNotFoundException($"Квиз с ID {id} не найден.");

            quiz.Title = dto.Title;
            quiz.Description = dto.Description;
            quiz.Category = dto.Category;
            quiz.TimeLimitSeconds = dto.TimeLimitSeconds;
            quiz.IsPublished = dto.IsPublished;

            await _uow.Quizzes.UpdateAsync(quiz);
        }

        public async Task DeleteAsync(int id)
        {
            var quiz = await _uow.Quizzes.GetByIdAsync(id);
            if (quiz is null) throw new KeyNotFoundException($"Квиз с ID {id} не найден.");
            await _uow.Quizzes.DeleteAsync(quiz);
        }
    }
}
