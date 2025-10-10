namespace OnlineExam.Features.Answers.DTOs
{
    public class SubmitExamDto
    {
        public Guid StudentExamId { get; set; }
        public List<QuestionAnswerDto> Answers { get; set; } = new();
    }
}
