using Atapovich_Practica17.Models;

namespace Atapovich_Practica17.Repositories
{
    /// <summary>
    /// репозиторий для работы с квизами
    /// </summary>
    public interface IQuizRepository : IRepository<Quiz>
    {
        Task<IEnumerable<Quiz>> GetAllWithDetailsAsync();
        Task<Quiz?> GetByIdWithDetailsAsync(int id);
    }
}
