using AutoMapper;
using ExtraApi.Application.Mediator.Commands.CommentCommands;
using ExtraApi.Application.Mediator.Queries.CommentQueries;
using ExtraApi.Application.Mediator.Results.CommentResults.QueryResults;
using ExtraApi.Validators.RequestModels.Comments;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExtraApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public CommentsController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> CommentList()
        {
            List<GetCommentQueryResult> values = await _mediator.Send(new GetCommentQuery());
            return Ok(values);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetComment(int id)
        {
            var value = await _mediator.Send(new GetCommentByIdQuery(id));
            if (value == null)
                return NotFound();
            return Ok(value);
        }

        [HttpPost]
        public async Task<IActionResult> CreateComment(CreateCommentRequestModel model)
        {
            var command = _mapper.Map<CreateCommentCommand>(model);
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetComment), new { id = result.Id }, result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateComment(UpdateCommentRequestModel model)
        {
            var command = _mapper.Map<UpdateCommentCommand>(model);
            var result = await _mediator.Send(command);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            await _mediator.Send(new RemoveCommentCommand(id));
            return NoContent();
        }
    }
}
