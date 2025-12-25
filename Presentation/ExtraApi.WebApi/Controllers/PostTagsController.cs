using ExtraApi.Application.Mediator.Commands.PostTagCommands;
using ExtraApi.Application.Mediator.Queries.PostTagQueries;
using ExtraApi.Application.Mediator.Results.PostTagResults.QueryResults;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExtraApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostTagsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PostTagsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> PostTagList()
        {
            List<GetPostTagQueryResult> values = await _mediator.Send(new GetPostTagQuery());
            return Ok(values);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPostTag(int id)
        {
            var value = await _mediator.Send(new GetPostTagByIdQuery(id));
            if (value == null)
                return NotFound();
            return Ok(value);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePostTag(CreatePostTagCommand command)
        {
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetPostTag), new { id = result.Id }, result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdatePostTag(UpdatePostTagCommand command)
        {
            var result = await _mediator.Send(command);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePostTag(int id)
        {
            await _mediator.Send(new RemovePostTagCommand(id));
            return NoContent();
        }
    }
}
