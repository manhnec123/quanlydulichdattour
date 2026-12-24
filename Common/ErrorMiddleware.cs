using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Model;

namespace Common
{
    /// <summary>Đổi lỗi thành JSON có câu thông báo. Lỗi hệ thống chỉ ghi log, không lộ chi tiết ra ngoài.</summary>
    public class ErrorMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorMiddleware> _logger;

        public ErrorMiddleware(RequestDelegate next, ILogger<ErrorMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (BusinessException exception)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsJsonAsync(new { message = exception.Message });
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Lỗi khi xử lý {Path}", context.Request.Path);
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(new
                {
                    message = "Hệ thống đang gặp lỗi. Nếu đang phát triển, xem chi tiết ở cửa sổ đen của service."
                });
            }
        }
    }
}
