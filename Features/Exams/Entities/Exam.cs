using OnlineExam.Features.Questions;


namespace OnlineExam.Features.Exams.Entities
{
    public class Exam:BaseEntity
    {

        public Guid Id { get; set; }
        public string Title { get; set; } = "";
        public TimeSpan Duration { get; set; }
    
        public List<Question> Questions { get; set; } = new();


    }
}
