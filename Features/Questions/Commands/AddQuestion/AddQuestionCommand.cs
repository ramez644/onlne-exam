using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineExam.Features.Exams.Entities;
using OnlineExam.Features.Options.Entities;
using OnlineExam.Features.Questions.DTOs;
using OnlineExam.Infrastructure.Services;

namespace OnlineExam.Features.Questions.Commands.AddQuestion
{
    public record AddQuestionCommand(QuestionDto aqd):IRequest<Guid>;

    public class AddQuestionCommandHandler:IRequestHandler<AddQuestionCommand,Guid>
    {
        private readonly IRepository<Exam> _exrepo;
        private readonly IRepository<Question> _repo;
        private readonly IMediator _mediator;


        public AddQuestionCommandHandler(IRepository<Question> repo,IMediator mediator,IRepository<Exam>exrepo)
        {
            _exrepo= exrepo;
            _repo = repo;
            _mediator = mediator;
        }
        public async Task<Guid> Handle(AddQuestionCommand request, CancellationToken cancellationToken)
        {
            var dto = request.aqd;
            var exam = await _exrepo.GetByIdAsync(dto.ExamId);
            if (exam == null)
                throw new Exception("Exam not found.");

            var newQuestion = new Question
            {
                Text = dto.Text,
                AllowsMultiple = request.aqd.AllowsMultiple,
                Options = dto.Options.Select(o => new Option
                {
                    Text = o.Text,
                    IsCorrect = o.IsCorrect
                }).ToList()
            };

            exam.Questions.Add(newQuestion);
            await _repo.AddAsync(newQuestion);
            await _repo.SaveChanges();
            await _exrepo.UpdateAsync(exam);

            return newQuestion.Id;
        }

    }


}
    
