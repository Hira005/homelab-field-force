using HomeLab.Api.Dtos;
using HomeLab.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HomeLab.Api.Controllers;

[ApiController]
[Route("api/customers")]
[Authorize(Roles = "admin,planner")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customers;

    public CustomersController(ICustomerService customers)
    {
        _customers = customers;
    }

    /// <summary>List customers. Use ?search= to filter by name or phone.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerDto>>> GetAll([FromQuery] string? search)
    {
        return Ok(await _customers.GetAllAsync(search));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerDto>> Get(int id)
    {
        return Ok(await _customers.GetAsync(id));
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create(CustomerRequest request)
    {
        var created = await _customers.CreateAsync(request);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CustomerDto>> Update(int id, CustomerRequest request)
    {
        return Ok(await _customers.UpdateAsync(id, request));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _customers.DeleteAsync(id);
        return NoContent();
    }
}
