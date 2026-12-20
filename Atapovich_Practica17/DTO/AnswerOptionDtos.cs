namespace Atapovich_Practica17.DTO
{
    public record AnswerOptionDto(int Id, string Text, bool IsCorrect);

    public record CreateAnswerOptionDto(string Text, bool IsCorrect, int QuestionId);

    public record UpdateAnswerOptionDto(string Text, bool IsCorrect);
}
