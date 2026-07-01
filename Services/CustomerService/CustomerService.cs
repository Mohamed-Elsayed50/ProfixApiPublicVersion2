using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProfixApi.Data;
using ProfixApi.Dtos.CustomerDto;
using ProfixApi.Enums;
using ProfixApi.Models;
using ProfixApi.Services.FileService;

namespace ProfixApi.Services.CustomerService;

public class CustomerService(AppDbContext _context, UserManager<AppUser> _userManager, IFileService _FileService) : ICustomerService
{
    public async Task<List<CustomerDto>> GetAllAsync()
    {
        return await _context.Customers
            .Include(x => x.User)
            .Select(x => new CustomerDto
            {
                UserId = x.UserId,
                FullName = x.User.FullName,
                Email = x.User.Email,
                PhoneNumber = x.User.PhoneNumber,
                ProfileImage = x.User.ProfilePicPath,
                Address = x.Address,
                City = x.City,
                Country = x.Country,
                Latitude = x.Latitude,
                Longitude = x.Longitude
            })
            .ToListAsync();
    }


    public async Task<CustomerDto> GetByIdAsync(string userId)
    {
        var customer = await _context.Customers
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.UserId == userId);

        if (customer == null)
            throw new Exception("Customer not found");

        return new CustomerDto
        {
            UserId = customer.UserId,
            FullName = customer.User.FullName,
            Email = customer.User.Email,
            PhoneNumber = customer.User.PhoneNumber,
            ProfileImage = customer.User.ProfilePicPath,
            Address = customer.Address,
            City = customer.City,
            Country = customer.Country,
            Latitude = customer.Latitude,
            Longitude = customer.Longitude
        };
    }


    public async Task<string> RegisterAsync(RegisterCustomerDto dto)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        var exists = await _userManager.FindByEmailAsync(dto.Email);
        if (exists != null)
            throw new Exception("User already exists");

        if (dto.Latitude == 0 || dto.Longitude == 0)
            throw new Exception("Location is required");

        var user = new AppUser
        {
            UserName = dto.UserName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            FullName = dto.FullName,
            UserType = UserTypeEnum.Customer
        };

        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
            throw new Exception(string.Join(",", result.Errors.Select(e => e.Description)));

        await _userManager.AddToRoleAsync(user, "عميل");

        if (dto.ProfileImage != null)
        {
            var imagePath = await _FileService.SaveImage(dto.ProfileImage);
            user.ProfilePicPath = imagePath;
            await _userManager.UpdateAsync(user);
        }

        var customer = new Customer
        {
            UserId = user.Id,
            Address = dto.Address,
            City = dto.City,
            Country = dto.Country,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude
        };

        await _context.Customers.AddAsync(customer);
        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return "Customer registered successfully";
    }

    public async Task<string> UpdateAsync(string userId, UpdateCustomerDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            throw new Exception("User not found");

        var customer = await _context.Customers
            .FirstOrDefaultAsync(x => x.UserId == userId);

        if (customer == null)
            throw new Exception("Customer not found");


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


        if (!string.IsNullOrEmpty(dto.Address))
            customer.Address = dto.Address;

        if (!string.IsNullOrEmpty(dto.City))
            customer.City = dto.City;

        if (!string.IsNullOrEmpty(dto.Country))
            customer.Country = dto.Country;

        if (dto.Latitude.HasValue && dto.Longitude.HasValue)
        {
            customer.Latitude = dto.Latitude.Value;
            customer.Longitude = dto.Longitude.Value;
        }

        _context.Customers.Update(customer);
        await _context.SaveChangesAsync();

        return "Customer updated successfully";
    }


    public async Task<string> DeleteAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            throw new Exception("User not found");

        var customer = await _context.Customers
            .FirstOrDefaultAsync(x => x.UserId == userId);

        if (customer != null)
            _context.Customers.Remove(customer);

        await _userManager.RemoveFromRoleAsync(user, "عميل");
        await _userManager.DeleteAsync(user);

        await _context.SaveChangesAsync();

        return "Customer deleted successfully";
    }
}


