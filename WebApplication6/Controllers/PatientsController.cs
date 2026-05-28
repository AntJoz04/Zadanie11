using System.Reflection.Metadata;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication6.Data;
using WebApplication6.DTOs;
using WebApplication6.Exceptions;
using WebApplication6.Models;
using WebApplication6.Services;

namespace WebApplication6.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PatientsController : ControllerBase
{
    private readonly IDbService _dbService;
    public PatientsController(IDbService dbService)
        {
            _dbService = dbService;
        }

    [HttpGet]
    public async Task<IActionResult> GetPatients([FromQuery] string? search)
    {
       var result = await _dbService.GetPatientsAsync(search);
       return Ok(result);
    }

    [HttpPost]
    [Route("{pesel}/bedassignments")]
    public async Task<IActionResult> PostBed([FromBody] PostBedDTO dto, [FromRoute] string pesel)
    {
        //nie robie transakcji bo nie wydaje się potrzebna jako że zmieniamy tylko jedną encje
        try
        {
            var id = await _dbService.PostBedAsync(dto, pesel);
            return Created(string.Empty, new { assignmentId = id });
        }
        catch(NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
    
}