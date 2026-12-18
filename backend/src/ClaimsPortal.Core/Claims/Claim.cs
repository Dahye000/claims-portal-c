namespace ClaimsPortal.Core.Claims;

/// <summary>
/// 보험 청구 건. 상태 변경은 반드시 이 클래스의 메서드로만 한다.
/// (밖에서 Status를 직접 바꿀 수 없게 setter를 private으로 막았다.)
/// </summary>
public class Claim
{
    // 허용되는 상태 전환 규칙을 한곳에 모아 둔다.
    private static readonly Dictionary<ClaimStatus, ClaimStatus[]> AllowedTransitions = new()
    {
        [ClaimStatus.Submitted] = [ClaimStatus.UnderReview],
        [ClaimStatus.UnderReview] = [ClaimStatus.Approved, ClaimStatus.Rejected],
        [ClaimStatus.Approved] = [ClaimStatus.Paid],
        [ClaimStatus.Rejected] = [],
        [ClaimStatus.Paid] = [],
    };

    private Claim() { } // EF Core용

    public Claim(string policyNumber, string description, decimal claimedAmount, DateTime submittedAtUtc)
    {
        if (string.IsNullOrWhiteSpace(policyNumber))
            throw new ArgumentException("Policy number is required.", nameof(policyNumber));
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.", nameof(description));
        if (claimedAmount <= 0)
            throw new ArgumentOutOfRangeException(nameof(claimedAmount), "Claimed amount must be greater than zero.");

        PolicyNumber = policyNumber.Trim();
        Description = description.Trim();
        ClaimedAmount = claimedAmount;
        Status = ClaimStatus.Submitted;
        SubmittedAtUtc = submittedAtUtc;
    }

    public int Id { get; private set; }
    public string PolicyNumber { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal ClaimedAmount { get; private set; }
    public decimal? ApprovedAmount { get; private set; }
    public ClaimStatus Status { get; private set; }
    public string? DecisionReason { get; private set; }
    public DateTime SubmittedAtUtc { get; private set; }
    public DateTime? DecidedAtUtc { get; private set; }

    public bool CanMoveTo(ClaimStatus next) => AllowedTransitions[Status].Contains(next);

    public void StartReview() => MoveTo(ClaimStatus.UnderReview);

    public void Approve(decimal approvedAmount, DateTime decidedAtUtc)
    {
        if (approvedAmount <= 0 || approvedAmount > ClaimedAmount)
            throw new ArgumentOutOfRangeException(nameof(approvedAmount),
                "Approved amount must be greater than zero and not exceed the claimed amount.");

        MoveTo(ClaimStatus.Approved);
        ApprovedAmount = approvedAmount;
        DecidedAtUtc = decidedAtUtc;
    }

    public void Reject(string reason, DateTime decidedAtUtc)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("A rejection reason is required.", nameof(reason));

        MoveTo(ClaimStatus.Rejected);
        DecisionReason = reason.Trim();
        DecidedAtUtc = decidedAtUtc;
    }

    public void MarkPaid() => MoveTo(ClaimStatus.Paid);

    private void MoveTo(ClaimStatus next)
    {
        if (!CanMoveTo(next))
            throw new InvalidClaimTransitionException(Status, next);
        Status = next;
    }
}
