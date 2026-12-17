using System.ComponentModel.DataAnnotations;

namespace ForumApp.Models
{
    public enum ProjectTaskStatus
    {
        New,        // Новая
        InProgress, // В работе
        Done        // Выполнена
    }

    public class ProjectTask
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название задачи")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public ProjectTaskStatus Status { get; set; } = ProjectTaskStatus.New;

        [Range(1, 5)]
        public int Priority { get; set; } = 3; // 1 - низкий, 5 - высокий

        public DateTime? DueDate { get; set; }

        public int ProjectId { get; set; }
        public Project? Project { get; set; }

        public int? ParticipantId { get; set; }
        public Participant? Participant { get; set; }

        public string AuthorId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}