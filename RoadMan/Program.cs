using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OpenAI.GPT3.Interfaces;
using OpenAI.GPT3.Managers;
using OpenAI.GPT3;
using RoadMan.Models;
using System.Text;
using RoadMan.Hubs;
using Hangfire;
using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

var jwtSecretKey = builder.Configuration["Jwt:Key"];
var ConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(ConnectionString));
builder.Services.AddControllers();
builder.Services.AddHttpClient();
builder.Services.AddControllersWithViews();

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

// Configure Authentication
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        //options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        //options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    })
    //.AddCookie()
    //.AddGoogle(options =>
    //{
    //    options.ClientId = builder.Configuration["GoogleAuth:ClientId"]!;
    //    options.ClientSecret = builder.Configuration["GoogleAuth:ClientSecret"]!;
    //    options.CallbackPath = "/signin-google";
    //    options.SaveTokens = true;
    //    options.Events.OnRedirectToAuthorizationEndpoint = context =>
    //    {
    //        context.Response.Redirect(context.RedirectUri + "&state=custom_state_value");
    //        return Task.CompletedTask;
    //    };
    //})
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
    });

//builder.Services.ConfigureApplicationCookie(options =>
//{
//    options.Cookie.SameSite = SameSiteMode.None;
//    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
//    options.Cookie.HttpOnly = true;
//});

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();

        //.WithOrigins("*");
        //.WithOrigins("https://localhost:7127", "http://localhost:3000", "https://accounts.google.com");
    });
});

builder.Services.AddSingleton<IOpenAIService>(_ =>
    new OpenAIService(new OpenAiOptions { ApiKey = builder.Configuration["OpenAI:ApiKey"]! }));

builder.Services.AddSignalR();

builder.Services.AddHangfire(config => config.UseSqlServerStorage(ConnectionString));
builder.Services.AddHangfireServer();

builder.Services.AddSingleton<NotificationService>();

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "RoadMan API v1");
    });
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Map the SignalR hub
app.MapHub<ChatHub>("/chatHub");

app.UseHangfireDashboard();

BackgroundJob.Enqueue(() => Console.WriteLine("Hello from Hangfire!"));

// Get NotificationService instance
var notificationService = app.Services.GetRequiredService<NotificationService>();

// Schedule recurring job
RecurringJob.AddOrUpdate(
    "system-notification",
    () => notificationService.SendSystemNotification(),
    Cron.Minutely);

app.Run();
