namespace ClaimsPortal.Core.Claims;

/// <summary>
/// 청구 저장소 계약. Core는 "무엇이 필요한지"만 정하고,
/// 실제 DB 코드(EF Core)는 Infrastructure 프로젝트가 구현한다.
/// </summary>
public interface IClaimRepository
{
    Task<Claim?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Claim>> ListAsync(ClaimStatus? status, CancellationToken ct = default);
    void Add(Claim claim);
    Task SaveChangesAsync(CancellationToken ct = default);
}
