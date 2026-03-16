using Chat.Api.Application.Helpers;
using Chat.Api.Application.Jobs;
using Chat.Api.Application.Repositories;
using Chat.Api.Application.RuleEngines;
using Chat.Api.Application.Services.Auth;
using Chat.Api.Application.Services.Auth.Authentication;
using Chat.Api.Application.Services.FileStorage;
using Chat.Api.Application.Services.FileStorage.Contracts;
using Chat.Api.Application.Services.Localization;
using Chat.Api.Application.Services.Messages;
using Chat.Api.Application.Services.Notifications;
using Chat.Api.Application.Services.Rooms;
using Chat.Api.Application.Services.RoomUsers;
using Chat.Api.Application.Services.SimpleUsers;
using Chat.Api.Converters;
using Chat.Api.Domain.Entities;
using Chat.Api.Domain.Enums;
using Chat.Api.Filters;
using Chat.Api.Infrastructure.Extensions;
using Chat.Api.Infrastructure.Persistence;
using Chat.Api.Infrastructure.Repositories;
using Chat.Api.Infrastructure.RuleEngines;
using Chat.Api.Middlewares;
using Chat.Api.Services;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Minio;
using Npgsql;
using System.Net;
using System.Reflection;
using System.Text.Json.Serialization;

namespace Chat.Api;

public static class Dependencies
{
    public static WebApplicationBuilder ConfigureKestrel(this WebApplicationBuilder builder)
    {
        builder.Services.Configure<KestrelServerOptions>(options => { options.Limits.MaxRequestBodySize = null; });
        builder.WebHost.ConfigureKestrel(options => { options.Limits.MaxRequestBodySize = long.MaxValue; });
        builder.Services.Configure<FormOptions>(options => { options.MultipartBodyLengthLimit = 968_435_456; });
        builder.WebHost.UseKestrel();
        builder.Services.Configure<ForwardedHeadersOptions>(o =>
        {
            o.ForwardedHeaders =
                ForwardedHeaders.XForwardedFor |
                ForwardedHeaders.XForwardedProto |
                ForwardedHeaders.XForwardedHost;
            o.KnownProxies.Add(IPAddress.Parse("127.0.0.1"));
            o.ForwardLimit = 2;
        });
        return builder;
    }

    public static WebApplicationBuilder ConfigureHostConfigurations(this WebApplicationBuilder builder)
    {
        _ = builder.Configuration.AddJsonFile(
            Path.Join(AppContext.BaseDirectory, $"appsettings.{builder.Environment.EnvironmentName}.json"),
            optional: false);
        _ = builder.Configuration.AddJsonFile(
            Path.Join(AppContext.BaseDirectory, "appsettings.json"),
            optional: false);
        builder.Configuration.AddEnvironmentVariables();
        return builder;
    }

    public static IServiceCollection ConfigureHangfire(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddHangfire(x =>
        {
            x.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UsePostgreSqlStorage(configuration.GetConnectionString("DefaultConnectionString"), new PostgreSqlStorageOptions
                {
                    SchemaName = "background",
                    PrepareSchemaIfNecessary = true
                });
        });
        services.AddHangfireServer();
        return services;
    }

    public static IServiceCollection ConfigureJobs(this IServiceCollection services)
    {
        return services;
    }

    public static IServiceCollection ConfigureServices(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddHttpClient();
        services.AddScoped<IHttpContextAccessorService, HttpContextAccessorService>();

        services.AddScoped<IRuleEngineService, RuleEngineService>();
        services.AddScoped<IFileService, MinioService>();
        services.AddScoped<ISimpleUserService, SimpleUserService>();
        services.AddScoped<IMessageService, MessageService>();
        services.AddScoped<IRoomService, RoomService>();
        services.AddScoped<IRoomUserService, RoomUserService>();
        services.AddScoped<IHubNotificationService, SignalRNotificationService>();


        services.AddScoped(typeof(IRepositoryBase<,>), typeof(RepositoryBase<,>));

        return services;
    }

