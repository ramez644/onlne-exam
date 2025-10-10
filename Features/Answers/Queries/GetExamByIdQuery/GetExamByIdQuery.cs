using MediatR;
using Microsoft.AspNetCore.Razor.TagHelpers;
using OnlineExam.Features.Exams.Entities;
using OnlineExam.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace OnlineExam.Features.Answers.Queries.GetExamByIdQuery
{
    public record GetExamByIdQuery(Guid ExamId) : IRequest<Exam>;


    public class GetExamByIdQueryHandler : IRequestHandler<GetExamByIdQuery, Exam>
    {
        private readonly IRepository<Exam> _examRepo;

        public GetExamByIdQueryHandler(IRepository<Exam> examRepo)
        {
            _examRepo = examRepo;
        }

        public async Task<Exam> Handle(GetExamByIdQuery request, CancellationToken cancellationToken)
        {
            var exam = await _examRepo.GetAll()
            .Include(e => e.Questions)
            .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(e => e.Id == request.ExamId, cancellationToken);

            if (exam == null)
                throw new KeyNotFoundException("Exam not found");

            return exam;
        }
    }
}
