namespace ClaimsPortal.Core.Claims;

/// <summary>
/// 청구 업무 흐름을 조립하는 서비스. 컨트롤러는 이 서비스만 부르고,
/// 상태 규칙 자체는 Claim 클래스가 지킨다.
/// TimeProvider를 주입받아서 테스트에서 시간을 고정할 수 있다.
/// </summary>
public class ClaimService(IClaimRepository repository, TimeProvider clock)
{
    public async Task<Claim> SubmitAsync(string policyNumber, string description, decimal claimedAmount,
        CancellationToken ct = default)
    {
        var claim = new Claim(policyNumber, description, claimedAmount, clock.GetUtcNow().UtcDateTime);
        repository.Add(claim);
        await repository.SaveChangesAsync(ct);
        return claim;
    }

    public async Task<Claim> GetAsync(int id, CancellationToken ct = default) =>
        await repository.GetByIdAsync(id, ct) ?? throw new ClaimNotFoundException(id);

    public Task<IReadOnlyList<Claim>> ListAsync(ClaimStatus? status, CancellationToken ct = default) =>
        repository.ListAsync(status, ct);

    public Task<Claim> StartReviewAsync(int id, CancellationToken ct = default) =>
        ChangeAsync(id, claim => claim.StartReview(), ct);

    public Task<Claim> ApproveAsync(int id, decimal approvedAmount, CancellationToken ct = default) =>
        ChangeAsync(id, claim => claim.Approve(approvedAmount, clock.GetUtcNow().UtcDateTime), ct);

    public Task<Claim> RejectAsync(int id, string reason, CancellationToken ct = default) =>
        ChangeAsync(id, claim => claim.Reject(reason, clock.GetUtcNow().UtcDateTime), ct);

    public Task<Claim> MarkPaidAsync(int id, CancellationToken ct = default) =>
        ChangeAsync(id, claim => claim.MarkPaid(), ct);

    private async Task<Claim> ChangeAsync(int id, Action<Claim> change, CancellationToken ct)
    {
        var claim = await GetAsync(id, ct);
        change(claim);
        await repository.SaveChangesAsync(ct);
        return claim;
    }
}
