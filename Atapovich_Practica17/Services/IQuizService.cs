using Atapovich_Practica17.DTO;

namespace Atapovich_Practica17.Services
{
    public interface IQuizService
    {
        Task<IEnumerable<QuizDto>> GetAllAsync();
        Task<QuizDetailsDto> GetByIdAsync(int id);
        Task<QuizDto> CreateAsync(CreateQuizDto dto);
        Task UpdateAsync(int id, UpdateQuizDto dto);
        Task DeleteAsync(int id);
    }
}
