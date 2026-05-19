namespace WebApplication3.Services;
using WebApplication3.DTOs;
public interface IPcService
{
    Task<List<GetPcsDto>> GetAllPcsAsync();
    Task<GetPcComponentsDto?> GetPcComponentsByIdAsync(int id);
    Task<GetPcsDto> CreatePcAsync(CreatePcDto request);
    Task UpdatePcAsync(int id, UpdatePcDto request);
    Task DeletePcAsync(int id);
}