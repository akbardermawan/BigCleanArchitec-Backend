using Application.Product.Commands.Create;
using Application.Product.Queries.GetAll;
using Application.Product.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Presentation.Contracts.Common;
using Presentation.Contracts.Requests;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateProductRequest request)
        {
            var result = await _mediator.Send(
                new CreateProductCommand(
                    request.Name,
                    request.Description,
                    request.Price
                )
            );

            if (!result.IsSuccess)
                return BadRequest(new ApiErrorResponse(result.Error!));

            return CreatedAtAction(nameof(GetById), new { id = result.Value }, null);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(
                new GetByIdProductQuery(id)
             );

            if (!result.IsSuccess)
                return NotFound(new ApiErrorResponse(result.Error!));

            return Ok(result.Value);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {

            var result = await _mediator.Send(
                new GetAllProductsQuery()
             );

            if (!result.IsSuccess)
                return BadRequest(new ApiErrorResponse(result.Error!));

            return Ok(result.Value);
        }

    }
}
