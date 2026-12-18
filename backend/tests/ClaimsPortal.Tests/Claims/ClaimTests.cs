using ClaimsPortal.Core.Claims;

namespace ClaimsPortal.Tests.Claims;

public class ClaimTests
{
    private static readonly DateTime Now = new(2026, 12, 18, 12, 0, 0, DateTimeKind.Utc);

    private static Claim NewClaim(decimal amount = 1000m) =>
        new("POL-0001", "Rear bumper damage", amount, Now);

    [Fact]
    public void New_claim_starts_as_submitted()
    {
        var claim = NewClaim();

        Assert.Equal(ClaimStatus.Submitted, claim.Status);
        Assert.Null(claim.DecidedAtUtc);
    }

    [Theory]
    [InlineData("", "desc", 100)]
    [InlineData("POL-1", " ", 100)]
    public void Constructor_rejects_missing_text(string policy, string description, decimal amount)
    {
        Assert.Throws<ArgumentException>(() => new Claim(policy, description, amount, Now));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Constructor_rejects_non_positive_amount(decimal amount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NewClaim(amount));
    }

    [Fact]
    public void Happy_path_submitted_review_approved_paid()
    {
        var claim = NewClaim();

        claim.StartReview();
        claim.Approve(800m, Now);
        claim.MarkPaid();

        Assert.Equal(ClaimStatus.Paid, claim.Status);
        Assert.Equal(800m, claim.ApprovedAmount);
        Assert.Equal(Now, claim.DecidedAtUtc);
    }

    [Fact]
    public void Cannot_approve_without_review()
    {
        var claim = NewClaim();

        var ex = Assert.Throws<InvalidClaimTransitionException>(() => claim.Approve(100m, Now));

        Assert.Equal(ClaimStatus.Submitted, ex.From);
        Assert.Equal(ClaimStatus.Approved, ex.To);
        Assert.Equal(ClaimStatus.Submitted, claim.Status);
    }

    [Fact]
    public void Cannot_approve_more_than_claimed()
    {
        var claim = NewClaim(1000m);
        claim.StartReview();

        Assert.Throws<ArgumentOutOfRangeException>(() => claim.Approve(1000.01m, Now));
        Assert.Equal(ClaimStatus.UnderReview, claim.Status);
    }

    [Fact]
    public void Reject_requires_reason_and_is_final()
    {
        var claim = NewClaim();
        claim.StartReview();

        Assert.Throws<ArgumentException>(() => claim.Reject("  ", Now));

        claim.Reject("Policy expired", Now);

        Assert.Equal(ClaimStatus.Rejected, claim.Status);
        Assert.Equal("Policy expired", claim.DecisionReason);
        Assert.Throws<InvalidClaimTransitionException>(() => claim.MarkPaid());
        Assert.Throws<InvalidClaimTransitionException>(() => claim.StartReview());
    }

    [Fact]
    public void Paid_claim_cannot_change()
    {
        var claim = NewClaim();
        claim.StartReview();
        claim.Approve(500m, Now);
        claim.MarkPaid();

        Assert.False(claim.CanMoveTo(ClaimStatus.UnderReview));
        Assert.False(claim.CanMoveTo(ClaimStatus.Rejected));
    }
}
