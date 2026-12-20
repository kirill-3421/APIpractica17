using Atapovich_Practica17.DTO;

namespace Atapovich_Practica17.Services
{
    public interface IQuestionService
    {
        Task<IEnumerable<QuestionDto>> GetAllAsync();
        Task<QuestionDto> GetByIdAsync(int id);
        Task<QuestionDto> CreateAsync(CreateQuestionDto dto);
        Task UpdateAsync(int id, UpdateQuestionDto dto);
        Task DeleteAsync(int id);
    }
}
