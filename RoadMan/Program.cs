using Hangfire;
using Hangfire.Dashboard.BasicAuthorization;
using Hangfire.MemoryStorage;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RoadMan.Hubs;
using RoadMan.Models;
using RoadMan.Services;
using Serilog.Sinks.MSSqlServer;
using Serilog;
using System.Collections.ObjectModel;
using System.Text;
using Serilog.Events;
using Serilog.Formatting.Json;
using System.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

var jwtSecretKey = builder.Configuration["Jwt:Key"];
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .Enrich.FromLogContext()
    .Enrich.WithClientIp()
    .Enrich.WithEnvironmentName()
    .Enrich.WithMachineName()
    .Enrich.WithProcessId()
    .Enrich.WithProcessName()
    .Enrich.WithThreadId()
    //.MinimumLevel.Override("Microsoft.AspNetCore.Hosting", LogEventLevel.Information)
    //.MinimumLevel.Override("Microsoft.AspNetCore.Routing", LogEventLevel.Information)
    .WriteTo.Console(new JsonFormatter())
    .WriteTo.Debug(new JsonFormatter())
    .WriteTo.MSSqlServer(
        connectionString: connectionString,
        sinkOptions: new MSSqlServerSinkOptions
        {
            TableName = "Logs",
            AutoCreateSqlTable = true
        },
        restrictedToMinimumLevel: LogEventLevel.Debug,
        columnOptions: new ColumnOptions
        {
            AdditionalColumns = new Collection<SqlColumn>
            {
                new SqlColumn("UserName", SqlDbType.NVarChar, dataLength: 100)
            }
        }
    )
    .CreateLogger();


builder.Services.AddSerilog();

// Add services

#region Services

builder.Services.AddControllers();
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString).UseLazyLoadingProxies());

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "RoadManApi",
        Description = "RoadMan Api",
        Contact = new OpenApiContact
        {
            Name = "RoadMan",
            Email = "Roadman@domain.com",
            Url = new Uri("https://www.facebook.com/hazem.ibrahim.9847")
        }
    });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Name = "Bearer",
                In = ParameterLocation.Header,
            },
            new List<string>()
        }
    });
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Authentication
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    })
    .AddCookie()
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
        };
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Headers["Authorization"];
                var path = context.HttpContext.Request.Path;

                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/notificationHub"))
                {
                    context.Token = accessToken.ToString().Replace("Bearer ", "");
                }

                return Task.CompletedTask;
            }
        };
    })
    .AddGoogle(options =>
    {
        options.ClientId = builder.Configuration["Authentication:Google:ClientId"]!;
        options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"]!;
    });

// SignalR, Hangfire, Notifications
builder.Services.AddSignalR();
builder.Services.AddHangfire(config => config.UseMemoryStorage());
builder.Services.AddHangfireServer();

builder.Services.AddSingleton<NotificationService>();
builder.Services.AddHostedService<NotificationSchedulerService>();
builder.Services.AddSingleton<IUserIdProvider, CustomUserIdProvider>();

#endregion Services

var app = builder.Build();

app.UseSerilogRequestLogging();

// Middleware

#region Middleware

app.UseHttpsRedirection();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "RoadMan API v1");
});

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.UseCors("AllowAllOrigins");

// Hangfire Dashboard
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[]
    {
        new BasicAuthAuthorizationFilter(
            new BasicAuthAuthorizationFilterOptions
            {
                SslRedirect = false,
                RequireSsl = false,
                LoginCaseSensitive = true,
                Users = new[]
                {
                    new BasicAuthAuthorizationUser
                    {
                        Login = "admin",
                        PasswordClear = "123" // ⚠️ Not secure for production!
                    }
                }
            })
    }
});

// SignalR Hub
app.MapHub<NotificationHub>("/notificationHub");

// Controllers
app.MapControllers();

// Root welcome page
app.MapGet("", () => Results.Content(
    "<html><body><h1>Welcome to RoadMan API!</h1><p>V1.0</p></body></html>", "text/html"));

#endregion Middleware

// Hangfire Jobs

#region Hangfire Jobs

var timezone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");

RecurringJob.AddOrUpdate(
    "send-daily-lesson-reminder",
    () => app.Services.GetRequiredService<NotificationService>().SendRemindersAsync(),
    builder.Configuration["Agents:Reminder"],
    new RecurringJobOptions { TimeZone = timezone });

RecurringJob.AddOrUpdate(
    "send-daily-motivation",
    () => app.Services.GetRequiredService<NotificationService>().SendMotivationsAsync(),
    builder.Configuration["Agents:Motivation"],
    new RecurringJobOptions { TimeZone = timezone });

#endregion Hangfire Jobs

app.UseStaticFiles();

app.Run();