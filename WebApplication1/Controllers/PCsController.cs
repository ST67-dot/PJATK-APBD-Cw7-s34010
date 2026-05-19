using kolokwium.Exceptions;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTOs;
using WebApplication1.Services;

namespace WebApplication1.Controllers;


[ApiController]
[Route("api/pcs")]
public class PCsController(IPCsService service) : ControllerBase {

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) {
        return Ok(await service.GetAllAsync(cancellationToken));
    }
    [HttpGet("{id:int}/components")]
    public async Task<IActionResult> GetById([FromRoute]int id,CancellationToken cancellationToken) {
        try {
            return Ok(await service.GetByIdAsync(id, cancellationToken));
        }
        catch (NotSupportedException e) {
            return NotFound(e.Message);
        }
    }
    [HttpPost]
    public async Task<IActionResult> Add([FromBody] CreatePCsRequestDto dto, CancellationToken cancellationToken) {
        var pc = await service.AddAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = pc.Id }, pc);
    }
    [HttpPut("{id:int}")]
    
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdatePCsRequestDto request,
        CancellationToken cancellationToken) {
        try
        {
            await service.UpdateAsync(id, request, cancellationToken);
            return NoContent();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
    
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute]int id, CancellationToken cancellationToken) {
        try
        {
            await service.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}