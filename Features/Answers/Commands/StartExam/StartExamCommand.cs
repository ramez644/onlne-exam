using MediatR;
using OnlineExam.Features.Answers.DTOs;
using OnlineExam.Features.Answers.Entities;
using OnlineExam.Features.Exams.Entities;
using OnlineExam.Infrastructure.Services;

namespace OnlineExam.Features.Answers.Commands.StartExam
{
    public record StartExamCommand(StartExamDto sed) :IRequest<Guid>;
    
    public class AnswerExamCommandHandler : IRequestHandler<StartExamCommand, Guid>

    {
        private readonly IRepository<StudentExam> _repo;
        private readonly IRepository<Exam> _exrepo;

        public AnswerExamCommandHandler(IRepository<StudentExam>repo,IRepository<Exam>exrepo)
        {
            _exrepo = exrepo;
            _repo = repo;
        }


        public async Task<Guid> Handle (StartExamCommand record,CancellationToken cancellationToken)
        {
            var dto=record.sed;
            var exam= await _exrepo.GetByIdAsync(dto.ExamId);
            
            
            if(exam==null) 
            {
                throw new Exception("Exam not found");
            }
            var studentExam = new StudentExam
            {
                ExamId = dto.ExamId,
                StudentId = dto.StudentId,
                StartedAt = DateTime.UtcNow,
               Answers = new List<StudentAnswer>()
            };
            await _repo.AddAsync(studentExam);
            await _repo.SaveChanges();
            return studentExam.Id;

        }





    }

}
