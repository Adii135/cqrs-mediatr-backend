using MediatR;
using Microsoft.AspNetCore.Mvc;
using CqrsMediatRDemo.Features.Commands;
using CqrsMediatRDemo.Features.Queries;

namespace CqrsMediatRDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // ✅ 1. ADD – Create a new record
    // POST: /api/Products
    [HttpPost]
    public async Task<IActionResult> Create(CreateProductCommand command)
    {
        var productId = await _mediator.Send(command);
        return Ok(productId);
    }

    // ✅ 2. GET ALL – Fetch all records
    // GET: /api/Products
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _mediator.Send(new GetAllProductsQuery());
        return Ok(products);
    }

    // ✅ 3. GET BY ID / SEARCH BY ID – Fetch record by ID
    // GET: /api/Products/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _mediator.Send(new GetProductByIdQuery(id));

        if (product == null)
            return NotFound();

        return Ok(product);
    }

    // ✅ 4. UPDATE – Update existing record
    // PUT: /api/Products
    [HttpPut]
    public async Task<IActionResult> Update(UpdateProductCommand command)
    {
        var updated = await _mediator.Send(command);

        if (!updated)
            return NotFound("Product not found");

        return Ok("Product updated successfully");
    }

    // ✅ 5. DELETE – Delete record
    // DELETE: /api/Products/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _mediator.Send(new DeleteProductCommand(id));

        if (!deleted)
            return NotFound("Product not found");

        return Ok("Product deleted successfully");
    }
}