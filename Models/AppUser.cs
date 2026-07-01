using Microsoft.AspNetCore.Identity;
using ProfixApi.Enums;

namespace ProfixApi.Models;

public class AppUser : IdentityUser
{
    public string? FullName { get; set; }

    public UserTypeEnum UserType { get; set; }

    public string? ProfilePicPath { get; set; }
    public virtual ICollection<RefreshTokens> RefreshTokens { get; set; }

}
