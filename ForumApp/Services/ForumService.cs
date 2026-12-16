using ForumApp.Data;
using ForumApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ForumApp.Services
{
    public class ForumService
    {

        private readonly ApplicationDbContext db;

        public ForumService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public List<Question> GetQuestions(QuestionStatus? status = null, bool includeHidden = false, bool sortByRating = false)
        {
            var query = db.Questions.Include(q => q.Answers).AsQueryable();

            if (!includeHidden)
            {
                query = query.Where(q => q.Status != QuestionStatus.Hidden);
            }

            if (status.HasValue)
            {
                query = query.Where(q => q.Status == status.Value);
            }

            if (sortByRating)
            {
                return query.OrderByDescending(q => q.Rating).ToList();
            }

            return query.OrderByDescending(q => q.CreatedAt).ToList();
        }

        public Question? GetQuestion(int id)
        {
            return db.Questions
                .Include(q => q.Answers)
                .FirstOrDefault(q => q.Id == id);
        }

        public Question AddQuestion(string title, string description, string authorId)
        {
            var question = new Question
            {
                Title = title,
                Description = description,
                AuthorId = authorId,
                CreatedAt = DateTime.Now,
                Status = QuestionStatus.Open
            };

            db.Questions.Add(question);
            db.SaveChanges();
            return question;
        }

        public Answer AddAnswer(int questionId, string text, string authorId)
        {
            var answer = new Answer
            {
                QuestionId = questionId,
                Text = text,
                AuthorId = authorId,
                CreatedAt = DateTime.Now
            };

            db.Answers.Add(answer);
            db.SaveChanges();
            return answer;
        }

        public void RateQuestion(int questionId, int delta)
        {
            var question = db.Questions.FirstOrDefault(q => q.Id == questionId);
            if (question == null) return;

            question.Rating += delta;
            db.SaveChanges();
        }

        public void RateAnswer(int answerId, int delta)
        {
            var answer = db.Answers.FirstOrDefault(a => a.Id == answerId);
            if (answer == null) return;

            answer.Rating += delta;
            db.SaveChanges();
        }

        public void HideQuestion(int questionId)
        {
            var question = db.Questions.FirstOrDefault(q => q.Id == questionId);
            if (question == null) return;

            question.Status = QuestionStatus.Hidden;
            db.SaveChanges();
        }

        public void CloseQuestion(int questionId)
        {
            var question = db.Questions.FirstOrDefault(q => q.Id == questionId);
            if (question == null) return;

            question.Status = QuestionStatus.Closed;
            db.SaveChanges();
        }

        public void AcceptAnswer(int questionId, int answerId)
        {
            var answers = db.Answers.Where(a => a.QuestionId == questionId).ToList();

            foreach (var answer in answers)
            {
                answer.IsAccepted = (answer.Id == answerId);
            }

            var question = db.Questions.FirstOrDefault(q => q.Id == questionId);
            if (question != null)
            {
                question.Status = QuestionStatus.Closed;
            }

            db.SaveChanges();
        }

        public string GetAuthorName(string authorId)
        {
            var user = db.Users.FirstOrDefault(u => u.Id == authorId);
            if (user == null) return "Неизвестно";

            if (string.IsNullOrEmpty(user.UserName))
            {
                return user.Email ?? "Неизвестно";
            }

            return user.UserName;
        }

        public void DeleteQuestion(int questionId)
        {
            var question = db.Questions
                .Include(q => q.Answers)
                .FirstOrDefault(q => q.Id == questionId);

            if (question == null) return;

            db.Answers.RemoveRange(question.Answers);

            db.Questions.Remove(question);

            db.SaveChanges();
        }

        public List<Question> GetQuestionsByAuthor(string authorId, QuestionStatus? status = null, bool sortByRating = false)
        {
            var query = db.Questions
                .Include(q => q.Answers)
                .Where(q => q.AuthorId == authorId)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(q => q.Status == status.Value);
            }

            if (sortByRating)
            {
                return query.OrderByDescending(q => q.Rating).ToList();
            }

            return query.OrderByDescending(q => q.CreatedAt).ToList();
        }

        public void UpdateQuestion(int questionId, string title, string description)
        {
            var question = db.Questions.FirstOrDefault(q => q.Id == questionId);
            if (question == null) return;

            question.Title = title;
            question.Description = description;
            db.SaveChanges();
        }

        public void IncrementViews(int questionId)
        {
            var question = db.Questions.FirstOrDefault(q => q.Id == questionId);
            if (question == null) return;

            question.Views++;
            db.SaveChanges();
        }

    }
}
