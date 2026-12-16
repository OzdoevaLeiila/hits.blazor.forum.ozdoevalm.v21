namespace ForumApp.Models
{
    public class Answer
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public string AuthorId { get; set; } = string.Empty;
        public int QuestionId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int Rating { get; set; } = 0;
        public bool IsAccepted { get; set; } = false;

        public Question? Question { get; set; }
    }
}
