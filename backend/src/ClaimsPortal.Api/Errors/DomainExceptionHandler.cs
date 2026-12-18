using ClaimsPortal.Core.Claims;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClaimsPortal.Api.Errors;

/// <summary>
/// 도메인 예외를 HTTP 상태 코드로 바꾼다. 컨트롤러마다 try/catch 를 쓰지 않으려고 한곳에 모았다.
/// 응답 형식은 표준 ProblemDetails(RFC 7807)를 따른다.
/// </summary>
public class DomainExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, title) = exception switch
        {
            ClaimNotFoundException => (StatusCodes.Status404NotFound, "Claim not found"),
            InvalidClaimTransitionException => (StatusCodes.Status409Conflict, "Invalid status change"),
            DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "The claim was changed by someone else"),
            ArgumentException => (StatusCodes.Status400BadRequest, "Invalid request"),
            _ => (0, string.Empty)
        };

        if (status == 0)
            return false; // 모르는 예외는 기본 처리(500)에 맡긴다.

        context.Response.StatusCode = status;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = exception,
            ProblemDetails = new ProblemDetails { Status = status, Title = title, Detail = exception.Message }
        });
    }
}
