namespace Atapovich_Practica17.Repositories
{
    /// <summary>
    /// единица работы для доступа ко всем репозиториям
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Models.User> Users { get; }
        IQuizRepository Quizzes { get; }               
        IRepository<Models.Question> Questions { get; }
        IRepository<Models.AnswerOption> AnswerOptions { get; }
        Task<int> SaveChangesAsync();
    }
}
