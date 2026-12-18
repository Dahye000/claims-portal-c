using ClaimsPortal.Core.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClaimsPortal.Infrastructure.Persistence.Configurations;

/// <summary>
/// Claim 클래스를 dbo.Claims 테이블에 어떻게 저장할지 정한다.
/// (CREATE TABLE 문을 C#으로 적는 것과 비슷하다.)
/// </summary>
public class ClaimConfiguration : IEntityTypeConfiguration<Claim>
{
    public void Configure(EntityTypeBuilder<Claim> builder)
    {
        builder.ToTable("Claims");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.PolicyNumber).HasMaxLength(30).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(2000).IsRequired();
        builder.Property(c => c.ClaimedAmount).HasPrecision(18, 2);
        builder.Property(c => c.ApprovedAmount).HasPrecision(18, 2);
        builder.Property(c => c.Status).HasConversion<byte>(); // tinyint 로 저장
        builder.Property(c => c.DecisionReason).HasMaxLength(500);
        // SQL Server 의 datetime2 는 Kind 정보를 저장하지 않으므로, 읽어올 때 UTC 로 표시해 준다.
        builder.Property(c => c.SubmittedAtUtc)
            .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
        builder.Property(c => c.DecidedAtUtc)
            .HasConversion(v => v, v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v);

        // 동시성 제어: 두 심사자가 같은 건을 동시에 바꾸면 나중 저장이 실패한다.
        builder.Property<byte[]>("RowVersion").IsRowVersion();

        // 심사자 목록 화면은 상태로 거르고 최신순으로 보므로 그 순서로 인덱스를 둔다.
        builder.HasIndex(c => new { c.Status, c.SubmittedAtUtc });
        builder.HasIndex(c => c.PolicyNumber);
    }
}
