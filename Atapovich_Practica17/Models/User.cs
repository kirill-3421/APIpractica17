namespace Atapovich_Practica17.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

        public ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
    }
}
