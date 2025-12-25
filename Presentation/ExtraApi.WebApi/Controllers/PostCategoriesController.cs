using AutoMapper;
using ExtraApi.Application.Mediator.Commands.PostCategoryCommands;
using ExtraApi.Application.Mediator.Queries.PostCategoryQueries;
using ExtraApi.Application.Mediator.Results.PostCategoryResults.QueryResults;
using ExtraApi.Validators.RequestModels.PostCategories;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExtraApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostCategoriesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public PostCategoriesController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> PostCategoryList()
        {
            List<GetPostCategoryQueryResult> values = await _mediator.Send(new GetPostCategoryQuery());
            return Ok(values);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPostCategory(int id)
        {
            var value = await _mediator.Send(new GetPostCategoryByIdQuery(id));
            if (value == null)
                return NotFound();
            return Ok(value);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePostCategory(CreatePostCategoryRequestModel model)
        {
            var command = _mapper.Map<CreatePostCategoryCommand>(model);
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetPostCategory), new { id = result.Id }, result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdatePostCategory(UpdatePostCategoryRequestModel model)
        {
            var command = _mapper.Map<UpdatePostCategoryCommand>(model);
            var result = await _mediator.Send(command);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePostCategory(int id)
        {
            await _mediator.Send(new RemovePostCategoryCommand(id));
            return NoContent();
        }
    }
}
