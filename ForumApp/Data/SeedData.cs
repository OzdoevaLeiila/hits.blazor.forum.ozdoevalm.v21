using ForumApp.Models;
using Microsoft.AspNetCore.Identity;

namespace ForumApp.Data;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        // Роль Admin
        if (!roleManager.RoleExistsAsync("Admin").Result)
        {
            roleManager.CreateAsync(new IdentityRole("Admin")).Wait();
        }

        string adminEmail = "admin@project.local";
        string adminPassword = "Admin123!";

        var admin = userManager.FindByEmailAsync(adminEmail).Result;

        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var result = userManager.CreateAsync(admin, adminPassword).Result;
            if (result.Succeeded)
            {
                userManager.AddToRoleAsync(admin, "Admin").Wait();
            }
        }
        else if (!userManager.IsInRoleAsync(admin, "Admin").Result)
        {
            userManager.AddToRoleAsync(admin, "Admin").Wait();
        }

        // Демо-данные (только если БД пустая)
        if (!context.Projects.Any())
        {
            var participants = new List<Participant>
            {
                new() { FullName = "Иван Иванов", Email = "ivan@project.local", Role = "Developer" },
                new() { FullName = "Мария Петрова", Email = "maria@project.local", Role = "Manager" },
                new() { FullName = "Петр Сидоров", Email = "petr@project.local", Role = "Tester" }
            };
            context.Participants.AddRange(participants);
            context.SaveChanges();

            var p1 = new Project
            {
                Name = "Разработка CRM-системы",
                Description = "Внутренняя система управления клиентами и сделками",
                StartDate = DateTime.Today.AddDays(-14),
                EndDate = DateTime.Today.AddMonths(2),
                OwnerId = admin.Id
            };
            var p2 = new Project
            {
                Name = "Мобильное приложение доставки",
                Description = "iOS/Android приложение для заказа еды",
                StartDate = DateTime.Today.AddDays(-5),
                EndDate = DateTime.Today.AddMonths(3),
                OwnerId = admin.Id
            };
            context.Projects.AddRange(p1, p2);
            context.SaveChanges();

            context.ProjectTasks.AddRange(
                new ProjectTask
                {
                    Title = "Спроектировать схему БД",
                    Description = "Таблицы клиентов, сделок, задач",
                    ProjectId = p1.Id,
                    ParticipantId = participants[0].Id,
                    AuthorId = admin.Id,
                    Status = ProjectTaskStatus.Done,
                    Priority = 5,
                    DueDate = DateTime.Today.AddDays(-3),
                    CreatedAt = DateTime.Now.AddDays(-10)
                },
                new ProjectTask
                {
                    Title = "Реализовать CRUD проектов",
                    Description = "Страницы списка и редактирования проектов",
                    ProjectId = p1.Id,
                    ParticipantId = participants[0].Id,
                    AuthorId = admin.Id,
                    Status = ProjectTaskStatus.InProgress,
                    Priority = 4,
                    DueDate = DateTime.Today.AddDays(4),
                    CreatedAt = DateTime.Now.AddDays(-5)
                },
                new ProjectTask
                {
                    Title = "Настроить онлайн-обновления (SignalR)",
                    Description = "Уведомления о смене статуса задач",
                    ProjectId = p1.Id,
                    ParticipantId = participants[1].Id,
                    AuthorId = admin.Id,
                    Status = ProjectTaskStatus.New,
                    Priority = 3,
                    DueDate = DateTime.Today.AddDays(10),
                    CreatedAt = DateTime.Now.AddDays(-2)
                },
                new ProjectTask
                {
                    Title = "Прототип экрана авторизации",
                    Description = "Дизайн и вёрстка",
                    ProjectId = p2.Id,
                    ParticipantId = participants[2].Id,
                    AuthorId = admin.Id,
                    Status = ProjectTaskStatus.InProgress,
                    Priority = 4,
                    DueDate = DateTime.Today.AddDays(7),
                    CreatedAt = DateTime.Now.AddDays(-1)
                }
            );
            context.SaveChanges();
        }
    }
}