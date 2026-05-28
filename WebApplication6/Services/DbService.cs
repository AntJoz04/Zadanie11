using Microsoft.EntityFrameworkCore;
using WebApplication6.Data;
using WebApplication6.DTOs;
using WebApplication6.Exceptions;
using WebApplication6.Models;

namespace WebApplication6.Services;

public class DbService:IDbService
{
    private readonly DbfirstContext _dbContext;

    public DbService(DbfirstContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<List<GetPatientsAndMoreDTO>> GetPatientsAsync(string? search)
    {
         return await _dbContext.Patients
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

         
    }

    public async Task<int> PostBedAsync(PostBedDTO dto,string pesel)
    {
        var patientExists = await _dbContext.Patients.AnyAsync(p => p.Pesel == pesel);
        if (!patientExists)
        {
            throw new NotFoundException($"patient with pesel: {pesel} not found");
        }

        var wardExists = await _dbContext.Wards.AnyAsync(w => w.Name == dto.Ward);
        if (!wardExists)
        {
            throw new NotFoundException($"ward with name: {dto.Ward} not found");
        }
        var bedTypeExists = await _dbContext.BedTypes.AnyAsync(bt => bt.Name == dto.BedType);
        if (!bedTypeExists)
        {
            throw new NotFoundException($"bedType with name: {dto.BedType} not found");
        }

        var theBed = await _dbContext.Beds
            .Where(b =>
                b.BedType.Name == dto.BedType && b.Room.Ward.Name == dto.Ward && !b.BedAssignments.Any(ba =>
                    (dto.To == null || ba.From < dto.To) && (ba.To == null && dto.From < ba.To)))
            .FirstOrDefaultAsync();
        if (theBed == null)
        {
            throw new NotFoundException($"theBed with name: {dto.BedType} not found");
        }

        var assignment = new BedAssignment()
        {
            PatientPesel = pesel,
            BedId = theBed.Id,
            From = dto.From,
            To = dto.To,
        };
        _dbContext.BedAssignments.Add(assignment);
        await _dbContext.SaveChangesAsync();
        return assignment.Id;
    }
}