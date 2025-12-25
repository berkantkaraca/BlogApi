using AutoMapper;
using ExtraApi.Application.Mediator.Commands.PostCommands;
using ExtraApi.Application.Mediator.Queries.PostQueries;
using ExtraApi.Application.Mediator.Results.PostResults.QueryResults;
using ExtraApi.Validators.RequestModels.Posts;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExtraApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public PostsController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> PostList()
        {
            List<GetPostQueryResult> values = await _mediator.Send(new GetPostQuery());
            return Ok(values);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPost(int id)
        {
            var value = await _mediator.Send(new GetPostByIdQuery(id));
            if (value == null)
                return NotFound();
            return Ok(value);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePost(CreatePostRequestModel model)
        {
            var command = _mapper.Map<CreatePostCommands>(model);
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetPost), new { id = result.Id }, result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdatePost(UpdatePostRequestModel model)
        {
            var command = _mapper.Map<UpdatePostCommands>(model);
            var result = await _mediator.Send(command);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePost(int id)
        {
            await _mediator.Send(new RemovePostCommands(id));
            return NoContent();
        }
    }
}
