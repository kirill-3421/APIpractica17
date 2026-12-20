using Atapovich_Practica17.Models;

namespace Atapovich_Practica17.DTO
{
    public static class MappingExtensions
    {
        // <summary>
        /// преобразовать пользователя в DTO
        /// </summary>
        public static UserDto ToDto(this User u) =>
            new(u.Id, u.FullName, u.Email, u.RegisteredAt);

        /// <summary>
        /// преобразовать квиз в краткий DTO
        /// </summary>
        public static QuizDto ToDto(this Quiz q) =>
            new(q.Id, q.Title, q.Description, q.Category, q.TimeLimitSeconds,
                q.IsPublished, q.Author?.FullName ?? string.Empty, q.Questions?.Count ?? 0);

        /// <summary>
        /// преобразовать квиз в детальный DTO с вопросами
        /// </summary>
        public static QuizDetailsDto ToDetailsDto(this Quiz q) =>
            new(q.Id, q.Title, q.Description, q.Category, q.TimeLimitSeconds,
                q.IsPublished, q.AuthorId, q.Author?.FullName ?? string.Empty,
                q.Questions.Select(x => x.ToDto()));

        /// <summary>
        /// преобразовать вопрос в DTO
        /// </summary>
        public static QuestionDto ToDto(this Question q) =>
            new(q.Id, q.Text, q.Points, q.OrderIndex,
                q.AnswerOptions.Select(a => a.ToDto()));

        /// <summary>
        /// преобразовать вариант ответа в DTO
        /// </summary>
        public static AnswerOptionDto ToDto(this AnswerOption a) =>
            new(a.Id, a.Text, a.IsCorrect);

        // <summary>
        /// создать пользователя из DTO
        /// </summary>
        public static User ToEntity(this CreateUserDto d) =>
            new() { FullName = d.FullName, Email = d.Email };


        /// <summary>
        /// создать квиз из DTO
        /// </summary>
        public static Quiz ToEntity(this CreateQuizDto d) =>
            new()
            {
                Title = d.Title,
                Description = d.Description,
                Category = d.Category,
                TimeLimitSeconds = d.TimeLimitSeconds,
                IsPublished = d.IsPublished,
                AuthorId = d.AuthorId
            };

        /// <summary>
        /// создать вопрос из DTO
        /// </summary>
        public static Question ToEntity(this CreateQuestionDto d) =>
            new() { Text = d.Text, Points = d.Points, OrderIndex = d.OrderIndex, QuizId = d.QuizId };

        /// <summary>
        /// создать вариант ответа из DTO
        /// </summary>
        public static AnswerOption ToEntity(this CreateAnswerOptionDto d) =>
            new() { Text = d.Text, IsCorrect = d.IsCorrect, QuestionId = d.QuestionId };
    }
}
