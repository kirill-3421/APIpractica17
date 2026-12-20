namespace Atapovich_Practica17.DTO
{
    public record QuestionDto(
    int Id,
    string Text,
    int Points,
    int OrderIndex,
    IEnumerable<AnswerOptionDto> AnswerOptions);

    public record CreateQuestionDto(string Text, int Points, int OrderIndex, int QuizId);

    public record UpdateQuestionDto(string Text, int Points, int OrderIndex);
}
