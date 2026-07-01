using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfixApi.Models;

public class RefreshTokens
{

    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string UserId { get; set; }
    [ForeignKey(nameof(UserId))]

    public AppUser User { get; set; }

    public string RefreshToken { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsRevoked { get; set; }
}
