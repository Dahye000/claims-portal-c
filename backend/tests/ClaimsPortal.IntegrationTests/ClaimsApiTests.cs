using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ClaimsPortal.Api.Contracts;

namespace ClaimsPortal.IntegrationTests;

public class ClaimsApiTests(ClaimsApiFactory factory) : IClassFixture<ClaimsApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _client = factory.CreateClient();

    private async Task<ClaimResponse> SubmitAsync(decimal amount = 1500m)
    {
        var response = await _client.PostAsJsonAsync("/api/claims",
            new SubmitClaimRequest("POL-1001", "Rear bumper damage", amount));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<ClaimResponse>(Json))!;
    }

    [Fact]
    public async Task Submit_then_get_returns_saved_claim()
    {
        var created = await SubmitAsync();

        var fetched = await _client.GetFromJsonAsync<ClaimResponse>($"/api/claims/{created.Id}", Json);

        Assert.NotNull(fetched);
        Assert.Equal("Submitted", fetched.Status);
        Assert.Equal(1500m, fetched.ClaimedAmount);
        Assert.Equal(DateTimeKind.Utc, fetched.SubmittedAtUtc.Kind);
    }

    [Fact]
    public async Task Full_workflow_review_approve_pay()
    {
        var claim = await SubmitAsync(2000m);

        (await _client.PostAsync($"/api/claims/{claim.Id}/review", null)).EnsureSuccessStatusCode();
        (await _client.PostAsJsonAsync($"/api/claims/{claim.Id}/approve", new ApproveClaimRequest(1800m)))
            .EnsureSuccessStatusCode();
        var paid = await (await _client.PostAsync($"/api/claims/{claim.Id}/pay", null))
            .Content.ReadFromJsonAsync<ClaimResponse>(Json);

        Assert.Equal("Paid", paid!.Status);
        Assert.Equal(1800m, paid.ApprovedAmount);
    }

    [Fact]
    public async Task Approve_without_review_returns_409()
    {
        var claim = await SubmitAsync();

        var response = await _client.PostAsJsonAsync($"/api/claims/{claim.Id}/approve", new ApproveClaimRequest(100m));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Invalid_submit_returns_400()
    {
        var response = await _client.PostAsJsonAsync("/api/claims", new SubmitClaimRequest("", "x", 0m));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Unknown_claim_returns_404()
    {
        var response = await _client.GetAsync("/api/claims/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task List_filters_by_status()
    {
        var reviewed = await SubmitAsync();
        await _client.PostAsync($"/api/claims/{reviewed.Id}/review", null);

        var list = await _client.GetFromJsonAsync<List<ClaimResponse>>("/api/claims?status=UnderReview", Json);

        Assert.NotNull(list);
        Assert.Contains(list, c => c.Id == reviewed.Id);
        Assert.All(list, c => Assert.Equal("UnderReview", c.Status));
    }
}
