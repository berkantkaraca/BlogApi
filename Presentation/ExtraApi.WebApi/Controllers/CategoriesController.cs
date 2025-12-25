using AutoMapper;
using ExtraApi.Application.Mediator.Commands.CategoryCommands;
using ExtraApi.Application.Mediator.Queries.CategoryQueries;
using ExtraApi.Application.Mediator.Results.CategoryResults.QueryResults;
using ExtraApi.Validators.RequestModels.Categories;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ExtraApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public CategoriesController(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> CategoryList()
        {
            List<GetCategoryQueryResult> values = await _mediator.Send(new GetCategoryQuery());
            return Ok(values);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            var value = await _mediator.Send(new GetCategoryByIdQuery(id));
            if (value == null)
                return NotFound();
            return Ok(value);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryRequestModel model)
        {
            var command = _mapper.Map<CreateCategoryCommand>(model);
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetCategory), new { id = result.Id }, result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryRequestModel model)
        {
            var command = _mapper.Map<UpdateCategoryCommand>(model);
            var result = await _mediator.Send(command);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            await _mediator.Send(new RemoveCategoryCommand(id));
            return NoContent();
        }
    }
}
