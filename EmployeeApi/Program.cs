
using EmployeeApi.Middlewares;
using EmployeeApplication.Interfaces;
using EmployeeApplication.Services;
using EmployeeInfrastructure;
using EmployeeInfrastructure.Data;
using EmployeeInfrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Security.Claims;
using System.Text;
using Hangfire;
using EmployeeInfrastructure.Jobs;

var builder = WebApplication.CreateBuilder(args);

#region Dependency Injection
builder.Services.AddInfrastructure();
builder.Services.AddScoped<IJWTTokenService, JWTTokenService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
#endregion
#region Controllers
builder.Services.AddControllers();
#endregion
#region Swagger
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token"
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});
#endregion
#region Database
builder.Services.AddDbContext<ApplicationDbContext>(op =>
{
    op.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
#endregion
#region Hangfire
var hangfireConnection = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddHangfire(configuration =>
{
    configuration.UseSqlServerStorage(hangfireConnection);
});
builder.Services.AddHangfireServer();
#endregion
#region Authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(key),

            ClockSkew = TimeSpan.Zero
        };
    });
#endregion
#region Authorization
//policy based auth
builder.Services.AddAuthorization(op =>
{
    //op.AddPolicy("AdminOnly", policy => policy.RequireRole("admin"));
    //op.AddPolicy("AdminEmail", policy => policy.RequireClaim(ClaimTypes.Email, "priya@gmail.com"));
    //op.AddPolicy("EmployeeOnly", policy =>
    //{
    //    policy.RequireRole("employee");
    //    policy.RequireClaim(ClaimTypes.Email, "test@gmail.com");
    //    policy.RequireClaim(ClaimTypes.Email, "test@gmail.com");
    //});
    //op.AddPolicy("EmployeeOrAdmin", policy =>
    //{
    //    policy.RequireRole("employee", "admin");
    //    policy.RequireClaim(ClaimTypes.Email, "test@gmail.com");
    //});
    op.AddPolicy("DepartmentEmailOnly", policy =>
    {
        policy.RequireClaim(ClaimTypes.Email, "test@gmail.com");
    });
    op.AddPolicy("AdminWithEmail", policy =>
    {
        policy.RequireRole("admin");
        policy.RequireClaim(ClaimTypes.Email, "priya@gmail.com");
    });
});

#endregion

var app = builder.Build();

#region Middleware
// Configure the HTTP request pipeline.
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<GlobalExceptionMiddleware>();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseHangfireDashboard();
}
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
#endregion

app.Run();
