namespace kyokuquiz_backend.Models;

public class QuestionAnswer
{
    public string QuestionId { get; set; } = string.Empty;
    public string AnswerId { get; set; } = string.Empty;

    public Question Question { get; set; } = null!;
}
