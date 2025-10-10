using MediatR;
using OnlineExam.Features.Exams.DTOs;
using OnlineExam.Features.Exams.Entities;
using OnlineExam.Features.Options.Entities;
using OnlineExam.Infrastructure.Repositories;
using OnlineExam.Infrastructure.Services;
using System.Reflection.Metadata;

namespace OnlineExam.Features.Exams.Commands.AddExam
{
    public record AddExamCommand(AddExamDto aed) :IRequest<Guid>;


    public class AddExamCommandHandler : IRequestHandler<AddExamCommand, Guid>
    {
        private readonly IRepository<Exam> _exrepo;

        private readonly IMediator _mediator;

        public AddExamCommandHandler(IRepository<Exam> exrepo, IMediator mediator)
        {

            _exrepo = exrepo;
            _mediator = mediator;
        }

        public async Task<Guid> Handle(AddExamCommand request, CancellationToken cancellationToken)
        {

            var dto = request.aed;
            var newexam = new Features.Exams.Entities.Exam
            {
                Title = dto.Title,
                Duration = dto.Duration,
                //    Questions = dto.Questions.Select(q => new Question
                //    {
                //        Text = q.Text,
                //        Options = q.Options.Select(o => new Option
                //        {
                //            Text = o.Text,
                //            IsCorrect = o.IsCorrect
                //        }).ToList()
                //    }).ToList()
            };

            await _exrepo.AddAsync(newexam);
            await _exrepo.SaveChanges();


            return newexam.Id;
        }




    }
}
