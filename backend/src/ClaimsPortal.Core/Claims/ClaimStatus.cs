namespace ClaimsPortal.Core.Claims;

/// <summary>
/// 청구 건의 상태. 숫자 값은 DB에 저장되므로 바꾸지 않는다.
/// </summary>
public enum ClaimStatus
{
    Submitted = 0,   // 고객이 접수함
    UnderReview = 1, // 심사자가 검토 중
    Approved = 2,    // 승인됨 (지급 대기)
    Rejected = 3,    // 반려됨 (종료)
    Paid = 4         // 지급 완료 (종료)
}
