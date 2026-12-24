using Common;
using Microsoft.AspNetCore.Authorization;
using Model;

// API cho nhân viên và Admin. Swagger: http://localhost:5001/swagger
var builder = WebApplication.CreateBuilder(args);

builder.AddSharedConfig();
builder.Services.AddBusiness();
builder.Services.AddJwt(builder.Configuration, checkAccount: true);
builder.Services.AddApi();

// Controller nào quên ghi [Authorize] thì vẫn chỉ nhân viên và Admin gọi được
builder.Services.AddAuthorization(options =>
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireRole(Role.Staff, Role.Admin).Build());

var app = builder.Build();
app.UseApi();
app.Run();
