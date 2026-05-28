using WebApplication6.DTOs;

namespace WebApplication6.Services;

public interface IDbService
{
    Task<List<GetPatientsAndMoreDTO>> GetPatientsAsync(string? search);
    Task<int> PostBedAsync(PostBedDTO dto,string pesel);
}