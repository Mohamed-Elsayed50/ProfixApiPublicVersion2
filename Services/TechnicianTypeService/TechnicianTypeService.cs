using Microsoft.EntityFrameworkCore;
using ProfixApi.Data;
using ProfixApi.Dtos.TechnicianTypeDto;
using ProfixApi.Models;

namespace ProfixApi.Services.TechnicianTypeService;

public class TechnicianTypeService(AppDbContext _context) : ITechnicianTypeService
{


    public async Task<List<TechnicianTypeDto>> GetAllAsync()
    {
        return await _context.TechnicianTypes
            .Select(x => new TechnicianTypeDto
            {
                Id = x.Id.ToString(),
                Name = x.Name
            })
            .ToListAsync();
    }
    public async Task<TechnicianTypeDto> GetByIdAsync(string id)
    {
        var entity = await _context.TechnicianTypes
            .Where(x => x.Id == id)
            .Select(x => new TechnicianTypeDto
            {
                Id = x.Id.ToString(),
                Name = x.Name
            })
            .FirstOrDefaultAsync();

        if (entity == null)
            throw new Exception("Technician type not found");

        return entity;
    }

    public async Task<TechnicianType> CreateAsync(CreateTechnicianTypeDto dto)
    {
        var entity = new TechnicianType
        {
            Name = dto.Name,
        };

        await _context.TechnicianTypes.AddAsync(entity);
        await _context.SaveChangesAsync();

        return entity;
    }

    public async Task<TechnicianType> UpdateAsync(string id, UpdateTechnicianTypeDto dto)
    {
        var entity = await _context.TechnicianTypes.FindAsync(id);
        if (entity == null)
            throw new Exception("Technician type not found");

        entity.Name = dto.Name;

        _context.TechnicianTypes.Update(entity);
        await _context.SaveChangesAsync();

        return entity;
    }

    public async Task DeleteAsync(string id)
    {
        var entity = await _context.TechnicianTypes.FindAsync(id);
        if (entity == null)
            throw new Exception("Technician type not found");

        _context.TechnicianTypes.Remove(entity);
        await _context.SaveChangesAsync();
    }
}