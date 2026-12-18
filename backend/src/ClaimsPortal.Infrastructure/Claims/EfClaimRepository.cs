using ClaimsPortal.Core.Claims;
using ClaimsPortal.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClaimsPortal.Infrastructure.Claims;

public class EfClaimRepository(ClaimsDbContext db) : IClaimRepository
{
    public Task<Claim?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Claims.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<IReadOnlyList<Claim>> ListAsync(ClaimStatus? status, CancellationToken ct = default)
    {
        var query = db.Claims.AsNoTracking();
        if (status is not null)
            query = query.Where(c => c.Status == status);

        return await query.OrderByDescending(c => c.SubmittedAtUtc).ThenByDescending(c => c.Id).ToListAsync(ct);
    }

    public void Add(Claim claim) => db.Claims.Add(claim);

    public Task SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
