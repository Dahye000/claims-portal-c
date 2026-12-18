using ClaimsPortal.Api.Contracts;
using ClaimsPortal.Core.Claims;
using Microsoft.AspNetCore.Mvc;

namespace ClaimsPortal.Api.Controllers;

[ApiController]
[Route("api/claims")]
[Produces("application/json")]
public class ClaimsController(ClaimService claims) : ControllerBase
{
    /// <summary>청구 목록. status 로 거를 수 있다. 예: /api/claims?status=Submitted</summary>
    [HttpGet]
    public async Task<IEnumerable<ClaimResponse>> List([FromQuery] ClaimStatus? status, CancellationToken ct) =>
        (await claims.ListAsync(status, ct)).Select(ClaimResponse.From);

    [HttpGet("{id:int}")]
    public async Task<ClaimResponse> Get(int id, CancellationToken ct) =>
        ClaimResponse.From(await claims.GetAsync(id, ct));

    [HttpPost]
    [ProducesResponseType<ClaimResponse>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Submit(SubmitClaimRequest request, CancellationToken ct)
    {
        var claim = await claims.SubmitAsync(request.PolicyNumber, request.Description, request.ClaimedAmount, ct);
        return CreatedAtAction(nameof(Get), new { id = claim.Id }, ClaimResponse.From(claim));
    }

    [HttpPost("{id:int}/review")]
    public async Task<ClaimResponse> StartReview(int id, CancellationToken ct) =>
        ClaimResponse.From(await claims.StartReviewAsync(id, ct));

    [HttpPost("{id:int}/approve")]
    public async Task<ClaimResponse> Approve(int id, ApproveClaimRequest request, CancellationToken ct) =>
        ClaimResponse.From(await claims.ApproveAsync(id, request.ApprovedAmount, ct));

    [HttpPost("{id:int}/reject")]
    public async Task<ClaimResponse> Reject(int id, RejectClaimRequest request, CancellationToken ct) =>
        ClaimResponse.From(await claims.RejectAsync(id, request.Reason, ct));

    [HttpPost("{id:int}/pay")]
    public async Task<ClaimResponse> MarkPaid(int id, CancellationToken ct) =>
        ClaimResponse.From(await claims.MarkPaidAsync(id, ct));
}
