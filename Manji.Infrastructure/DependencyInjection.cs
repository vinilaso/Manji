using Manji.Application.Abstractions.Email;
using Manji.Application.Abstractions.Files;
using Manji.Application.Abstractions.Identity;
using Manji.Domain.Abstractions.Database;
using Manji.Domain.Abstractions.Files.Repositories;
using Manji.Domain.Abstractions.Gallery.Repositories;
using Manji.Domain.Abstractions.Identity.Repositories;
using Manji.Domain.Abstractions.Identity.Services;
using Manji.Domain.Abstractions.Music.Recommendations;
using Manji.Domain.Abstractions.Music.Repositories;
using Manji.Domain.Abstractions.Music.Services;
using Manji.Domain.Abstractions.Security;
using Manji.Domain.Entities.Identity;
using Manji.Infrastructure.Database;
using Manji.Infrastructure.Email;
using Manji.Infrastructure.Repositories.Files;
using Manji.Infrastructure.Repositories.Gallery;
using Manji.Infrastructure.Repositories.Identity;
using Manji.Infrastructure.Repositories.Music;
using Manji.Infrastructure.Services.Files;
using Manji.Infrastructure.Services.Identity;
using Manji.Infrastructure.Services.Music.Deezer;
using Manji.Infrastructure.Services.Music.Recommendations;
using Manji.Infrastructure.Services.Security;
using Manji.Infrastructure.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Net.Http.Headers;

namespace Manji.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            return services
                .AddSQLServer(configuration)
                .AddIdentity()
                .AddRepositories()
                .AddEmail()
                .AddMusicServices()
                .AddLocalServices()
                .AddFileStorage();
        }

        private static IServiceCollection AddSQLServer(this IServiceCollection services, IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("Manji") ?? throw new InvalidOperationException("Connection string is not set.");

            services.AddDbContext<ManjiContext>(
                options => options.UseSqlServer(connectionString, builder => builder.MigrationsAssembly("Manji.Infrastructure"))
            );

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }

        private static IServiceCollection AddIdentity(this IServiceCollection services)
        {
            services
                .AddIdentityCore<User>(options =>
                {
                    options.User.RequireUniqueEmail = true;

                    options.Password.RequiredLength = 6;
                    options.Password.RequireDigit = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireNonAlphanumeric = true;

                    options.Lockout.AllowedForNewUsers = true;
                    options.Lockout.MaxFailedAccessAttempts = 5;
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                })
                .AddEntityFrameworkStores<ManjiContext>()
                .AddSignInManager()
                .AddDefaultTokenProviders();

            services
                .Configure<DataProtectionTokenProviderOptions>(options =>
                {
                    options.TokenLifespan = TimeSpan.FromHours(1);
                });

            services
                .AddOptions<JWTSettings>()
                .BindConfiguration(JWTSettings.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer();

            services
                .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
                .Configure<IOptions<JWTSettings>>((options, jwtSettings) =>
                {
                    JWTSettings jwt = jwtSettings.Value;

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwt.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwt.Audience,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(jwt.GetKeyBytes()),
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromSeconds(30)
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            if (string.IsNullOrWhiteSpace(context.Token) && context.Request.Cookies.TryGetValue("__Host-manji_access", out string? token))
                            {
                                context.Token = token;
                            }

                            return Task.CompletedTask;
                        }
                    };
                });

            services.AddAuthorization();

            services.AddScoped<IAuthTokenService, AuthTokenService>();
            services.AddScoped<IIdentityService, IdentityService>();

            return services;
        }

        private static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IAccessRequestRepository, AccessRequestRepository>();
            services.AddScoped<IUserRepository, UserRepository>();

            services.AddScoped<IArtistRepository, ArtistRepository>();
            services.AddScoped<IGenreRepository, GenreRepository>();
            services.AddScoped<IMusicPreferencesRepository, MusicPreferencesRepository>();
            services.AddScoped<IAlbumRepository, AlbumRepository>();
            services.AddScoped<ITrackRepository, TrackRepository>();
            services.AddScoped<IDailyTrackRepository, DailyTrackRepository>();

            services.AddScoped<ICollectionRepository, CollectionRepository>();
            services.AddScoped<IMemoryRepository, MemoryRepository>();

            services.AddScoped<IStoredFileRepository, StoredFileRepository>();

            return services;
        }

        private static IServiceCollection AddEmail(this IServiceCollection services)
        {
            services.AddOptions<EmailSettings>()
                .BindConfiguration(EmailSettings.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddSingleton<IEmailQueue, InMemoryEmailQueue>(services => new InMemoryEmailQueue(500));
            services.AddHttpClient<IEmailService, ResendEmailService>((services, client) =>
            {
                EmailSettings settings = services.GetRequiredService<IOptions<EmailSettings>>().Value;

                client.BaseAddress = new Uri("https://api.resend.com");
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", settings.ApiKey);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("manji-webapp", "1.0"));
            });

            return services;
        }

        private static IServiceCollection AddMusicServices(this IServiceCollection services)
        {
            services.AddHttpClient<IMusicCatalog, DeezerMusicCatalog>(client =>
            {
                client.BaseAddress = DeezerMusicCatalog.BaseAddress;
                client.Timeout = TimeSpan.FromSeconds(10);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            });

            services.AddOptions<OpenRouterSettings>()
                .BindConfiguration(OpenRouterSettings.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddHttpClient<IDailyTrackProvider, OpenRouterDailyTrackProvider>(client =>
            {
                client.BaseAddress = OpenRouterDailyTrackProvider.BaseAddress;
                client.Timeout = TimeSpan.FromSeconds(60);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("manji-webapp", "1.0"));
            });

            return services;
        }

        private static IServiceCollection AddLocalServices(this IServiceCollection services)
        {
            services.AddSingleton<ISecureTokenGenerator, SHA256SecureTokenGenerator>();
            return services;
        }

        private static IServiceCollection AddFileStorage(this IServiceCollection services)
        {
            services.AddOptions<FileStorageSettings>()
                .BindConfiguration(FileStorageSettings.SectionName)
                .ValidateDataAnnotations()
                .Validate(settings => Directory.Exists(settings.RootPath), "FileStorage:RootPath must be an existing directory.")
                .ValidateOnStart();

            services.AddSingleton<IFileTypeDetector, SignatureFileTypeDetector>();
            services.AddSingleton<IFileUploadLimits, FileUploadLimits>();
            services.AddSingleton<IFileStorage, LocalFileStorage>();

            return services;
        }
    }
}
