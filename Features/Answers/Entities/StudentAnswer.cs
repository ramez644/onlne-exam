namespace OnlineExam.Features.Answers.Entities
{
    public class StudentAnswer : BaseEntity
    {
        public Guid Id { get; set; }

        public Guid StudentExamId { get; set; }
        public StudentExam StudentExam { get; set; }
        public Guid QuestionId { get; set; }
        public Guid SelectedOptionId { get; set; }

        public bool IsCorrect { get; set; } 
    }
}
