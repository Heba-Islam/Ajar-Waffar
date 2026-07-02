
using Ajar_Waffer.API.CustomMiddleWares;
using Ajar_Waffer.API.Extensions;
using Ajar_Waffer.API.Factories;
using Ajar_Waffer.API.Hubs;
using Ajar_Waffer.Domain.Entities.IdentityModule;
using Ajar_Waffer.Domain.Interfaces;
using Ajar_Waffer.Persistence.Data.DataSeed;
using Ajar_Waffer.Persistence.Data.DbContexts;
using Ajar_Waffer.Persistence.Repositories;
using Ajar_Waffer.Services;
using Ajar_Waffer.Services.AIServices;
using Ajar_Waffer.Services.BackgroundJobs;
using Ajar_Waffer.ServicesAbstraction;
using Domain.Interfaces;
using ECommerce.Services.MappingProfiles;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Hangfire;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System;
using System.Text;

namespace Ajar_Waffer.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<Ajar_WafferDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                return ConnectionMultiplexer.Connect(
                    builder.Configuration.GetConnectionString("RedisConnection")!
                );
            });

            builder.Services.AddAutoMapper(typeof(ServiceAssemblyReference).Assembly);

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IItemService, ItemService>();
            builder.Services.AddScoped<ICacheRepository, CacheRepository>();
            builder.Services.AddScoped<ICacheService, CacheService>();
            builder.Services.AddScoped<IReportService, ReportService>();
            builder.Services.AddHttpClient<IGeminiClient, GeminiClient>();


            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = ApiResponseFactory.GenerateApiValidationResponse;
            });

            builder.Services.AddDataProtection();
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 5;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<Ajar_WafferDbContext>()
            .AddDefaultTokenProviders();
            builder.Services.AddScoped<IFileStorageService, CloudinaryService>();
            builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
            builder.Services.AddScoped<IEmailService, EmailService>();
            builder.Services.AddScoped<IOtpRepository, OtpRepository>();
            builder.Services.AddHttpClient<IOAuthService, OAuthService>();
            builder.Services.AddAuthentication(option =>
            {
                option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(option =>
            {
                option.SaveToken = true;
                option.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["JwtOptions:Issuer"],
                    ValidAudience = builder.Configuration["JwtOptions:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtOptions:SecretKey"]!))
                };
                option.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var token = context.Request.Query["access_token"];
                        if (!string.IsNullOrEmpty(token) &&
                            context.HttpContext.Request.Path.StartsWithSegments("/chatHub"))
                        {
                            context.Token = token;
                        }
                        return Task.CompletedTask;
                    }
                };
            }).AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
            {
                options.LoginPath = "/Admin/Login";
                options.AccessDeniedPath = "/Admin/Login";
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.Name = "AjarWafarAdmin";
            });
            builder.Services.AddAuthorization();
            builder.Services.AddRazorPages();
            builder.Services.AddSignalR();

            builder.Services.AddScoped<IChatService, ChatService>();
            builder.Services.AddScoped<INotificationService, NotificationService>();
            builder.Services.AddScoped<IUserNotificationService, UserNotificationService>();
            builder.Services.AddScoped<IDeviceService, DeviceService>();
            builder.Services.AddSingleton<IFcmService, FcmService>();

            builder.Services.AddScoped<IReviewService, ReviewService>();
            builder.Services.AddScoped<IRentalRequestService, RentalRequestService>();
            builder.Services.AddScoped<IFavoriteItemService, FavoriteItemService>();

            builder.Services.AddScoped<IDataIntializer, DataInitializer>();


            var firebasePath = builder.Configuration["Firebase:JsonPath"];

            var fullPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                firebasePath!
            );

            if (FirebaseApp.DefaultInstance is null)
            {
                FirebaseApp.Create(new AppOptions()
                {
                    Credential = GoogleCredential.FromFile(fullPath)
                });
            }
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                );
            });
            // add Hangfire

            builder.Services.AddHangfire(config => config
                   .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                   .UseSimpleAssemblyNameTypeSerializer()
                   .UseRecommendedSerializerSettings()
                   .UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection"))); // ?

            builder.Services.AddHangfireServer(options =>
            {
                options.WorkerCount = 3; // One worker per job
                options.Queues = new[] { "critical", "default" };
            });


            builder.Services.AddScoped<RentalCompletionJob>();
            builder.Services.AddScoped<RentalStartingJob>();


            var app = builder.Build();
            
            await app.MigrateDatabaseAsync();
            await app.SeedDataAsync();

            // Configure the HTTP request pipeline.
            //if (app.Environment.IsDevelopment())
           // {
                app.UseSwagger();
                app.UseSwaggerUI();
           // }
            app.UseMiddleware<CustomExceptionHandlerMiddleWare>();
            app.UseStaticFiles();
            app.UseHttpsRedirection();

            app.UseCors("AllowAll");

            app.MapHub<ChatHub>("/chatHub");

            app.UseCookiePolicy(new CookiePolicyOptions
            {
                MinimumSameSitePolicy = SameSiteMode.Lax,
                Secure = CookieSecurePolicy.SameAsRequest
            });
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapRazorPages();

            app.MapControllers();

            app.UseHangfireDashboard();
            RecurringJob.AddOrUpdate<RentalCompletionJob>(
                "complete-expired-rentals",
                job => job.ExecuteAsync(),
                "0 0 * * *"
            );
            RecurringJob.AddOrUpdate<RentalStartingJob>(
                "start-scheduled-rentals",
                job => job.ExecuteAsync(),
                "5 0 * * *"
            );
            RecurringJob.AddOrUpdate<RentalsExpirationJob>(
                "expire-pending-rentals",
                job => job.ExecuteAsync(),
                "10 0 * * *"
            );
            app.MapGet("/health", () => Results.Ok("alive"));
            app.Run();
        }
    }
}
