using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using PoultryMonitoringSystem.API.Infrastructure;
using PoultryMonitoringSystem.Core.Interfaces;
using PoultryMonitoringSystem.Infrastructure.DependencyInjection;
using PoultryMonitoringSystem.Infrastructure.Identity;
using PoultryMonitoringSystem.Infrastructure.Models;
using PoultryMonitoringSystem.Infrastructure.Services;
using System.Threading.RateLimiting;

namespace PoultryMonitoringSystem.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddCors(options => options.AddPolicy("ReactFrontend", policy => policy
                .WithOrigins("http://localhost:5173", "https://localhost:5173",
                             "http://localhost:3000", "https://localhost:3000")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials()));

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

            builder.Services.AddDbContext<PoultryMonitoringDBContext>(o => o.UseSqlServer(connectionString));
            builder.Services.AddDbContext<IdentityDbContext>(o => o.UseSqlServer(connectionString,
                sql => sql.MigrationsHistoryTable("__IdentityMigrationsHistory")));

            builder.Services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 10;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<IdentityDbContext>()
                .AddSignInManager();

            builder.Services.AddJwtAuthentication(builder.Configuration);
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddScheme<AuthenticationSchemeOptions, DeviceKeyAuthenticationHandler>(
                    DeviceKeyAuthenticationHandler.SchemeName, null);

            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IFarmAccessService, FarmAccessService>();
            builder.Services.AddScoped<RefreshTokenService>();
            builder.Services.AddScoped<FarmerService>();
            builder.Services.AddScoped<FarmStructureService>();
            builder.Services.AddScoped<DeviceService>();
            builder.Services.AddScoped<SensorService>();
            builder.Services.AddScoped<RoleSeeder>();
            builder.Services.AddScoped<AdminSeeder>();
            builder.Services.AddScoped<SensorReadingService>();
            builder.Services.AddExceptionHandler<ApiExceptionHandler>();
            builder.Services.AddProblemDetails();
            builder.Services.AddScoped<ReadingQueryService>();

            builder.Services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.AddPolicy("auth", context => RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
            });

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "Poultry Monitoring System API", Version = "v1" });
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter your JWT token here."
                });
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                        },
                        Array.Empty<string>()
                    }
                });
            });

            var app = builder.Build();

            await using (var scope = app.Services.CreateAsyncScope())
            {
                await scope.ServiceProvider.GetRequiredService<RoleSeeder>().SeedAsync();

                if (args.Contains("--seed-admin"))
                {
                    await scope.ServiceProvider.GetRequiredService<AdminSeeder>().SeedAsync();
                    return;
                }
            }

            app.UseExceptionHandler();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                app.MapOpenApi();
            }
            else
            {
                app.UseHsts();
            }

            // Local network testing (ESP32) uses plain HTTP in Development.
            if (!app.Environment.IsDevelopment())
            {
                app.UseHttpsRedirection();
            }
            app.UseCors("ReactFrontend");
            app.UseRateLimiter();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}