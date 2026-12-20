using Atapovich_Practica17.Models;
using Microsoft.EntityFrameworkCore;

namespace Atapovich_Practica17.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Quiz> Quizzes => Set<Quiz>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<AnswerOption> AnswerOptions => Set<AnswerOption>();

        /// <summary>
        /// связи БД
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(e =>
            {
                e.HasKey(u => u.Id);
                e.Property(u => u.FullName).IsRequired().HasMaxLength(150);
                e.Property(u => u.Email).IsRequired().HasMaxLength(200);
                e.HasIndex(u => u.Email).IsUnique();
            });

            modelBuilder.Entity<Quiz>(e =>
            {
                e.HasKey(q => q.Id);
                e.Property(q => q.Title).IsRequired().HasMaxLength(200);
                e.Property(q => q.Category).HasMaxLength(100);

                e.HasOne(q => q.Author)
                 .WithMany(u => u.Quizzes)
                 .HasForeignKey(q => q.AuthorId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Question>(e =>
            {
                e.HasKey(q => q.Id);
                e.Property(q => q.Text).IsRequired().HasMaxLength(1000);

                e.HasOne(q => q.Quiz)
                 .WithMany(qz => qz.Questions)
                 .HasForeignKey(q => q.QuizId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<AnswerOption>(e =>
            {
                e.HasKey(a => a.Id);
                e.Property(a => a.Text).IsRequired().HasMaxLength(500);

                e.HasOne(a => a.Question)
                 .WithMany(q => q.AnswerOptions)
                 .HasForeignKey(a => a.QuestionId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            SeedData(modelBuilder);
        }

        /// <summary>
        /// тестовые данные
        /// </summary>
        private static void SeedData(ModelBuilder mb)
        {
            mb.Entity<User>().HasData(
                new User { Id = 1, FullName = "Иван Иванов", Email = "ivan@example.com", RegisteredAt = new DateTime(2025, 1, 10, 0, 0, 0, DateTimeKind.Utc) },
                new User { Id = 2, FullName = "Анна Петрова", Email = "anna@example.com", RegisteredAt = new DateTime(2025, 1, 12, 0, 0, 0, DateTimeKind.Utc) },
                new User { Id = 3, FullName = "Пётр Сидоров", Email = "petr@example.com", RegisteredAt = new DateTime(2025, 1, 15, 0, 0, 0, DateTimeKind.Utc) },
                new User { Id = 4, FullName = "Мария Орлова", Email = "maria@example.com", RegisteredAt = new DateTime(2025, 1, 20, 0, 0, 0, DateTimeKind.Utc) },
                new User { Id = 5, FullName = "Олег Смирнов", Email = "oleg@example.com", RegisteredAt = new DateTime(2025, 1, 25, 0, 0, 0, DateTimeKind.Utc) }
            );

            mb.Entity<Quiz>().HasData(
                new Quiz { Id = 1, Title = "Основы C#", Description = "Базовые вопросы по языку C#", Category = "Программирование", TimeLimitSeconds = 600, IsPublished = true, AuthorId = 1, CreatedAt = new DateTime(2025, 2, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Quiz { Id = 2, Title = "История России", Description = "Ключевые события истории России", Category = "История", TimeLimitSeconds = 900, IsPublished = true, AuthorId = 2, CreatedAt = new DateTime(2025, 2, 3, 0, 0, 0, DateTimeKind.Utc) },
                new Quiz { Id = 3, Title = "Мировая география", Description = "Столицы и страны мира", Category = "География", TimeLimitSeconds = 480, IsPublished = true, AuthorId = 3, CreatedAt = new DateTime(2025, 2, 5, 0, 0, 0, DateTimeKind.Utc) },
                new Quiz { Id = 4, Title = "Логика и мышление", Description = "Задачи на логику", Category = "Логика", TimeLimitSeconds = 1200, IsPublished = false, AuthorId = 4, CreatedAt = new DateTime(2025, 2, 7, 0, 0, 0, DateTimeKind.Utc) },
                new Quiz { Id = 5, Title = "SQL для начинающих", Description = "Основы реляционных баз данных", Category = "Базы данных", TimeLimitSeconds = 700, IsPublished = true, AuthorId = 5, CreatedAt = new DateTime(2025, 2, 9, 0, 0, 0, DateTimeKind.Utc) }
            );

            mb.Entity<Question>().HasData(
                new Question { Id = 1, Text = "Какой тип данных используется для целых чисел в C#?", QuizId = 1, Points = 1, OrderIndex = 1 },
                new Question { Id = 2, Text = "Что означает ключевое слово 'var'?", QuizId = 1, Points = 1, OrderIndex = 2 },
                new Question { Id = 3, Text = "В каком году произошло Крещение Руси?", QuizId = 2, Points = 2, OrderIndex = 1 },
                new Question { Id = 4, Text = "Какая река самая длинная в мире?", QuizId = 3, Points = 1, OrderIndex = 1 },
                new Question { Id = 5, Text = "Что такое первичный ключ в SQL?", QuizId = 5, Points = 2, OrderIndex = 1 }
            );

            mb.Entity<AnswerOption>().HasData(
                new AnswerOption { Id = 1, QuestionId = 1, Text = "int", IsCorrect = true },
                new AnswerOption { Id = 2, QuestionId = 1, Text = "string", IsCorrect = false },
                new AnswerOption { Id = 3, QuestionId = 2, Text = "Неявное указание типа переменной", IsCorrect = true },
                new AnswerOption { Id = 4, QuestionId = 3, Text = "988 год", IsCorrect = true },
                new AnswerOption { Id = 5, QuestionId = 4, Text = "Амазонка", IsCorrect = true }
            );
        }
    }
}
