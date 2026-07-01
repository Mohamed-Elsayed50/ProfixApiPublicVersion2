using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProfixApi.Data;
using ProfixApi.Dtos.TechnicianDto;
using ProfixApi.Enums;
using ProfixApi.Models;
using ProfixApi.Services.FileService;

namespace ProfixApi.Services.TechnicianService;

public class TechnicianService(AppDbContext _context, UserManager<AppUser> _userManager, IFileService _FileService) : ITechnicianService
{
    public async Task<List<TechnicianDto>> GetAllAsync()
    {
        return await _context.Technicians
            .Include(x => x.User)
            .Include(x => x.TechnicianType)
            .Select(x => new TechnicianDto
            {
                UserId = x.UserId,
                FullName = x.User.FullName,
                Email = x.User.Email,
                PhoneNumber = x.User.PhoneNumber,
                ProfileImage = x.User.ProfilePicPath,
                City = x.City,
                TechnicianTypeName = x.TechnicianType.Name,
                AverageRating = x.AverageRating,
                Latitude = x.Latitude,
                Longitude = x.Longitude,
                Status = x.Status.ToString()
            })
            .ToListAsync();
    }


    public async Task<TechnicianDto> GetByIdAsync(string userId)
    {
        var technician = await _context.Technicians
            .Include(x => x.User)
            .Include(x => x.TechnicianType)
            .FirstOrDefaultAsync(x => x.UserId == userId);

        if (technician == null)
            throw new Exception("Technician not found");

        return new TechnicianDto
        {
            UserId = technician.UserId,
            FullName = technician.User.FullName,
            Email = technician.User.Email,
            PhoneNumber = technician.User.PhoneNumber,
            ProfileImage = technician.User.ProfilePicPath,
            City = technician.City,
            TechnicianTypeName = technician.TechnicianType.Name,
            AverageRating = technician.AverageRating,
            Latitude = technician.Latitude,
            Longitude = technician.Longitude,
            Status = technician.Status.ToString()
        };
    }


    public async Task<string> RegisterAsync(RegisterTechnicianDto dto)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        var exists = await _userManager.FindByEmailAsync(dto.Email);
        if (exists != null)
            throw new Exception("User already exists");

        if (dto.Latitude == 0 || dto.Longitude == 0)
            throw new Exception("Location is required");

        var type = await _context.TechnicianTypes
            .FirstOrDefaultAsync(x => x.Id == dto.TechnicianTypeId);

        if (type == null)
            throw new Exception("Invalid Technician Type");

        var user = new AppUser
        {
            UserName = dto.UserName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            FullName = dto.FullName,
            UserType = UserTypeEnum.Technician
        };

        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
            throw new Exception(string.Join(",", result.Errors.Select(e => e.Description)));

        await _userManager.AddToRoleAsync(user, "فني");

        if (dto.ProfileImage != null)
        {
            var imagePath = await _FileService.SaveImage(dto.ProfileImage);
            user.ProfilePicPath = imagePath;
            await _userManager.UpdateAsync(user);
        }

        var technician = new Technician
        {
            UserId = user.Id,
            TechnicianTypeId = dto.TechnicianTypeId,
            City = dto.City,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            Status = TechnicianStatus.Available
        };

        await _context.Technicians.AddAsync(technician);
        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return "Technician registered successfully";
    }


    public async Task<string> UpdateAsync(string userId, UpdateTechnicianDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            throw new Exception("User not found");

        var technician = await _context.Technicians
            .FirstOrDefaultAsync(x => x.UserId == userId);

        if (technician == null)
            throw new Exception("Technician not found");


        if (!string.IsNullOrEmpty(dto.FullName))
            user.FullName = dto.FullName;

        if (!string.IsNullOrEmpty(dto.PhoneNumber))
            user.PhoneNumber = dto.PhoneNumber;

        if (!string.IsNullOrEmpty(dto.Email))
            await _userManager.SetEmailAsync(user, dto.Email);

        if (dto.ProfileImage != null)
        {
            var imagePath = await _FileService.SaveImage(dto.ProfileImage);
            user.ProfilePicPath = imagePath;
        }

        await _userManager.UpdateAsync(user);


        if (!string.IsNullOrEmpty(dto.City))
            technician.City = dto.City;

        if (!string.IsNullOrEmpty(dto.TechnicianTypeId))
        {
            var type = await _context.TechnicianTypes
                .FirstOrDefaultAsync(x => x.Id == dto.TechnicianTypeId);

            if (type == null)
                throw new Exception("Invalid Technician Type");

            technician.TechnicianTypeId = dto.TechnicianTypeId;
        }


        if (dto.Latitude.HasValue && dto.Longitude.HasValue)
        {
            technician.Latitude = dto.Latitude.Value;
            technician.Longitude = dto.Longitude.Value;
        }

        _context.Technicians.Update(technician);
        await _context.SaveChangesAsync();

        return "Technician updated successfully";
    }

    public async Task<string> UpdateStatusAsync(string userId, bool isVerifed)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            throw new Exception("User not found");

        var technician = await _context.Technicians
            .FirstOrDefaultAsync(x => x.UserId == userId);

        if (technician == null)
            throw new Exception("Technician not found");

        technician.IsVerified = isVerifed;

        _context.Technicians.Update(technician);
        await _context.SaveChangesAsync();

        return "Technician updated successfully";
    }
    public async Task<string> DeleteAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            throw new Exception("User not found");

        var technician = await _context.Technicians
            .FirstOrDefaultAsync(x => x.UserId == userId);

        if (technician != null)
            _context.Technicians.Remove(technician);

        await _userManager.RemoveFromRoleAsync(user, "فني");
        await _userManager.DeleteAsync(user);

        await _context.SaveChangesAsync();

        return "Technician deleted successfully";
    }

    public async Task<string> UpdateStatusAsync(string userId, TechnicianStatus status)
    {
        var technician = await _context.Technicians
            .FirstOrDefaultAsync(x => x.UserId == userId);

        if (technician == null)
            throw new Exception("Technician not found");

        technician.Status = status;

        _context.Technicians.Update(technician);
        await _context.SaveChangesAsync();

        return "Status updated successfully";
    }

}