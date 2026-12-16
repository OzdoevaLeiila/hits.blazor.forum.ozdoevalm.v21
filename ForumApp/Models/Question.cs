namespace ForumApp.Models
{
    public class Question
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string AuthorId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public QuestionStatus Status { get; set; } = QuestionStatus.Open;
        public int Rating { get; set; } = 0;
        public int Views { get; set; } = 0;

        public List<Answer> Answers { get; set; } = new();
    }
}
