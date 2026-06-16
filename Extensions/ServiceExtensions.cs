using System.Text; using Microsoft.AspNetCore.Authentication.JwtBearer; using Microsoft.IdentityModel.Tokens; using Microsoft.OpenApi.Models; using FluentValidation.AspNetCore; using TenderManagementAPI.Configurations; using TenderManagementAPI.Data; using TenderManagementAPI.Repositories; using TenderManagementAPI.Repositories.Interfaces; using TenderManagementAPI.Services; using TenderManagementAPI.Services.Interfaces; using TenderManagementAPI.Validators;
namespace TenderManagementAPI.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ITenderService, TenderService>();
            services.AddScoped<ISubmissionService, SubmissionService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IFileStorageService, FileStorageService>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            return services;
        }
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ITenderRepository, TenderRepository>();
            services.AddScoped<ISubmissionRepository, SubmissionRepository>();
            return services;
        }
        public static IServiceCollection AddDatabase(this IServiceCollection services) => services.AddSingleton<SqliteDbContext>();
        public static IServiceCollection AddAuthenticationAndJwt(this IServiceCollection services, IConfiguration config)
        {
            var jwt = config.GetSection("JwtSettings").Get<JwtSettings>();
            var key = Encoding.ASCII.GetBytes(jwt.Secret);
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
            {
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });
            services.Configure<JwtSettings>(config.GetSection("JwtSettings"));
            return services;
        }
        public static IServiceCollection AddValidators(this IServiceCollection services)
        {
            services.AddFluentValidationAutoValidation();
            services.AddScoped<LoginValidator>(); services.AddScoped<RegisterValidator>();
            services.AddScoped<SubmissionCreateValidator>(); services.AddScoped<AutoSaveValidator>();
            return services;
        }
        public static IServiceCollection AddSwaggerGenWithAuth(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Tender Management API", Version = "v1" });
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT: Bearer {token}",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement { { new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }, Array.Empty<string>() } });
            });
            return services;
        }
        public static async Task InitializeDatabaseAsync(this IServiceProvider sp) => await DbInitializer.InitializeAsync(sp);
    }
}
