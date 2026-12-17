using Microsoft.AspNetCore.SignalR;
using ForumApp.Hubs;
using ForumApp.Data;
using ForumApp.Models;
using Microsoft.EntityFrameworkCore;


namespace ForumApp.Services
{
    public class ProjectService
    {
        private readonly ApplicationDbContext db;
        private readonly IHubContext<ProjectHub> hub;

        public ProjectService(ApplicationDbContext db, IHubContext<ProjectHub> hub)
        {
            this.db = db;
            this.hub = hub;
        }

        // ===== ПРОЕКТЫ =====
        public List<Project> GetProjects(bool includeTasks = true)
        {
            var query = db.Projects.AsQueryable();
            if (includeTasks)
                query = query.Include(p => p.Tasks);

            return query.OrderByDescending(p => p.StartDate).ToList();
        }

        public Project? GetProject(int id)
        {
            return db.Projects
                .Include(p => p.Tasks)
                .ThenInclude(t => t.Participant)
                .FirstOrDefault(p => p.Id == id);
        }

        public Project AddProject(string name, string description, DateTime startDate, DateTime? endDate, string? ownerId)
        {
            var project = new Project
            {
                Name = name,
                Description = description,
                StartDate = startDate,
                EndDate = endDate,
                OwnerId = ownerId
            };
            db.Projects.Add(project);
            db.SaveChanges();
            return project;
        }

        public void UpdateProject(int id, string name, string description, DateTime startDate, DateTime? endDate)
        {
            var p = db.Projects.FirstOrDefault(x => x.Id == id);
            if (p == null) return;
            p.Name = name;
            p.Description = description;
            p.StartDate = startDate;
            p.EndDate = endDate;
            db.SaveChanges();
        }

        public void DeleteProject(int id)
        {
            var p = db.Projects.Include(x => x.Tasks).FirstOrDefault(x => x.Id == id);
            if (p == null) return;
            db.Projects.Remove(p);
            db.SaveChanges();
        }

        // ===== УЧАСТНИКИ =====
        public List<Participant> GetParticipants()
        {
            return db.Participants.OrderBy(p => p.FullName).ToList();
        }

        public Participant AddParticipant(string fullName, string? email, string role)
        {
            var p = new Participant { FullName = fullName, Email = email, Role = role };
            db.Participants.Add(p);
            db.SaveChanges();
            return p;
        }

        public void DeleteParticipant(int id)
        {
            var p = db.Participants.FirstOrDefault(x => x.Id == id);
            if (p == null) return;
            db.Participants.Remove(p);
            db.SaveChanges();
        }

        // ===== ЗАДАЧИ =====
        public List<ProjectTask> GetTasks(ProjectTaskStatus? status = null, int? projectId = null)
        {
            var query = db.ProjectTasks
                .Include(t => t.Project)
                .Include(t => t.Participant)
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(t => t.Status == status.Value);

            if (projectId.HasValue)
                query = query.Where(t => t.ProjectId == projectId.Value);

            return query.OrderByDescending(t => t.Priority).ThenBy(t => t.DueDate).ToList();
        }

        public ProjectTask? GetTask(int id)
        {
            return db.ProjectTasks
                .Include(t => t.Project)
                .Include(t => t.Participant)
                .FirstOrDefault(t => t.Id == id);
        }

        public ProjectTask AddTask(string title, string description, int projectId, int? participantId,
            ProjectTaskStatus status, int priority, DateTime? dueDate, string authorId)
        {
            var task = new ProjectTask
            {
                Title = title,
                Description = description,
                ProjectId = projectId,
                ParticipantId = participantId,
                Status = status,
                Priority = priority,
                DueDate = dueDate,
                AuthorId = authorId,
                CreatedAt = DateTime.Now
            };
            db.ProjectTasks.Add(task);
            db.SaveChanges();
            return task;
        }

        public void UpdateTask(int id, string title, string description, int projectId, int? participantId,
            ProjectTaskStatus status, int priority, DateTime? dueDate)
        {
            var t = db.ProjectTasks.FirstOrDefault(x => x.Id == id);
            if (t == null) return;
            t.Title = title;
            t.Description = description;
            t.ProjectId = projectId;
            t.ParticipantId = participantId;
            t.Status = status;
            t.Priority = priority;
            t.DueDate = dueDate;
            db.SaveChanges();
        }

        public void UpdateTaskStatus(int id, ProjectTaskStatus newStatus)
        {
            var t = db.ProjectTasks
                .Include(x => x.Project)
                .FirstOrDefault(x => x.Id == id);
            if (t == null) return;

            t.Status = newStatus;
            db.SaveChanges();

            // Отправляем событие всем подключённым клиентам
            var statusText = newStatus switch
            {
                ProjectTaskStatus.New => "Новая",
                ProjectTaskStatus.InProgress => "В работе",
                ProjectTaskStatus.Done => "Выполнено",
                _ => newStatus.ToString()
            };

            _ = hub.Clients.All.SendAsync(
                "TaskChanged",
                t.Project?.Name ?? "Проект",
                t.Title,
                statusText);
            }
        public void DeleteTask(int id)
        {
            var t = db.ProjectTasks.FirstOrDefault(x => x.Id == id);
            if (t == null) return;
            db.ProjectTasks.Remove(t);
            db.SaveChanges();
        }
    }
}