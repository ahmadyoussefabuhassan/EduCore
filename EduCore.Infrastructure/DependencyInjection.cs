using EduCore.Application.Abstractions.Authentication;
using EduCore.Application.Abstractions.Cashing;
using EduCore.Application.Abstractions.Clock;
using EduCore.Application.Abstractions.Email;
using EduCore.Application.Abstractions.Files;
using EduCore.Domain.Abstractions;
using EduCore.Domain.Abstractions.Settings;
using EduCore.Domain.Attendances;
using EduCore.Domain.Categories;
using EduCore.Domain.Certificates;
using EduCore.Domain.Courses;
using EduCore.Domain.Enrollments;
using EduCore.Domain.Instructors;
using EduCore.Domain.Notifications;
using EduCore.Domain.Payments;
using EduCore.Domain.Roles;
using EduCore.Domain.Sessions;
using EduCore.Domain.Students;
using EduCore.Domain.Transactions;
using EduCore.Domain.Users;
using EduCore.Domain.Wallets;
using EduCore.Infrastructure.Authentication;
using EduCore.Infrastructure.Cashing;
using EduCore.Infrastructure.Clock;
using EduCore.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EduCore.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services,
            IConfiguration configuration)
        {
            var connection = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("Connection string 'Database' is not configured."); 
            services.AddDbContext<ApplicationDbContext>(options => 
            {
                options.UseSqlServer(connection);
            });
            services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));
            services.Configure<MailSettings>(configuration.GetSection("MailSettings"));
            var redisConnectionString = configuration["RedisSettings:ConnectionString"];
            var jwtSection = configuration.GetSection("JWT");
            var jwtSettings = jwtSection.Get<JwtSettings>()
                ?? throw new InvalidOperationException("JWT settings are not configured in appsettings.json");
            services.AddSingleton<IConnectionMultiplexer>(sp =>
                ConnectionMultiplexer.Connect(redisConnectionString!));
            // Register repositories
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IUserRepository , UserRepository>();
            services.AddScoped<IInstructorRepository , InstructorRepository>();
            services.AddScoped<IStudentRepository, StudentRepository>();
            services.AddScoped<IRoleRepository , RoleRepository>();
            services.AddScoped<IAttendanceRepository , AttendanceRepository>();
            services.AddScoped<ICategoryRepository , CategoryRepository>();
            services.AddScoped<ICertificateRepository, CertificateRepository>();
            services.AddScoped<ICourseRepository , CourseRepository>();
            services.AddScoped<IEnrollmentRepository , EnrollmentRepository>();
            services.AddScoped<INotificationRepository , NotificationRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<ISessionRepository, SessionRepository>();
            services.AddScoped<IWalletRepository, WalletRepository>();
            services.AddScoped<ITransactionRepository , TransactionRepository>();
            // Register Unit of Work
            services.AddScoped<IUnitOfWork>(s => s.GetRequiredService<ApplicationDbContext>());
            // Register other services like file handling, JWT service, etc. if needed
            services.AddScoped<ICasheService, CasheService>();
            services.AddSingleton<IOtpService , OtpService>();
            services.AddScoped<IRefreshTokenService , RefreshTokenService>();
            services.AddSingleton<IFileService , Files.FileService>();
            services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
            services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
            services.AddTransient<IEmailService, Email.EmailService>();
            // Register Settings JWT
            services.Configure<JwtSettings>(jwtSection);
            services.AddAuthentication(options => 
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = false,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Issuer)),
                    ClockSkew = TimeSpan.FromMinutes(5),
                    NameClaimType = JwtRegisteredClaimNames.Sub,
                    RoleClaimType = ClaimTypes.Role
                };
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var authHeader = context.Request.Headers["Authorization"].ToString();
                        if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                        {
                            context.Token = authHeader.Substring("Bearer ".Length).Trim();
                        }
                        return Task.CompletedTask;
                    }
                };
            });
            return services;
        }
    }
}
