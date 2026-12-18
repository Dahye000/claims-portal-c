using ClaimsPortal.Core.Claims;
using Microsoft.Extensions.Time.Testing;

namespace ClaimsPortal.Tests.Claims;

public class ClaimServiceTests
{
    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 12, 18, 9, 0, 0, TimeSpan.Zero));
    private readonly InMemoryClaimRepository _repo = new();
    private readonly ClaimService _service;

    public ClaimServiceTests() => _service = new ClaimService(_repo, _clock);

    [Fact]
    public async Task Submit_saves_claim_with_current_time()
    {
        var claim = await _service.SubmitAsync("POL-1", "Water damage", 500m);

        Assert.Same(claim, await _repo.GetByIdAsync(claim.Id));
        Assert.Equal(_clock.GetUtcNow().UtcDateTime, claim.SubmittedAtUtc);
        Assert.Equal(1, _repo.SaveCount);
    }

    [Fact]
    public async Task Approve_uses_clock_for_decision_time()
    {
        var claim = await _service.SubmitAsync("POL-1", "Water damage", 500m);
        await _service.StartReviewAsync(claim.Id);
        _clock.Advance(TimeSpan.FromHours(3));

        await _service.ApproveAsync(claim.Id, 400m);

        Assert.Equal(new DateTime(2026, 12, 18, 12, 0, 0, DateTimeKind.Utc), claim.DecidedAtUtc);
    }

    [Fact]
    public async Task Unknown_id_throws_not_found()
    {
        await Assert.ThrowsAsync<ClaimNotFoundException>(() => _service.StartReviewAsync(42));
    }

    [Fact]
    public async Task Failed_transition_does_not_save()
    {
        var claim = await _service.SubmitAsync("POL-1", "Water damage", 500m);
        var savesBefore = _repo.SaveCount;

        await Assert.ThrowsAsync<InvalidClaimTransitionException>(() => _service.MarkPaidAsync(claim.Id));

        Assert.Equal(savesBefore, _repo.SaveCount);
    }

    /// <summary>DB 없이 서비스만 테스트하기 위한 가짜 저장소.</summary>
    private sealed class InMemoryClaimRepository : IClaimRepository
    {
        private readonly List<Claim> _claims = [];
        public int SaveCount { get; private set; }

        public Task<Claim?> GetByIdAsync(int id, CancellationToken ct = default) =>
            Task.FromResult(_claims.FirstOrDefault(c => c.Id == id));

        public Task<IReadOnlyList<Claim>> ListAsync(ClaimStatus? status, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<Claim>>(_claims.Where(c => status is null || c.Status == status).ToList());

        public void Add(Claim claim)
        {
            // 실제 DB 의 IDENTITY 처럼 Id 를 채워 준다. (Id 의 setter 가 private 이라 리플렉션 사용)
            typeof(Claim).GetProperty(nameof(Claim.Id))!.SetValue(claim, _claims.Count + 1);
            _claims.Add(claim);
        }

        public Task SaveChangesAsync(CancellationToken ct = default)
        {
            SaveCount++;
            return Task.CompletedTask;
        }
    }
}
