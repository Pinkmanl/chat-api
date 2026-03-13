using Chat.Api;
using Chat.Api.Application.Helpers;
using Chat.Api.Application.Jobs;
using Chat.Api.Application.Services.FileStorage;
using Chat.Api.Filters;
using Chat.Api.Infrastructure.Persistence;
using Hangfire;
using Microsoft.OpenApi.Models;
using Minio;
using Swashbuckle.AspNetCore.SwaggerUI;

var builder = WebApplication.CreateBuilder(args);

builder
    .ConfigureKestrel()
    .ConfigureHostConfigurations();

builder.Services
    .ConfigureHangfire(builder.Configuration)
    .ConfigureJobs()
    .ConfigureServices()
    .ConfigureAuthentication()
    .ConfigureLocalization()
    .ConfigureDbContext(builder.Configuration)
    .ConfigureSwagger()
    .ConfigureControllers()
    .ConfigureCors()
    .ConfigureGlobalExceptionHandler()
    .ConfigureHealthChecks();

builder.Services.AddSingleton<IMinioClient>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    return new MinioClient()
        .WithEndpoint(config["Minio:Endpoint"])
        .WithCredentials(config["Minio:AccessKey"], config["Minio:SecretKey"])
        .WithSSL(bool.Parse(config["Minio:WithSSL"] ?? "false"))
        .Build();
});

builder.Services.AddSingleton<MinioClient>(sp =>
{
    var config = builder.Configuration.GetSection("Minio");
    var endpoint   = config["Endpoint"];
    var accessKey  = config["AccessKey"];
    var secretKey  = config["SecretKey"];
    var withSSL    = bool.Parse(config["WithSSL"] ?? "false");

    if (string.IsNullOrEmpty(endpoint))
        throw new ArgumentException("MinIO endpoint bo'sh. appsettings.json → Minio bo'limini tekshiring.");

    return (MinioClient)new MinioClient()
        .WithEndpoint(endpoint)
        .WithCredentials(accessKey, secretKey)
        .WithSSL(withSSL)
        .Build();
});

builder.Services.AddScoped<MinioService>();

var app = builder.Build();

ServiceProviderContainer.SetProvider(app.Services);

if (!app.Environment.IsProduction())
{
    app.UseSwagger(options =>
    {
        options.PreSerializeFilters.Add((swagger, req) => swagger.Servers = new List<OpenApiServer>
        {
            new() { Description = app.Environment.EnvironmentName + " server", Url = "/" }
        });
    });

    app.UseSwaggerUI(options =>
    {
        options.ConfigObject.AdditionalItems.Add("persistAuthorization", true);
        options.DocExpansion(DocExpansion.None);
    });
}

app.UseRouting();
app.UseCors();
app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");
app.UseForwardedHeaders();

await app.ApplyMigrationsAsync();

var dashOptions = new DashboardOptions
{
    Authorization = new[] { new HangfireAuthorizationFilter() },
    PrefixPath = null
};
app.UseHangfireDashboard("/hangfire", dashOptions);
JobsRegistrar.RegisterRecurringJobs();

app.Run();
