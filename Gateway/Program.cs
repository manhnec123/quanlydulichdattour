using Common;
using Gateway;
using Microsoft.Extensions.FileProviders;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

// Cửa vào duy nhất của hệ thống: http://localhost:5000
var builder = WebApplication.CreateBuilder(args);

builder.AddSharedConfig();
builder.Services.AddBusiness();
builder.Services.AddJwt(builder.Configuration, checkAccount: false);

// Bảng định tuyến nằm trong ocelot.json
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);
builder.Services.AddOcelot(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<ErrorMiddleware>();

// Giao diện HTML/CSS/JS trong wwwroot. Cùng địa chỉ với Gateway nên không cần CORS.
app.UseDefaultFiles();
app.UseStaticFiles();

// Ảnh tour do AdminAPI tải lên
app.UseStaticFiles(new StaticFileOptions
{
    RequestPath = "/uploads",
    FileProvider = new PhysicalFileProvider(ImageStore.GetFolder(app.Environment))
});

// Cấu hình mà giao diện cần. Khóa Google Maps vốn nằm ở trình duyệt, hãy giới hạn tên miền cho khóa.
app.Map("/api/config", branch => branch.Run(context =>
    context.Response.WriteAsJsonAsync(new { google_maps_key = app.Configuration["GoogleMaps:ApiKey"] ?? "" })));

app.UseMiddleware<JwtMiddleware>(); // POST /api/login
await app.UseOcelot();              // các đường dẫn còn lại
app.Run();
