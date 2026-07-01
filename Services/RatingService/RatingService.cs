using Microsoft.EntityFrameworkCore;
using ProfixApi.Data;
using ProfixApi.Dtos.RatingDto;
using ProfixApi.Enums;
using ProfixApi.Models;

namespace ProfixApi.Services.RatingService;

public class RatingService(AppDbContext _context) : IRatingService
{
    public async Task<string> CreateAsync(string customerUserId, CreateRatingDto dto)
    {
        if (dto.RatingValue < 1 || dto.RatingValue > 5)
            throw new Exception("Rating must be between 1 and 5");


        var request = await _context.ServiceRequests
            .FirstOrDefaultAsync(x => x.Id == dto.ServiceRequestId);

        if (request == null)
            throw new Exception("Service request not found");

        if (request.Status != ServiceRequestStatus.Completed)
            throw new Exception("You can only rate completed requests");


        var customer = await _context.Customers
            .FirstOrDefaultAsync(x => x.UserId == customerUserId);

        if (customer == null)
            throw new Exception("Customer not found");

        if (request.CustomerId != customer.Id)
            throw new Exception("You are not allowed to rate this request");

        if (request.TechnicianId == null)
            throw new Exception("No technician assigned");


        var exists = await _context.Ratings
            .AnyAsync(x => x.ServiceRequestId == dto.ServiceRequestId);

        if (exists)
            throw new Exception("This request is already rated");

        var rating = new Rating
        {
            ServiceRequestId = dto.ServiceRequestId,
            TechnicianId = request.TechnicianId,
            CustomerId = customer.Id,
            RatingValue = dto.RatingValue,
            Comment = dto.Comment,
        };

        await _context.Ratings.AddAsync(rating);


        var technician = await _context.Technicians
            .FirstOrDefaultAsync(x => x.Id == request.TechnicianId);

        if (technician != null)
        {
            var totalRatings = await _context.Ratings
                .CountAsync(x => x.TechnicianId == technician.Id);

            technician.AverageRating =
                ((technician.AverageRating * totalRatings) + dto.RatingValue)
                / (totalRatings + 1);
        }

        await _context.SaveChangesAsync();

        return "Rating submitted successfully";
    }


    public async Task<List<RatingDto>> GetByTechnicianAsync(string technicianId)
    {
        return await _context.Ratings
            .Where(x => x.TechnicianId == technicianId)
            .Join(_context.Customers,
                r => r.CustomerId,
                c => c.Id,
                (r, c) => new { r, c })
            .Join(_context.Users,
                rc => rc.c.UserId.ToString(),
                u => u.Id,
                (rc, u) => new RatingDto
                {
                    RatingValue = rc.r.RatingValue,
                    Comment = rc.r.Comment,
                    CustomerName = u.FullName,
                    CreatedAt = rc.r.CreatedAt
                })
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }
}
