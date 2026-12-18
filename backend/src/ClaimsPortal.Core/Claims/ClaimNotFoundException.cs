namespace ClaimsPortal.Core.Claims;

public sealed class ClaimNotFoundException(int claimId)
    : Exception($"Claim {claimId} was not found.")
{
    public int ClaimId { get; } = claimId;
}
