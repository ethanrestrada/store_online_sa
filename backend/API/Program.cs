using API;
using API.Security;
using Business.Interfaces.Usuarios;
using Business.Utils;
using Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
ConfigurationValidation.Validate(builder.Configuration);

builder.Services.AddDbContext<AppDbContext>(options =>
    options
        .UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
        .UseSnakeCaseNamingConvention());

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173", "http://localhost:5174")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddControllers(options => options.Filters.Add<BusinessExceptionFilter>())
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddSingleton<BackupExecutionLock>();
builder.Services.AddSingleton(API.Backups.BackupScheduleOptions.Read(builder.Configuration));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddHostedService<API.Backups.BackupScheduler>();
builder.Services.AddScoped<Common.Interfaces.IDatabaseBackupExporter, Data.Backups.PostgresBackupExporter>();
builder.Services.AddScoped<IBackupService>(provider => new BackupService(
    provider.GetRequiredService<Common.Interfaces.IDatabaseBackupExporter>(),
    provider.GetRequiredService<IBackupStorage>(),
    builder.Configuration["Backup:Enabled"]?.Equals("true", StringComparison.OrdinalIgnoreCase) == true,
    provider.GetRequiredService<BackupExecutionLock>()));
builder.Services.AddScoped<IBackupStorage, API.Storage.SupabaseBackupStorage>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApplicationServices();
builder.Services.AddScoped<ITokenService, JwtTokenService>();
builder.Services.AddScoped<AccountTokenEvents>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentActor, HttpCurrentActor>();

var jwtSecret = builder.Configuration["Jwt:Secret"];

if (string.IsNullOrWhiteSpace(jwtSecret) || Encoding.UTF8.GetByteCount(jwtSecret) < 32)
    throw new InvalidOperationException("La clave JWT (Jwt:Secret) debe tener al menos 32 bytes.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.EventsType = typeof(AccountTokenEvents);
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            RoleClaimType = "role",
            NameClaimType = "name",
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256]
        };
    });

builder.Services.AddAuthorization(options =>
{
    var employee = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser().RequireClaim("actor_type", "employee").Build();
    options.DefaultPolicy = employee;
    options.FallbackPolicy = employee;
    options.AddPolicy(SecurityPolicies.Employee, employee);
    options.AddPolicy(SecurityPolicies.Customer, policy => policy
        .RequireAuthenticatedUser().RequireClaim("actor_type", "customer"));
    options.AddPolicy(SecurityPolicies.Administrator, policy => policy
        .RequireAuthenticatedUser().RequireClaim("actor_type", "employee")
        .RequireRole("administrador"));
    options.AddPolicy(SecurityPolicies.CustomerOrEmployee, policy => policy
        .RequireAuthenticatedUser().RequireClaim("actor_type", "customer", "employee"));
    options.AddPolicy(SecurityPolicies.CatalogManager, policy => policy
        .RequireAuthenticatedUser().RequireClaim("actor_type", "employee")
        .RequireRole("administrador", "gerente"));
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", context => System.Threading.RateLimiting.RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown", _ => new System.Threading.RateLimiting.FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
            AutoReplenishment = true
        }));
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowReactApp");
app.UseHttpsRedirection();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { }
