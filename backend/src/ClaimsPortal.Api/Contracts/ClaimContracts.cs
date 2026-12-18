using System.ComponentModel.DataAnnotations;
using ClaimsPortal.Core.Claims;

namespace ClaimsPortal.Api.Contracts;

// API로 주고받는 JSON 모양. 도메인 클래스(Claim)를 그대로 내보내지 않고
// 화면에 필요한 것만 담은 DTO를 따로 둔다.

public record SubmitClaimRequest(
    [Required, StringLength(30)] string PolicyNumber,
    [Required, StringLength(2000)] string Description,
    [Range(0.01, 10_000_000)] decimal ClaimedAmount);

public record ApproveClaimRequest([Range(0.01, 10_000_000)] decimal ApprovedAmount);

public record RejectClaimRequest([Required, StringLength(500)] string Reason);

public record ClaimResponse(
    int Id,
    string PolicyNumber,
    string Description,
    decimal ClaimedAmount,
    decimal? ApprovedAmount,
    string Status,
    string? DecisionReason,
    DateTime SubmittedAtUtc,
    DateTime? DecidedAtUtc)
{
    public static ClaimResponse From(Claim c) => new(
        c.Id, c.PolicyNumber, c.Description, c.ClaimedAmount, c.ApprovedAmount,
        c.Status.ToString(), c.DecisionReason, c.SubmittedAtUtc, c.DecidedAtUtc);
}
