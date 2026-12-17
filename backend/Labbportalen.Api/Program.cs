using System.Threading.RateLimiting;
using Labbportalen.Api;
using Labbportalen.Application;
using Labbportalen.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();

var connectionString =
    builder.Configuration.GetConnectionString("LabDb")
    ?? "Data Source=" + Path.Combine(
        builder.Environment.ContentRootPath,
        "labbportalen.db");

builder.Services.AddDbContext<LabDbContext>(
    options => options.UseSqlite(connectionString));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPasswordVerifier, PasswordService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ICatalogRepository, CatalogRepository>();
builder.Services.AddScoped<IBookingStore, BookingStore>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<IBookingHistoryStore, BookingHistoryStore>();
builder.Services.AddScoped<BookingHistoryService>();
builder.Services.AddScoped<IBookingApprovalStore, BookingApprovalStore>();
builder.Services.AddScoped<BookingApprovalService>();
builder.Services.AddScoped<ITrainingStore, TrainingStore>();
builder.Services.AddScoped<TrainingService>();
builder.Services.AddScoped<IFaultStore, FaultStore>();
builder.Services.AddScoped<FaultService>();
builder.Services.AddScoped<INotificationStore, NotificationStore>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<IStatisticsStore, StatisticsStore>();
builder.Services.AddScoped<StatisticsService>();
builder.Services.AddScoped<IAdminInstrumentStore, AdminInstrumentStore>();
builder.Services.AddScoped<AdminInstrumentService>();
builder.Services.AddScoped<JwtService>();

builder.Services.AddSingleton<JwtSettings>(services =>
{
    var config = services.GetRequiredService<IConfiguration>();
    var secret = config["Jwt:Key"]
        ?? throw new InvalidOperationException("JWT key is missing.");

    var bytes = Convert.FromBase64String(secret);

    if (bytes.Length < 32)
        throw new InvalidOperationException("JWT key is too short.");

    return new JwtSettings(bytes, "Labbportalen", "Labbportalen");
});

builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

builder.Services.AddOptions<JwtBearerOptions>(
    JwtBearerDefaults.AuthenticationScheme)
    .Configure<JwtSettings>((options, jwt) =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwt.Issuer,
                ValidateAudience = true,
                ValidAudience = jwt.Audience,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey =
                    new SymmetricSecurityKey(jwt.Key),
                ValidAlgorithms =
                    new[] { SecurityAlgorithms.HmacSha256 },
                RoleClaimType = "role",
                NameClaimType = "name",
                ClockSkew = TimeSpan.Zero
            };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var auth = context.HttpContext.RequestServices
                    .GetRequiredService<AuthService>();

                if (!int.TryParse(context.Principal?
                    .FindFirst("sub")?.Value, out var id))
                {
                    context.Fail("Invalid user.");
                    return;
                }

                var user = await auth.GetUserAsync(id);

                if (user is null || user.Role !=
                    context.Principal?.FindFirst("role")?.Value)
                    context.Fail("Invalid user or role.");
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;

    options.AddPolicy("login", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString()
                ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

app.UseExceptionHandler();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<LabDbContext>();

    await db.Database.MigrateAsync();

    if (app.Environment.IsDevelopment()
        || app.Configuration.GetValue<bool>("Demo:Enabled"))
        {
        await SeedData.SeedUsersAsync(db);
        await CatalogSeed.InitializeAsync(db);
        await ScheduleSeed.InitializeAsync(db);
    }
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRouting();
app.UseCors("Frontend");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" })).AllowAnonymous();

app.Run();

public partial class Program { }












