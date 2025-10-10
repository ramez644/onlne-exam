using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineExam.Features.Answers.DTOs;
using OnlineExam.Features.Answers.Entities;
using OnlineExam.Features.Exams.Entities;
using OnlineExam.Infrastructure.Services;

namespace OnlineExam.Features.Answers.Commands.SubmitExam
{
    public record SubmitExamCommand(SubmitExamDto sued) :IRequest<int>;
    
    public class SubmitExamCommandHandler:IRequestHandler<SubmitExamCommand,int>
    {
        private readonly IRepository<Exam> _exrepo;
        private readonly IRepository<StudentExam> _repo;

        public SubmitExamCommandHandler(IRepository<Exam>exrepo,IRepository<StudentExam>repo)
        {
            _exrepo = exrepo;
            _repo = repo;
        }

        public async Task<int> Handle(SubmitExamCommand request, CancellationToken cancellationToken)
        {
            var dto = request.sued;

            var studentExam = await _repo.GetByIdAsync(dto.StudentExamId);
            if (studentExam == null)
                throw new Exception("Student exam not found.");

             studentExam = await _repo.Query()
                .Include(se => se.Exam)
                    .ThenInclude(e => e.Questions)
                        .ThenInclude(q => q.Options)
                .FirstOrDefaultAsync(se => se.Id == dto.StudentExamId);

            if (studentExam == null)
                throw new Exception("Student exam not found.");
            var exam = await _exrepo.GetByIdAsync(studentExam.ExamId);
         exam = studentExam.Exam;
            if (exam == null)
                throw new Exception("Exam not found.");

            int score = 0;

            foreach (var answer in dto.Answers)
            {
                var question = exam.Questions.FirstOrDefault(q => q.Id == answer.QuestionId);
                if (question == null)
                    throw new Exception($"Question with ID {answer.QuestionId} not found in exam.");

                // Get correct option IDs
                var correctOptionIds = question.Options
                    .Where(o => o.IsCorrect)
                    .Select(o => o.Id)
                    .OrderBy(id => id)
                    .ToList();

                // Get selected option IDs
                var selectedOptionIds = answer.SelectedOptionIds
                    .OrderBy(id => id)
                    .ToList();

                // Compare both sets for equality
                bool isCorrect = correctOptionIds.SequenceEqual(selectedOptionIds);
                if (isCorrect)
                    score++;

                // Save all selected options for this question
                foreach (var optionId in selectedOptionIds)
                {
                    studentExam.Answers.Add(new StudentAnswer
                    {
                        QuestionId = answer.QuestionId,
                        SelectedOptionId = optionId
                    });
                }
            }

            studentExam.Score = score;
            studentExam.SubmittedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(studentExam);
            await _repo.SaveChanges();
            return score;
        }
    }
}
