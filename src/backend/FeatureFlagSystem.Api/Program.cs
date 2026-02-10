using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using UnoSquare.FeatureFlagSystem.Api.Exceptions;
using UnoSquare.FeatureFlagSystem.Api.ExtensionMethods;
using UnoSquare.FeatureFlagSystem.Api.Hubs;
using UnoSquare.FeatureFlagSystem.Application.Contracts;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Infrastructure;
using UnoSquare.FeatureFlagSystem.Application.Contracts.Persistance;
using UnoSquare.FeatureFlagSystem.Infrastructure.Caching;
using UnoSquare.FeatureFlagSystem.Infrastructure.Evaluation;
using UnoSquare.FeatureFlagSystem.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<FeatureFlagDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    options.AddInterceptors(new UnoSquare.FeatureFlagSystem.Infrastructure.Persistence.Interceptors.AuditInterceptor());
});

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Add Redis
var redisConnection = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";
builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConnection));
builder.Services.AddSingleton<ICacheService, RedisCacheService>();

builder.Services.AddSingleton<UnoSquare.FeatureFlagSystem.Domain.Services.IFeatureFlagEvaluationService, 
    UnoSquare.FeatureFlagSystem.Domain.Services.FeatureFlagEvaluationService>();

builder.Services.AddScoped<IFeatureFlagEvaluator, FeatureFlagEvaluator>();

builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(UnoSquare.FeatureFlagSystem.Application.AssemblyInfo).Assembly);
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

// Configure routing options to disable parameter inference
builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.PropertyNameCaseInsensitive = true;
});

builder.Services.Configure<RouteHandlerOptions>(options =>
{
    options.ThrowOnBadRequest = true;
});

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Feature Flag System API",
        Version = "v1",
        Description = "API for managing feature flags"
    });
    
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

builder.Services.AddSignalR();

builder.Services.AddHealthChecks()
    .AddSqlServer(
        connectionString: builder.Configuration.GetConnectionString("DefaultConnection") ?? "",
        name: "sqlserver",
        tags: new[] { "db", "sql", "sqlserver" })
    .AddCheck<UnoSquare.FeatureFlagSystem.Infrastructure.HealthChecks.RedisHealthCheck>(
        "redis",
        tags: new[] { "cache", "redis" });

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<FeatureFlagDbContext>();
        
        await context.Database.MigrateAsync(); 
        
        if (app.Environment.IsDevelopment())
        {
            await UnoSquare.FeatureFlagSystem.Infrastructure.Data.DbSeeder.SeedAsync(context);
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();

app.UseHttpsRedirection();
app.UseCors();

app.MapHub<FlagNotificationHub>("/hubs/flags");

app.MapEndpoints<Program>();

app.Run();
