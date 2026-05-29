using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SaaS3.Api.Middleware;
using SaaS3.BuildingBlocks.Infrastructure;
using SaaS3.Core.Application;
using SaaS3.Core.Infrastructure.Auth;
using SaaS3.Core.Persistence;
using SaaS3.Core.Persistence.Seed;
using SaaS3.Forms.Application;
using SaaS3.Forms.Persistence;
using SaaS3.Notifications.Application;
using SaaS3.Notifications.Infrastructure;
using SaaS3.Notifications.Persistence;
using SaaS3.Notifications.Presentation.Hubs;
using SaaS3.RH.Application;
using SaaS3.RH.Persistence;
using SaaS3.Tasks.Application;
using SaaS3.Tasks.Persistence;
using SaaS3.Workflows.Application;
using SaaS3.Workflows.Persistence;
using SaaS3.Purchasing.Application;
using SaaS3.Purchasing.Persistence;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, config) =>
    config.ReadFrom.Configuration(ctx.Configuration));

// JWT Settings
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>()
    ?? throw new InvalidOperationException("JwtSettings not configured");
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

// Database
builder.Services.AddDbContext<CoreDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddDbContext<RHDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddDbContext<FormsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddDbContext<TasksDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddDbContext<NotificationsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddDbContext<WorkflowsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddDbContext<PurchasingDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

// Auth
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings.Secret)),
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                if (!string.IsNullOrEmpty(accessToken))
                    context.Token = accessToken;
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

// Application
builder.Services.AddCoreApplication();
builder.Services.AddRHApplication();
builder.Services.AddFormsApplication();
builder.Services.AddFormsPersistence(builder.Configuration);
builder.Services.AddTasksApplication();
builder.Services.AddTasksPersistence(builder.Configuration);
builder.Services.AddNotificationsApplication();
builder.Services.AddNotificationsPersistence(builder.Configuration);
builder.Services.AddWorkflowsApplication();
builder.Services.AddWorkflowsPersistence(builder.Configuration);
builder.Services.AddPurchasingApplication();
builder.Services.AddPurchasingPersistence(builder.Configuration);
builder.Services.AddScoped<JwtProvider>();
builder.Services.AddScoped<PasswordHasher>();
builder.Services.AddScoped<ITenantContext, TenantContext>();
builder.Services.AddScoped<SaaS3.BuildingBlocks.Infrastructure.IEmailService, SaaS3.Notifications.Infrastructure.ConsoleEmailService>();
builder.Services.AddScoped<SaaS3.Purchasing.Infrastructure.AssetTagGenerator>();
builder.Services.AddScoped<SaaS3.Purchasing.Infrastructure.ActivityLogger>();

// SignalR
builder.Services.AddSignalR();

// Hangfire
builder.Services.AddHangfire(config =>
    config.UsePostgreSqlStorage(cfg =>
        cfg.UseNpgsqlConnection(builder.Configuration.GetConnectionString("Default")!)));
builder.Services.AddHangfireServer();

// Health Checks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<CoreDbContext>("database")
    .AddDbContextCheck<FormsDbContext>("forms-database")
    .AddDbContextCheck<TasksDbContext>("tasks-database")
    .AddDbContextCheck<NotificationsDbContext>("notifications-database")
    .AddDbContextCheck<WorkflowsDbContext>("workflows-database")
    .AddDbContextCheck<PurchasingDbContext>("purchasing-database");

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Controllers
builder.Services.AddControllers();

var app = builder.Build();

// Database migrations and seed
using (var scope = app.Services.CreateScope())
{
    var coreContext = scope.ServiceProvider.GetRequiredService<CoreDbContext>();
    await coreContext.Database.MigrateAsync();
    await DataSeed.SeedAsync(coreContext);

    var rhContext = scope.ServiceProvider.GetRequiredService<RHDbContext>();
    await rhContext.Database.MigrateAsync();

    var formsContext = scope.ServiceProvider.GetRequiredService<FormsDbContext>();
    await formsContext.Database.MigrateAsync();

    var tasksContext = scope.ServiceProvider.GetRequiredService<TasksDbContext>();
    await tasksContext.Database.MigrateAsync();

    var notificationsContext = scope.ServiceProvider.GetRequiredService<NotificationsDbContext>();
    await notificationsContext.Database.MigrateAsync();

    var workflowsContext = scope.ServiceProvider.GetRequiredService<WorkflowsDbContext>();
    await workflowsContext.Database.MigrateAsync();

    var purchasingContext = scope.ServiceProvider.GetRequiredService<PurchasingDbContext>();
    await purchasingContext.Database.MigrateAsync();
    await SaaS3.Purchasing.Persistence.PurchasingSeed.SeedAsync(purchasingContext);
}

// Middleware pipeline
app.UseSerilogRequestLogging();
app.UseExceptionHandlerMiddleware();
app.UseRequestLogging();

app.UseCors("AllowAll");
app.UseMiddleware<TenantMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

// Health check endpoint
app.MapHealthChecks("/health");
app.MapHealthChecks("/health/ready");

app.MapHub<NotificationsHub>("/hubs/notifications");

app.MapControllers();

app.Run();
