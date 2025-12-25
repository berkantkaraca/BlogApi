using AutoMapper;
using ExtraApi.Application.Mediator.Commands.TagCommands;
using ExtraApi.Application.Mediator.Queries.TagQueries;
using ExtraApi.Application.Mediator.Results.TagResults.QueryResults;
using ExtraApi.Validators.RequestModels.Tags;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExtraApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public TagsController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> TagList()
        {
            List<GetTagQueryResult> values = await _mediator.Send(new GetTagQuery());
            return Ok(values);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTag(int id)
        {
            var value = await _mediator.Send(new GetTagByIdQuery(id));
            if (value == null)
                return NotFound();
            return Ok(value);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTag(CreateTagRequestModel model)
        {
            var command = _mapper.Map<CreateTagCommand>(model);
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetTag), new { id = result.Id }, result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateTag(UpdateTagRequestModel model)
        {
            var command = _mapper.Map<UpdateTagCommand>(model);
            var result = await _mediator.Send(command);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTag(int id)
        {
            await _mediator.Send(new RemoveTagCommand(id));
            return NoContent();
        }
    }
}
