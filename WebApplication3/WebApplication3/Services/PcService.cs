using Microsoft.EntityFrameworkCore;
using WebApplication3.Data;
using WebApplication3.DTOs;
using WebApplication3.Entities;
using WebApplication3.Exceptions;
namespace WebApplication3.Services;


public class PcService : IPcService
{
    private readonly AppDbContext _dbContext;
    
    public PcService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<GetPcsDto>> GetAllPcsAsync()
    {
        return await _dbContext.Pcs.Select(pc => new GetPcsDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        }).ToListAsync();
    }

    public async Task<GetPcComponentsDto?> GetPcComponentsByIdAsync(int id)
    {
        var pc = await _dbContext.Pcs.Where(p => p.Id == id).Select(pc => new GetPcComponentsDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Components = pc.PCComponents.Select(pc => new GetPcComponentInnerDto
            {
                Amount = pc.Amount,
                Component = new GetComponentsDto
                {
                    Code = pc.Component.Code,
                    Name = pc.Component.Name,
                    Description = pc.Component.Description,
                    Manufacturer = new GetComponentManufacturersDto
                    {
                        Id = pc.Component.Manufacturer.Id,
                        Abbreviation = pc.Component.Manufacturer.Abbreviation,
                        FullName = pc.Component.Manufacturer.FullName,
                        FoundationDate = pc.Component.Manufacturer.FoundationDate
                    },
                    Type = new GetComponentTypesDto
                    {
                        Id = pc.Component.Type.Id,
                        Abbreviation = pc.Component.Type.Abbreviation,
                        Name = pc.Component.Type.Name
                    }
                }
            }).ToList()
        }).FirstOrDefaultAsync();
        
        if (pc == null) throw new NotFoundException();
        
        return pc;
    }

    public async Task<GetPcsDto> CreatePcAsync(CreatePcDto request)
    {

        var pc = new PC
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt,
            Stock = request.Stock
        };
        
        _dbContext.Pcs.Add(pc);
        await _dbContext.SaveChangesAsync();

        return new GetPcsDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task UpdatePcAsync(int id, UpdatePcDto request)
    {
        var pc = await _dbContext.Pcs.FirstOrDefaultAsync(p => p.Id == id);
        if (pc == null) throw new NotFoundException("PC not found");
        
        pc.Name = request.Name;
        pc.Weight = request.Weight;
        pc.Warranty = request.Warranty;
        pc.CreatedAt = request.CreatedAt;
        pc.Stock = request.Stock;
        
        await  _dbContext.SaveChangesAsync();
        
    }

    public async Task DeletePcAsync(int id)
    {
       await _dbContext.PCComponents.Where(pc => pc.PCId == id).ExecuteDeleteAsync();
       
       var affectedRows = await _dbContext.Pcs.Where(p => p.Id == id).ExecuteDeleteAsync();

       if (affectedRows == 0)
       {
           throw new NotFoundException();
       }
    }
    
}