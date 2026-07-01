using ProfixApi.Dtos.RatingDto;

namespace ProfixApi.Services.RatingService;
public interface IRatingService
{
    Task<string> CreateAsync(string customerUserId, CreateRatingDto dto);
    Task<List<RatingDto>> GetByTechnicianAsync(string technicianId);
}