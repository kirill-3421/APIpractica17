using Atapovich_Practica17.DTO;
using Atapovich_Practica17.Repositories;

namespace Atapovich_Practica17.Services
{
    /// <summary>
    /// сервис для работы с вариантами ответов
    /// </summary>
    public class AnswerOptionService : IAnswerOptionService
    {
        private readonly IUnitOfWork _uow;

        public AnswerOptionService(IUnitOfWork uow) => _uow = uow;

        public async Task<IEnumerable<AnswerOptionDto>> GetAllAsync()
        {
            var options = await _uow.AnswerOptions.GetAllAsync();
            return options.Select(a => a.ToDto());
        }

        /// <summary>
        /// получить вариант ответа по айди
        /// </summary>
        public async Task<AnswerOptionDto> GetByIdAsync(int id)
        {
            var option = await _uow.AnswerOptions.GetByIdAsync(id);
            if (option is null)
                throw new KeyNotFoundException($"Вариант ответа с ID {id} не найден.");
            return option.ToDto();
        }

        /// <summary>
        /// создать новый вариант ответа
        /// </summary>
        public async Task<AnswerOptionDto> CreateAsync(CreateAnswerOptionDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Text))
                throw new ArgumentException("Поле 'Text' обязательно для заполнения.");

            var question = await _uow.Questions.GetByIdAsync(dto.QuestionId);
            if (question is null)
                throw new ArgumentException($"Вопрос с ID {dto.QuestionId} не найден.");

            var option = dto.ToEntity();
            await _uow.AnswerOptions.AddAsync(option);
            return option.ToDto();
        }

        /// <summary>
        /// обновить существующий вариант ответа
        /// </summary>
        public async Task UpdateAsync(int id, UpdateAnswerOptionDto dto)
        {
            var option = await _uow.AnswerOptions.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Вариант ответа с ID {id} не найден.");

            if (string.IsNullOrWhiteSpace(dto.Text))
                throw new ArgumentException("Поле 'Text' обязательно для заполнения.");

            option.Text = dto.Text;
            option.IsCorrect = dto.IsCorrect;
            await _uow.AnswerOptions.UpdateAsync(option);
        }

        /// <summary>
        /// удалить вариант ответа по айди
        /// </summary>
        public async Task DeleteAsync(int id)
        {
            var option = await _uow.AnswerOptions.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Вариант ответа с ID {id} не найден.");
            await _uow.AnswerOptions.DeleteAsync(option);
        }
    }
}
