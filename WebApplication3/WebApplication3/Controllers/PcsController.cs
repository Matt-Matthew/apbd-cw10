using Microsoft.AspNetCore.Mvc;
using WebApplication3.DTOs;
using WebApplication3.Services;
using WebApplication3.Exceptions;
namespace WebApplication3.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PcsController : ControllerBase
{
    private readonly IPcService _pcService;

    public PcsController(IPcService pcService)
    {
        _pcService = pcService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllPc()
    {
        var pcs = await _pcService.GetAllPcsAsync();
        return Ok(pcs);
    }

    [HttpGet("{id:int}/components")]
    public async Task<IActionResult> GetPcComponentsByIdAsync(int id)
    {
        try
        {
            var pcDetails = await _pcService.GetPcComponentsByIdAsync(id);
            return Ok(pcDetails);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreatePc([FromBody]CreatePcDto request)
    {
        var cratePc = await _pcService.CreatePcAsync(request);
        return Created($"/api/pcs/{cratePc.Id}",cratePc);
    }

    [Route("{id}")]
    [HttpPut]
    public async Task<IActionResult> UpdatePc(int id, [FromBody] UpdatePcDto request)
    {
        try
        {
            await _pcService.UpdatePcAsync(id, request);
            return Ok();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    [Route("{id}")]
    [HttpDelete]
    public async Task<IActionResult> DeletePc(int id)
    {
        try
        {
            await _pcService.DeletePcAsync(id);
            return NoContent();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
    
}