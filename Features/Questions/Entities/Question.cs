using OnlineExam.Features.Exams.Entities;
using OnlineExam.Features.Options.Entities;

namespace OnlineExam.Features.Questions
{
    public class Question:BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Text { get; set; }

        public Guid ExamId { get; set; }
        public Exam Exam { get; set; }

        public bool AllowsMultiple { get; set; }
        public ICollection<Option> Options { get; set; } = new List<Option>();
    }
}
