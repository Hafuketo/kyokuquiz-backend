namespace kyokuquiz_backend.Models;

public class Question
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // term_to_meaning | image_to_name | name_to_image
    public string CorrectId { get; set; } = string.Empty;
    public int Grade { get; set; }

    public ICollection<QuestionAnswer> Answers { get; set; } = [];
}
