using ForumApp.Data;
using System.ComponentModel.DataAnnotations;

namespace ForumApp.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название проекта")]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime StartDate { get; set; } = DateTime.Today;
        public DateTime? EndDate { get; set; }

        public string? OwnerId { get; set; }
        public ApplicationUser? Owner { get; set; }

        public List<ProjectTask> Tasks { get; set; } = new();
    }
}