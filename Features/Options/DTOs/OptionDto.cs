using OnlineExam.Features.Exams.Entities;
using OnlineExam.Features.Questions;

namespace OnlineExam.Features.Options.DTOs
{
    public class OptionDto
    {

        public Guid QuestionId { get; set; }
        public string Text { get; set; }
        public bool IsCorrect { get; set; }
    }
}
