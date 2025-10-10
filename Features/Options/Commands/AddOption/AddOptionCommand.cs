using MediatR;
using OnlineExam.Features.Exams.Entities;
using OnlineExam.Features.Options.DTOs;
using OnlineExam.Features.Options.Entities;
using OnlineExam.Features.Questions;
using OnlineExam.Infrastructure.Services;

namespace OnlineExam.Features.Options.Commands.AddOption
{
    public record AddOptionCommand(OptionDto aod):IRequest<Guid>;

    public class AddOptionCommandHandler : IRequestHandler<AddOptionCommand, Guid>
    {
        private readonly IMediator _mediator;

        private readonly IRepository<Option> _repo;
        private readonly IRepository<Question>_qrepo;


        public AddOptionCommandHandler(IMediator mediator,IRepository<Option>repo,IRepository<Question>qrepo)
        {
            _qrepo = qrepo;
            _mediator = mediator;
            _repo = repo;
        }
        public async Task<Guid> Handle (AddOptionCommand request,CancellationToken cancellationToken)
        {
            var dto= request.aod;
            var question = await _qrepo.GetByIdAsync(dto.QuestionId);
            if (question == null)
                throw new Exception("Question not found.");

            var newOption = new Option
            {
                Text = dto.Text,
                IsCorrect = dto.IsCorrect,
                QuestionId = dto.QuestionId
            };

            question.Options.Add(newOption);
            await _qrepo.UpdateAsync(question);
            await _qrepo.SaveChanges();

            return newOption.Id;

        }

    }
  
    
}
