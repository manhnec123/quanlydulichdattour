using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using BLL;
using Model;

namespace Gateway
{
    /// <summary>Xử lý đăng nhập và cấp token ngay tại Gateway: POST /api/login { email, password }</summary>
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public Task InvokeAsync(HttpContext context, IUserBusiness userBusiness)
        {
            var isLogin = context.Request.Path.Equals("/api/login", StringComparison.OrdinalIgnoreCase)
                && HttpMethods.IsPost(context.Request.Method);
            return isLogin ? Login(context, userBusiness) : _next(context);
        }

        private static async Task Login(HttpContext context, IUserBusiness userBusiness)
        {
            AuthenticateModel model = null;
            try
            {
                if (context.Request.HasJsonContentType())
                    model = await context.Request.ReadFromJsonAsync<AuthenticateModel>();
            }
            catch (JsonException)
            {
                // Nội dung không phải JSON hợp lệ thì coi như chưa nhập gì
            }
            model ??= new AuthenticateModel();

            var errors = new List<ValidationResult>();
            if (!Validator.TryValidateObject(model, new ValidationContext(model), errors, validateAllProperties: true))
            {
                await Write(context, StatusCodes.Status400BadRequest, new
                {
                    message = "Thông tin chưa hợp lệ, vui lòng kiểm tra lại.",
                    errors = errors.ToDictionary(e => e.MemberNames.First(), e => new[] { e.ErrorMessage })
                });
                return;
            }

            var result = userBusiness.Authenticate(model.email, model.password);
            if (result == null)
                await Write(context, StatusCodes.Status401Unauthorized, new { message = "Email hoặc mật khẩu không đúng." });
            else
                await Write(context, StatusCodes.Status200OK, result);
        }

        private static Task Write(HttpContext context, int status, object body)
        {
            context.Response.StatusCode = status;
            return context.Response.WriteAsJsonAsync(body);
        }
    }
}