    public static IServiceCollection ConfigureAuthentication(this IServiceCollection services)
    {
        services.ConfigureOptions<JwtOptionsSetup>();
        services.ConfigureOptions<JwtBearerOptionsSetup>();
        services.AddScoped<IJwtProvider, JwtProvider>();

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        services.AddTransient<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();

        return services;
    }

    public static IServiceCollection ConfigureLocalization(this IServiceCollection services)
    {
        services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        services.AddSingleton<ILocalizationService, JsonLocalizationService>();
        return services;
    }

    public static IServiceCollection ConfigureDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        var dataSourceBuilder = new NpgsqlDataSourceBuilder(configuration
            .GetConnectionString("DefaultConnectionString")).EnableDynamicJson();

        services.AddDbContextPool<AppDbContext>(optionsBuilder =>
        {
            optionsBuilder
                .UseNpgsql(dataSourceBuilder.Build())
                .UseSnakeCaseNamingConvention();
        });

        return services;
    }

    public static IServiceCollection ConfigureSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "Chat.Api", Version = "v1" });

            var xmlFile = $"{Assembly.GetEntryAssembly()!.GetName().Name}.xml";
            var xmlPath = Path.Join(AppContext.BaseDirectory, xmlFile);
            options.CustomSchemaIds(type => type.FullName);
            options.IncludeXmlComments(xmlPath);
            options.OperationFilter<MlfHeaderFilter>();
            options.OperationFilter<PermissionFilter>();
            options.SchemaFilter<EnumSchemaFilter>();
            options.OperationFilter<EnumOperationFilter>();

            var securityScheme = new OpenApiSecurityScheme
            {
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Description = "JWT Bearer Authentication",
                Name = "Jwt",
                Scheme = JwtBearerDefaults.AuthenticationScheme,
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = JwtBearerDefaults.AuthenticationScheme
                }
            };
            options.AddSecurityDefinition("Bearer", securityScheme);
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                { securityScheme, new List<string> { "Bearer" } }
            });
        });

        services.Configure<ApiBehaviorOptions>(options => { options.SuppressModelStateInvalidFilter = true; });
        services.AddCookiePolicy(options => { options.Secure = CookieSecurePolicy.Always; });

        return services;
    }

    public static IServiceCollection ConfigureControllers(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();

        services.Configure<RouteOptions>(options =>
        {
            options.LowercaseUrls = true;
            options.LowercaseQueryStrings = true;
            options.AppendTrailingSlash = true;
        });

        services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
        {
            var accessor = services.BuildServiceProvider().GetRequiredService<IHttpContextAccessor>();
            options.SerializerOptions.Converters.Add(new MultiLanguageFieldConverter(accessor));
        });

        services.AddControllers(options =>
        {
            options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
            options.Filters.Add<ModelValidationFilter>();
        }).AddJsonOptions(options =>
        {
            var sp = services.BuildServiceProvider();
            var accessor = sp.GetRequiredService<IHttpContextAccessor>();
            options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals;
            options.JsonSerializerOptions.Converters.Add(new MultiLanguageFieldConverter(accessor));
            options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        });

        return services;
    }

    public static IServiceCollection ConfigureCors(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddDefaultPolicy(policyBuilder =>
                policyBuilder
                    .AllowAnyOrigin()
                    .AllowAnyHeader()
                    .AllowAnyMethod());
        });
        return services;
    }

    public static IServiceCollection ConfigureGlobalExceptionHandler(this IServiceCollection services)
    {
        services.AddExceptionHandler<GlobalExceptionHandlerMiddleware>();
        services.AddProblemDetails();
        return services;
    }

    public static IServiceCollection ConfigureHealthChecks(this IServiceCollection services)
    {
        services.AddHealthChecks();
        return services;
    }

    public static async Task ApplyMigrationsAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();
        if (pendingMigrations.Any())
        {
            Console.WriteLine("Applying pending migrations...");
            await dbContext.Database.MigrateAsync();
            Console.WriteLine("Migrations applied successfully.");
        }
        else
        {
            Console.WriteLine("No pending migrations found.");
        }

        await app.MapEnumsToEntityAsync();
    }

    public static async Task<WebApplication> MapEnumsToEntityAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        await using var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        return app;
    }
}