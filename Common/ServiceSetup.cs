using System.Text;
using BLL;
using DAL;
using DAL.Helper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace Common
{
    /// <summary>Phần cài đặt giống nhau của Gateway và các API.</summary>
    public static class ServiceSetup
    {
        /// <summary>Đọc cauhinh.json ở thư mục gốc của solution.</summary>
        public static void AddSharedConfig(this WebApplicationBuilder builder)
        {
            var folder = Directory.GetParent(builder.Environment.ContentRootPath)?.FullName;
            if (folder != null)
            {
                // Đặt đầu danh sách để appsettings.json và biến môi trường ghi đè được
                ((IConfigurationBuilder)builder.Configuration).Sources.Insert(0, new JsonConfigurationSource
                {
                    Path = "cauhinh.json",
                    Optional = true,
                    FileProvider = new PhysicalFileProvider(folder)
                });
            }

            var secret = builder.Configuration["AppSettings:Secret"];
            if (string.IsNullOrEmpty(secret) || Encoding.UTF8.GetByteCount(secret) < 32)
                throw new InvalidOperationException("Không đọc được AppSettings:Secret (ít nhất 32 ký tự). Kiểm tra file cauhinh.json ở thư mục gốc.");
        }

        /// <summary>Đăng ký các lớp DAL và BLL. Thêm lớp mới thì thêm ở đây.</summary>
        public static void AddBusiness(this IServiceCollection services)
        {
            services.AddTransient<IDatabaseHelper, DatabaseHelper>();
            services.AddTransient<IUserRepository, UserRepository>();
            services.AddTransient<IUserBusiness, UserBusiness>();
            services.AddTransient<ITourRepository, TourRepository>();
            services.AddTransient<ITourBusiness, TourBusiness>();
            services.AddTransient<IDepartureRepository, DepartureRepository>();
            services.AddTransient<IDepartureBusiness, DepartureBusiness>();
        }

        /// <param name="checkAccount">Đối chiếu tài khoản trong CSDL ở mỗi yêu cầu, để tài khoản
        /// vừa bị khóa hoặc đổi vai trò mất hiệu lực ngay. Các API bật, Gateway thì không cần.</param>
        public static void AddJwt(this IServiceCollection services, IConfiguration configuration, bool checkAccount)
        {
            var key = Encoding.UTF8.GetBytes(configuration["AppSettings:Secret"]);
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.MapInboundClaims = false; // giữ nguyên tên claim: sub, name, role
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    NameClaimType = "name",
                    RoleClaimType = "role",
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
                if (!checkAccount) return;
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        var users = context.HttpContext.RequestServices.GetRequiredService<IUserBusiness>();
                        var user = users.GetDatabyID(context.Principal.GetUserId());
                        if (user == null || user.is_locked || !context.Principal.IsInRole(user.role))
                            context.Fail("Tài khoản không còn hiệu lực với token này.");
                        return Task.CompletedTask;
                    }
                };
            });
            services.AddAuthorization();
        }

        /// <summary>Controllers và Swagger cho AdminAPI, NguoiDungAPI.</summary>
        public static void AddApi(this IServiceCollection services)
        {
            services.AddControllers().ConfigureApiBehaviorOptions(options =>
            {
                // Dữ liệu gửi lên sai: trả { message, errors } để giao diện hiện lỗi từng ô
                options.InvalidModelStateResponseFactory = context => new BadRequestObjectResult(new
                {
                    message = "Thông tin chưa hợp lệ, vui lòng kiểm tra lại.",
                    errors = context.ModelState
                        .Where(entry => entry.Value.Errors.Count > 0)
                        .ToDictionary(entry => entry.Key, entry => entry.Value.Errors.Select(error => error.ErrorMessage))
                });
            });

            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                // Nút Authorize trên Swagger: dán token lấy từ /api/login của Gateway
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    [new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                    }] = Array.Empty<string>()
                });
            });
        }

        public static void UseApi(this WebApplication app)
        {
            app.UseMiddleware<ErrorMiddleware>();
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
        }
    }
}
