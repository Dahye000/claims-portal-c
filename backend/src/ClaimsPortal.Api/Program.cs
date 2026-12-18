using System.Text.Json.Serialization;
using ClaimsPortal.Api.Errors;
using ClaimsPortal.Core.Claims;
using ClaimsPortal.Infrastructure;
using ClaimsPortal.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("ClaimsDb")
    ?? throw new InvalidOperationException("Connection string 'ClaimsDb' is missing.");

builder.Services.AddInfrastructure(connectionString);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ClaimService>();

builder.Services.AddControllers()
    // enum 을 숫자 대신 "Submitted" 같은 문자열로 주고받는다.
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // 개발 환경에서는 시작할 때 마이그레이션을 자동 적용한다. 운영에서는 배포 파이프라인에서 따로 적용한다.
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<ClaimsDbContext>().Database.Migrate();
}

app.UseAuthorization();
app.MapControllers();

app.Run();

// 통합 테스트(WebApplicationFactory)에서 이 클래스를 참조하려고 공개한다.
public partial class Program;
