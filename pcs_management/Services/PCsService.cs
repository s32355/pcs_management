using Microsoft.EntityFrameworkCore;
using pcs_management.data;
using pcs_management.Entities;

namespace pcs_management.Services;

public class PCsService : IPCsService
{
    private readonly AppDbContext _dbContext;
    
    public PCsService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<IEnumerable<PCDto>> GetPCs()
    {
        var pcs = await _dbContext.PCs
            .Select(pc => new PCDto()
            {
                Id = pc.Id, 
                Name = pc.Name, 
                Weight = pc.Weight, 
                Warranty = pc.Warranty, 
                CreatedAt = pc.CreatedAt, 
                Stock = pc.Stock
            })
            .ToListAsync();
        
        return pcs;
    }

    public async Task<PCWithComponentsDto> GetComponentsByPcId(int pcId)
    {
        var pc = await _dbContext.PCs
            .Include(p => p.Components)
                .ThenInclude(c => c.Component)
                    .ThenInclude(c => c.ComponentManufacturer)
            .Include(p => p.Components)
                .ThenInclude(c => c.Component)
                    .ThenInclude(c => c.ComponentType)
            .FirstOrDefaultAsync(pc => pc.Id == pcId);

        if (pc == null)
        {
            throw new ArgumentException($"PC with id {pcId} does not exist");
        }

        return new PCWithComponentsDto()
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Components = pc.Components.Select(c => new PCComponentDto()
            {
                Amount = c.Amount,
                Component = new ComponentDto()
                {
                    Code = c.Component.Code,
                    Name = c.Component.Name,
                    Description = c.Component.Description,
                    Manufacturer = new ComponentManufacturerDto()
                    {
                        Id = c.Component.ComponentManufacturer.Id,
                        Abbreviation = c.Component.ComponentManufacturer.Abbreviation,
                        FullName = c.Component.ComponentManufacturer.FullName,
                        FoundationDate = c.Component.ComponentManufacturer.FoundationDate
                    },
                    Type = new ComponentTypeDto()
                    {
                        Id = c.Component.ComponentType.Id,
                        Abbreviation = c.Component.ComponentType.Abbreviation,
                        Name = c.Component.ComponentType.Name
                    }
                }
            }).ToList()
        };
    }

    public async Task<PCDto> CreatePc(PayloadPc payloadPc)
    {
        var pc = new PC()
        {
            Name = payloadPc.Name,
            Weight = payloadPc.Weight,
            Warranty = payloadPc.Warranty,
            CreatedAt = payloadPc.CreatedAt,
            Stock = payloadPc.Stock
        };

        await _dbContext.AddAsync(pc);
        await _dbContext.SaveChangesAsync();
        
        return new PCDto()
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task<PCDto> UpdatePc(int id, PayloadPc payloadPc)
    {
        var pc = await _dbContext.PCs.FirstOrDefaultAsync(p => p.Id == id);

        if (pc == null)
        {
            throw new ArgumentException($"PC with id {id} does not exist");
        }
        
        pc.Name =  payloadPc.Name;
        pc.Weight = payloadPc.Weight;
        pc.Warranty = payloadPc.Warranty;
        pc.CreatedAt = payloadPc.CreatedAt;
        pc.Stock = payloadPc.Stock;
        
        await  _dbContext.SaveChangesAsync();

        return new PCDto()
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task DeletePc(int id)
    {
        var pc = await _dbContext.PCs.FirstOrDefaultAsync(p => p.Id == id);

        if (pc == null)
        {
            throw new ArgumentException($"PC with id {id} does not exist");
        }
        
        _dbContext.PCs.Remove(pc);
        await _dbContext.SaveChangesAsync();
    }
}