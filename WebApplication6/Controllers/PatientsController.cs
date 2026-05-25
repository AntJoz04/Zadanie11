using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication6.Data;
using WebApplication6.DTOs;
using WebApplication6.Models;

namespace WebApplication6.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PatientsController : ControllerBase
{
    private readonly DbfirstContext _dbcontext;
    public PatientsController(DbfirstContext dbcontext)
        {
        _dbcontext = dbcontext;
        }

    [HttpGet]
    public async Task<IActionResult> GetPatients([FromQuery] string? search)
    {
        var result = await _dbcontext.Patients
            .Where(p => search == null || p.FirstName.Contains(search) || p.LastName.Contains(search))
            .Select(p => new GetPatientsAndMoreDTO()
            {
                Pesel =  p.Pesel,
                Firstname = p.FirstName,
                Lastname = p.LastName,
                Age = p.Age,
                Sex = p.Sex ? "Male" : "Female",
                Admissions = p.Admissions.Select(a => new GetAdmissionDTO()
                {
                    AdmissionDate = a.AdmissionDate,
                    DischargeDate = a.DischargeDate,
                    Id = a.Id,
                    Ward = new GetWardDto()
                    {
                        Id = a.Ward.Id,
                        Name=a.Ward.Name,
                        Description = a.Ward.Description
                    }
                }).ToList(),
                BedAssignments = p.BedAssignments.Select(b => new GetBedAssignmentsDTO()
                {
                    Id = b.Id,
                    From = b.From,
                    To = b.To,
                    Bed = new GetBedDTO()
                    {
                        Id = b.Bed.Id,
                        BedType = new GetBedTypeDTO()
                        {
                            Id = b.Bed.BedType.Id,
                            Name = b.Bed.BedType.Name,
                            Description = b.Bed.BedType.Description
                        },
                        Room = new GetRoomDto()
                        {
                            Id = b.Bed.Room.Id,
                            HasTV = b.Bed.Room.HasTv,
                            Ward = new GetWardDto()
                            {
                                Id =  b.Bed.Room.Ward.Id,
                                Name = b.Bed.Room.Ward.Name,
                                Description = b.Bed.Room.Ward.Description
                            }
                        }
                    }
                }).ToList(),
            })
            .ToListAsync();
        
        return Ok(result);
    }

    [HttpPost]
    [Route("{pesel}/bedassignments")]
    public async Task<IActionResult> PostBed([FromBody] PostBedDTO dto, [FromRoute] string pesel)
    {
        var anyPatient = await _dbcontext.Patients.FirstOrDefaultAsync(p=> p.Pesel==pesel);
        if (anyPatient == null)
        {
            return NotFound($"Patient with that PESEL: {pesel} NOT FOUND");
        }

        var anyWard = await _dbcontext.Wards.FirstOrDefaultAsync(w => w.Name == dto.Ward);
        if (anyWard == null)
        {
            return NotFound($"WARD with that Name: {dto.Ward} NOT FOUND");
        }
        var anyBedType = await _dbcontext.BedTypes.FirstOrDefaultAsync(bt=> bt.Name==dto.BedType);
        if (anyBedType == null)
        {
            return NotFound($"Bed TYpe with that name : {dto.BedType} NOT FOUND");
        }

        var theBed = await _dbcontext.Beds
            .Where(b =>
                b.BedType.Name == dto.BedType &&
                b.Room.Ward.Name == dto.Ward &&
                !b.BedAssignments.Any(ba =>
                    (dto.To == null || ba.From < dto.To) &&
                    ba.To == null || dto.From < ba.To))
            .FirstOrDefaultAsync();
        if (theBed == null)
        {
            return NotFound($"No bed aviable for you ");
        }

        var assignment = new BedAssignment()
        {
            PatientPesel = pesel,
            BedId = theBed.Id,
            From = dto.From,
            To = dto.To,
        };
        _dbcontext.BedAssignments.Add(assignment);
        await _dbcontext.SaveChangesAsync();

        return Created(string.Empty, new
        {
            assignment.Id,
            bedId = theBed.Id,
        });

    }
    
}