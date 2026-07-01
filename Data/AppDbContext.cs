using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProfixApi.Models;

namespace ProfixApi.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{

    public DbSet<Customer> Customers { get; set; }
    public DbSet<Rating> Ratings { get; set; }
    public DbSet<RefreshTokens> RefreshTokens { get; set; }
    public DbSet<ServiceRequest> ServiceRequests { get; set; }
    public DbSet<Technician> Technicians { get; set; }
    public DbSet<TechnicianType> TechnicianTypes { get; set; }

    //ai chat Messages 
    //public DbSet<ChatAI> ChatAI { get; set; }
    //public DbSet<ChatMessageAI> ChatMessageAI { get; set; }
    public AppDbContext(DbContextOptions<AppDbContext> options)
    : base(options)
    {
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
