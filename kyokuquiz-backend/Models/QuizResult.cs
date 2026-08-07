namespace kyokuquiz_backend.Models;

public class QuizResult
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string QuestionId { get; set; } = string.Empty;
    public bool Correct { get; set; }
    public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
}
