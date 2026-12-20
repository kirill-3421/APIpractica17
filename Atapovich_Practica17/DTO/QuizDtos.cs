namespace Atapovich_Practica17.DTO
{
    public record QuizDto(
    int Id,
    string Title,
    string Description,
    string Category,
    int TimeLimitSeconds,
    bool IsPublished,
    string AuthorName,
    int QuestionCount);

    public record QuizDetailsDto(
        int Id,
        string Title,
        string Description,
        string Category,
        int TimeLimitSeconds,
        bool IsPublished,
        int AuthorId,
        string AuthorName,
        IEnumerable<QuestionDto> Questions);

    public record CreateQuizDto(
        string Title,
        string Description,
        string Category,
        int TimeLimitSeconds,
        bool IsPublished,
        int AuthorId);

    public record UpdateQuizDto(
        string Title,
        string Description,
        string Category,
        int TimeLimitSeconds,
        bool IsPublished);
}
