using MediatR;
using OnlineExam.Features.Exams.Commands.AddExam;
using OnlineExam.Features.Exams.DTOs;
using OnlineExam.Features.Exams.Entities;
using OnlineExam.Features.Options.Commands.AddOption;
using OnlineExam.Features.Questions.Commands.AddQuestion;
using System.Reflection.Metadata.Ecma335;

namespace OnlineExam.Features.Exams.AddExamOrchistraor
{
    public record AddExamOrchistrator(AddExamDto aed) : IRequest<Guid>;
    public class AddExamOrchistratorHandler : IRequestHandler<AddExamOrchistrator, Guid>
    {
        private readonly IMediator _mediator;
        public AddExamOrchistratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<Guid> Handle(AddExamOrchistrator request, CancellationToken cancellationToken)
        {
            var examDto = request.aed;
            var examid = await _mediator.Send(new AddExamCommand(examDto), cancellationToken);

            foreach (var questiondto in examDto.Questions)
            {
                questiondto.ExamId = examid;

                var questionid = await _mediator.Send(new AddQuestionCommand(questiondto), cancellationToken);

                foreach (var optiondto in questiondto.Options)
                {
                    optiondto.QuestionId = questionid;
                    var optionid = await _mediator.Send(new AddOptionCommand(optiondto), cancellationToken);
                
                }
               

            }
            return examid;
        }
       
    } 
}
