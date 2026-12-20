using Atapovich_Practica17.DTO;
using Atapovich_Practica17.Repositories;

namespace Atapovich_Practica17.Services
{
    /// <summary>
    /// сервис для работы с вопросами
    /// </summary>
    public class QuestionService : IQuestionService
    {
        private readonly IUnitOfWork _uow;

        public QuestionService(IUnitOfWork uow) => _uow = uow;

        /// <summary>
        /// получить список всех вопросов
        /// </summary>
        public async Task<IEnumerable<QuestionDto>> GetAllAsync()
        {
            var questions = await _uow.Questions.GetAllAsync();
            return questions.Select(q => q.ToDto());
        }

        /// <summary>
        /// получить вопрос по айди
        /// </summary>
        public async Task<QuestionDto> GetByIdAsync(int id)
        {
            var question = await _uow.Questions.GetByIdAsync(id);
            if (question is null)
                throw new KeyNotFoundException($"Вопрос с ID {id} не найден.");
            return question.ToDto();
        }

        /// <summary>
        /// создать новый вопрос
        /// </summary>
        public async Task<QuestionDto> CreateAsync(CreateQuestionDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Text))
                throw new ArgumentException("Поле 'Text' обязательно для заполнения.");
            if (dto.Points < 0)
                throw new ArgumentException("Поле 'Points' не может быть отрицательным.");

            var quiz = await _uow.Quizzes.GetByIdAsync(dto.QuizId);
            if (quiz is null)
                throw new ArgumentException($"Квиз с ID {dto.QuizId} не найден.");

            var question = dto.ToEntity();
            await _uow.Questions.AddAsync(question);
            return question.ToDto();
        }

        /// <summary>
        /// обновить существующий вопрос
        /// </summary>
        public async Task UpdateAsync(int id, UpdateQuestionDto dto)
        {
            var question = await _uow.Questions.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Вопрос с ID {id} не найден.");

            if (string.IsNullOrWhiteSpace(dto.Text))
                throw new ArgumentException("Поле 'Text' обязательно для заполнения.");
            if (dto.Points < 0)
                throw new ArgumentException("Поле 'Points' не может быть отрицательным.");

            question.Text = dto.Text;
            question.Points = dto.Points;
            question.OrderIndex = dto.OrderIndex;
            await _uow.Questions.UpdateAsync(question);
        }

        /// <summary>
        /// удалить вопрос по айди
        /// </summary>
        public async Task DeleteAsync(int id)
        {
            var question = await _uow.Questions.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Вопрос с ID {id} не найден.");
            await _uow.Questions.DeleteAsync(question);
        }
    }
}
