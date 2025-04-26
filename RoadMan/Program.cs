using Hangfire;
using Hangfire.Dashboard;
using Hangfire.Dashboard.BasicAuthorization;
using Hangfire.MemoryStorage;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RoadMan.Hubs;
using RoadMan.Models;
using RoadMan.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

var jwtSecretKey = builder.Configuration["Jwt:Key"];
var ConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");

#region builderServices

#region AddControllers

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(ConnectionString).UseLazyLoadingProxies());

#endregion AddControllers

#region Swagger

// Configure Swagger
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
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT key"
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

#endregion Swagger

#region Authentication

// Configure Authentication
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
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
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                // Allow token in query string for WebSocket
                var accessToken = context.Request.Headers["Authorization"];

                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/notificationHub"))
                {
                    context.Token = accessToken.ToString().Replace("Bearer ", "");
                }

                return Task.CompletedTask;
            }
        };
    });

#endregion Authentication

#region Cors

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.WithOrigins("*")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

#endregion Cors

#region NotificationServices

builder.Services.AddSignalR();
//builder.Services.AddHangfire(config => config.UseSqlServerStorage(ConnectionString));
builder.Services.AddHangfire(config => config.UseMemoryStorage());
builder.Services.AddHangfireServer();

builder.Services.AddSingleton<NotificationService>();
builder.Services.AddHostedService<NotificationSchedulerService>();
builder.Services.AddSingleton<IUserIdProvider, CustomUserIdProvider>();

#endregion NotificationServices

#endregion builderServices

var app = builder.Build();

#region appUses

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "RoadMan API v1");
});

app.UseCors("AllowAll");

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.MapGet("", () => Results.Content(
    "<html><body><h1>Welcome to RoadMan API!</h1><p>V1.0</p></body></html>",
    "text/html"
));

#endregion appUses

#region NotificationsApp

// Map the SignalR hub
app.MapHub<NotificationHub>("/notificationHub");

// Use Hangfire Dashboard for monitoring jobs (optional)
//app.UseHangfireDashboard();
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = [
        new BasicAuthAuthorizationFilter(
                new BasicAuthAuthorizationFilterOptions
                {
                    SslRedirect = false,
                    RequireSsl = false,
                    LoginCaseSensitive = true,
                    Users =
                    [
                        new BasicAuthAuthorizationUser
                        {
                            Login = "admin",
                            PasswordClear = "123" // ⚠️ Not secure for production!
                        }
                    ]
                })
        ]
});

var timezone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");

// Schedule recurring job to send lesson reminders and motivation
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

#endregion NotificationsApp

app.Run();