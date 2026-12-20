using Atapovich_Practica17.Data;
using Atapovich_Practica17.Models;

namespace Atapovich_Practica17.Repositories
{

    /// <summary>
    /// реализация единицы работы для доступа ко всем репозиториям
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _db;

        public UnitOfWork(AppDbContext db)
        {
            _db = db;
            Users = new Repository<User>(db);
            Quizzes = new QuizRepository(db);        
            Questions = new Repository<Question>(db);
            AnswerOptions = new Repository<AnswerOption>(db);
        }

        public IRepository<User> Users { get; }
        public IQuizRepository Quizzes { get; }       
        public IRepository<Question> Questions { get; }
        public IRepository<AnswerOption> AnswerOptions { get; }

        public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
        public void Dispose() => _db.Dispose();
    }
}
