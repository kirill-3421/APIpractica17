using Atapovich_Practica17.DTO;

namespace Atapovich_Practica17.Services
{
    public interface IAnswerOptionService
    {
        Task<IEnumerable<AnswerOptionDto>> GetAllAsync();
        Task<AnswerOptionDto> GetByIdAsync(int id);
        Task<AnswerOptionDto> CreateAsync(CreateAnswerOptionDto dto);
        Task UpdateAsync(int id, UpdateAnswerOptionDto dto);
        Task DeleteAsync(int id);
    }
}
