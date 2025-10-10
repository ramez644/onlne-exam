using OnlineExam.Features.Options.DTOs;

namespace OnlineExam.Features.Questions.DTOs
{
    public class QuestionDto
    {
        public Guid ExamId { get; set; }  
        public string Text { get; set; } = string.Empty;
        public bool AllowsMultiple { get; set; }
        public List<OptionDto> Options { get; set; } = new();
    }
}
