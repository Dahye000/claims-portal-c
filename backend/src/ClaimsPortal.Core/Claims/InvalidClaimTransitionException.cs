namespace ClaimsPortal.Core.Claims;

public sealed class InvalidClaimTransitionException : Exception
{
    public InvalidClaimTransitionException(ClaimStatus from, ClaimStatus to)
        : base($"Cannot move a claim from {from} to {to}.")
    {
        From = from;
        To = to;
    }

    public ClaimStatus From { get; }
    public ClaimStatus To { get; }
}
