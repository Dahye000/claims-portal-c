using ClaimsPortal.Core.Claims;
using ClaimsPortal.Infrastructure.Claims;
using ClaimsPortal.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ClaimsPortal.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Program.cs 에서 한 줄로 DB 관련 서비스를 등록하기 위한 확장 메서드.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ClaimsDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IClaimRepository, EfClaimRepository>();
        return services;
    }
}
