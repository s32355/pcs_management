using Microsoft.AspNetCore.Mvc;
using pcs_management.Entities;
using pcs_management.Services;

namespace pcs_management.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PCsController : ControllerBase
{
    private readonly IPCsService _pCsService;

    public PCsController(IPCsService pCsService)
    {
        _pCsService = pCsService;
    }
    
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _pCsService.GetPCs());
    }

    [HttpGet("{id:int}/components")]
    public async Task<IActionResult> GetComponents(int id)
    {
        try
        {
            var components = await _pCsService.GetComponentsByPcId(id);
            return Ok(components);
        }
        catch (ArgumentException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreatePc([FromBody] PayloadPc payloadPc)
    {
        var pc = await _pCsService.CreatePc(payloadPc);
        
        return CreatedAtAction(nameof(Get), new { id = pc.Id }, pc);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePc(int id, [FromBody] PayloadPc payloadPc)
    {
        try
        {
            var pc = await _pCsService.UpdatePc(id, payloadPc);
            
            return Ok(pc);
        }
        catch (ArgumentException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePc(int id)
    {
        try
        {
            await _pCsService.DeletePc(id);
            return NoContent();
        }
        catch (ArgumentException e)
        {
            return NotFound(e.Message);
        }
    }
}