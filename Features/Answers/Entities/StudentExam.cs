using OnlineExam.Features.Exams.Entities;

namespace OnlineExam.Features.Answers.Entities
{
    public class StudentExam : BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ExamId { get; set; }
        public Exam Exam { get; set; }

        public Guid StudentId { get; set; }
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public DateTime? SubmittedAt { get; set; }
        public int? Score { get; set; }

        public ICollection<StudentAnswer> Answers { get; set; } = new List<StudentAnswer>();


      
    } 
}
