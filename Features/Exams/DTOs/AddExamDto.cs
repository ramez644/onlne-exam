using OnlineExam.Features.Questions.DTOs;

namespace OnlineExam.Features.Exams.DTOs
{
    public class AddExamDto
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = "";
        public TimeSpan Duration { get; set; }

        public List<QuestionDto> Questions { get; set; } = new();

    }
}
