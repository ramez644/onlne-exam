using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineExam.Features.Answers.Commands.SubmitExam;
using OnlineExam.Features.Answers.DTOs;
using OnlineExam.Features.Answers.Orchistrator;
using OnlineExam.Features.Answers.Queries.GetExamByIdQuery;
using OnlineExam.Features.Exams.AddExamOrchistraor;
using OnlineExam.Features.Exams.DTOs;

namespace OnlineExam.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExamsController : ControllerBase
    {
         
        private readonly IMediator _mediator;

        public ExamsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ✅ POST: api/exam/add
        [HttpPost("add")]
        public async Task<IActionResult> AddExam([FromBody] AddExamDto dto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var examId = await _mediator.Send(new AddExamOrchistrator(dto), cancellationToken);

            return Ok(new
            {
                Message = "Exam created successfully",
                ExamId = examId
            });
        }
    }

}
