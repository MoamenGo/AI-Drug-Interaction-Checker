#nullable enable

using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using DrugInteractionChecker.API.Middleware;
using DrugInteractionChecker.API.Services;
using DrugInteractionChecker.Domain.Entities;
using DrugInteractionChecker.Domain.Interfaces;
using DrugInteractionChecker.Infrastructure.Data;
using DrugInteractionChecker.Infrastructure.ExternalClients;
using DrugInteractionChecker.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ── 1. PostgreSQL ──────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")));

// ── 2. ASP.NET Core Identity ───────────────────────────────────
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 8;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// ── 3. JWT Bearer Authentication ───────────────────────────────
var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? "CHANGE_THIS_TO_A_256_BIT_SECRET_IN_PRODUCTION";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = "DrugInteractionChecker",
        ValidAudience = "DrugInteractionChecker",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
    };
});

builder.Services.AddAuthorization();

// ── 4. Memory Cache ────────────────────────────────────────────
builder.Services.AddMemoryCache();

// ── 5. Rate Limiter ────────────────────────────────────────────
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("api", limiterOptions =>
    {
        limiterOptions.PermitLimit = 30;
        limiterOptions.Window = TimeSpan.FromMinutes(1);
        limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        limiterOptions.QueueLimit = 5;
    });

    options.RejectionStatusCode = 429;
});

// ── 6. CORS ────────────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// ── 7. HttpClient for Claude ───────────────────────────────────
builder.Services.AddHttpClient("ClaudeClient", client =>
{
    client.BaseAddress = new Uri("https://api.anthropic.com");
    client.Timeout = TimeSpan.FromSeconds(60);
});

// ── 8. HttpClient for OpenFDA ──────────────────────────────────
builder.Services.AddHttpClient("OpenFdaClient", client =>
{
    client.BaseAddress = new Uri("https://api.fda.gov");
    client.Timeout = TimeSpan.FromSeconds(30);
});

// ── DI: Repositories ───────────────────────────────────────────
builder.Services.AddScoped<DrugRepository>();
builder.Services.AddScoped<PatientRepository>();
builder.Services.AddScoped<AuditRepository>();

// ── DI: External Clients ───────────────────────────────────────
builder.Services.AddScoped<OpenFdaClient>();
builder.Services.AddScoped<ClaudeHttpClient>();

// ── DI: Services ───────────────────────────────────────────────
builder.Services.AddScoped<IClaudeAiService, ClaudeAiService>();
builder.Services.AddScoped<IDrugLookupService, DrugLookupService>();
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<InteractionScoringService>();
builder.Services.AddScoped<PdfReportService>();
builder.Services.AddScoped<CacheService>();

// ── Controllers + OpenAPI ──────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// ── Middleware Pipeline ────────────────────────────────────────

// 10. Global error handling
app.UseMiddleware<ErrorHandlingMiddleware>();

// Rate limit logging
app.UseMiddleware<RateLimitMiddleware>();

// 11. Rate limiter
app.UseRateLimiter();

// CORS
app.UseCors("AllowFrontend");

// OpenAPI + Scalar docs
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// 9. Scalar at /scalar
app.MapScalarApiReference(options =>
{
    options.WithTitle("Drug Interaction Checker API");
    options.WithTheme(ScalarTheme.Purple);
});

app.UseAuthentication();
app.UseAuthorization();

// JWT middleware for extra claims processing
app.UseMiddleware<JwtMiddleware>();

app.MapControllers().RequireRateLimiting("api");

// ── Database Migration on Startup ──────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        await dbContext.Database.MigrateAsync();
        logger.LogInformation("Database migrated successfully.");

        // Seed roles
        string[] roles = { "Pharmacist", "Doctor", "Admin" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
                logger.LogInformation("Created role: {Role}", role);
            }
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error during database migration.");
    }
}

app.Run();

// Make Program accessible for integration tests
public partial class Program { }
