using System.ComponentModel.DataAnnotations;

namespace ForumApp.Models
{
    public class Participant
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите имя участника")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Некорректный Email")]
        [StringLength(150)]
        public string? Email { get; set; }

        [StringLength(50)]
        public string Role { get; set; } = "Developer"; // Manager / Developer / Tester

        public List<ProjectTask> Tasks { get; set; } = new();
    }
}