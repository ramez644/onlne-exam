using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineExam.Features.Answers.DTOs;
using OnlineExam.Features.Answers.Orchistrator;
using OnlineExam.Features.Answers.Queries.GetExamByIdQuery;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineExam.Features.Answers.Commands.SubmitExam;
using OnlineExam.Features.Answers.Queries.GetExamByIdQuery;
using OnlineExam.Features.Answers.Commands.StartExam;

namespace OnlineExam.Features.Answers;

[Route("api/[controller]")]
[ApiController]
public class AnswerController : ControllerBase
{



    private readonly IMediator _mediator;

    public AnswerController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpPost("start")]
    public async Task<IActionResult> StartExam(StartExamDto dto, CancellationToken cancellationToken)
    {
        var studentExamId = await _mediator.Send(new StartExamCommand(dto), cancellationToken);
        return Ok(new { StudentExamId = studentExamId });
    }


    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetExamById(Guid id, CancellationToken cancellationToken)
    {
        var exam = await _mediator.Send(new GetExamByIdQuery(id), cancellationToken);

        if (exam == null)
            return NotFound(new { Message = "Exam not found" });

        return Ok(exam);
    }

    [HttpPost("submit")]
    public async Task<IActionResult> SubmitExam([FromBody] SubmitExamDto dto)
    {
        var score = await _mediator.Send(new SubmitExamCommand(dto));
        return Ok(score);
    }
}