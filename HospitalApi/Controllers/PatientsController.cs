using HospitalApi.DTOs;
using HospitalApi.Exceptions;
using HospitalApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApi.Controllers;

[ApiController]
[Route("api/patients")]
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

    [HttpPost("{pesel}/bedassignments")]
    public async Task<IActionResult> AddBedAssignment(
        [FromRoute] string pesel,
        [FromBody] BedAssignmentPostDto dto)
    {
        try
        {
            var newId = await _dbService.AddBedAssignmentAsync(pesel, dto);
            return Created(string.Empty, new { id = newId });
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
