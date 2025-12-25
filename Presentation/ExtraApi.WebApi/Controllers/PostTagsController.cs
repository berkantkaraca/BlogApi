using AutoMapper;
using ExtraApi.Application.Mediator.Commands.PostTagCommands;
using ExtraApi.Application.Mediator.Queries.PostTagQueries;
using ExtraApi.Application.Mediator.Results.PostTagResults.QueryResults;
using ExtraApi.Validators.RequestModels.PostTags;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExtraApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostTagsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public PostTagsController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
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
        public async Task<IActionResult> CreatePostTag(CreatePostTagRequestModel model)
        {
            var command = _mapper.Map<CreatePostTagCommand>(model);
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetPostTag), new { id = result.Id }, result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdatePostTag(UpdatePostTagRequestModel model)
        {
            var command = _mapper.Map<UpdatePostTagCommand>(model);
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
