namespace OnlineExam.Features.Answers.DTOs
{
    public class QuestionAnswerDto
    {
        public Guid QuestionId { get; set; }
        public List<Guid> SelectedOptionIds { get; set; } = new();
    }
}
