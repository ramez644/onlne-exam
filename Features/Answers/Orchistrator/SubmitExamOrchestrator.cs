using MediatR;
using OnlineExam.Features.Answers.Commands.SubmitExam;
using OnlineExam.Features.Answers.DTOs;
using OnlineExam.Features.Answers.Queries.GetExamByIdQuery;

namespace OnlineExam.Features.Answers.Orchistrator
{

    public record SubmitExamOrchestrator(SubmitExamDto Dto) : IRequest<int>;

    public class SubmitExamOrchestratorHandler : IRequestHandler<SubmitExamOrchestrator, int>
    {
        private readonly IMediator _mediator;

        public SubmitExamOrchestratorHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<int> Handle(SubmitExamOrchestrator request, CancellationToken cancellationToken)
        {
            var dto = request.Dto;
            
            var exam = await _mediator.Send(new GetExamByIdQuery(dto.StudentExamId), cancellationToken);

            if (exam == null)
                throw new Exception("Exam not found before submission.");

            

            var score = await _mediator.Send(new SubmitExamCommand(dto), cancellationToken);

          
            return score;
        }
    }
}
