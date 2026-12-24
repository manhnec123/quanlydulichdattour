using System.Security.Claims;

namespace Common
{
    public static class ClaimsExtensions
    {
        /// <summary>Mã người đang đăng nhập, lấy từ token.</summary>
        public static string GetUserId(this ClaimsPrincipal principal) => principal.FindFirstValue("sub");
    }
}
