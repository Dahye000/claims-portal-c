using ClaimsPortal.Core.Claims;
using Microsoft.EntityFrameworkCore;

namespace ClaimsPortal.Infrastructure.Persistence;

public class ClaimsDbContext(DbContextOptions<ClaimsDbContext> options) : DbContext(options)
{
    public DbSet<Claim> Claims => Set<Claim>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configurations 폴더의 IEntityTypeConfiguration 구현을 모두 적용한다.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ClaimsDbContext).Assembly);
    }
}
