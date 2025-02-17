using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RoadMan.Models;
using System.Text;


var builder = WebApplication.CreateBuilder(args);
var ConnectionSting = builder.Configuration.GetConnectionString("DefaultConnection");
// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlServer(ConnectionSting));
builder.Services.AddControllers();
builder.Services.AddHttpClient();


//builder.Services.Configure<ApiBehaviorOptions>(options =>
//{
//    options.SuppressModelStateInvalidFilter = true;
//});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "RoadManApi",
        Description = "RoadMan Api",
        TermsOfService = new Uri("https://www.facebook.com/hazem.ibrahim.9847"),
        Contact = new OpenApiContact
        {
            Name = "RoadMan",
            Email = "Roadman@domain.com",
            Url = new Uri("https://www.facebook.com/hazem.ibrahim.9847")

        },
        License = new OpenApiLicense
        {
            Name = "My License",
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
    //options.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
    //{
    //    Name = "Authorization",
    //    Type = SecuritySchemeType.OAuth2,
    //    Scheme = "oauth2",
    //    In = ParameterLocation.Header,
    //    Flows = new OpenApiOAuthFlows
    //    {
    //        AuthorizationCode = new OpenApiOAuthFlow
    //        {
    //            AuthorizationUrl = new Uri("https://accounts.google.com/o/oauth2/v2/auth"),
    //            TokenUrl = new Uri("https://oauth2.googleapis.com/token"),
    //            Scopes = new Dictionary<string, string> {
    //                { "openid", "OpenID" },
    //                { "profile", "Profile" },
    //                { "email", "Email" }
    //            }
    //        }
    //    }
    //});
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id="Bearer"
                },
                Name = "Bearer",
                In = ParameterLocation.Header,
            },
           new List<string>()
        }
    });
});

builder.Services
.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
    //})
    //         .AddGoogle(options =>
    //         {
    //             options.ClientId = builder.Configuration["Google:ClientId"]!;
    //             options.ClientSecret = builder.Configuration["Google:ClientSecret"]!;
    //             options.CallbackPath = "/api/accounts/google-callback";

    //             // Add these scopes
    //             options.Scope.Add("openid");
    //             options.Scope.Add("profile");
    //             options.Scope.Add("email");
});
// Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.WithOrigins(
                "https://localhost:7127",  // Your API
                "http://localhost:3000",   // Frontend
                "https://accounts.google.com" // Google auth
        )
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials()
              .SetIsOriginAllowedToAllowWildcardSubdomains();
    });
});


// After app.UseRouting()

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "RoadMan API v1");

        // OAuth configuration
        //c.OAuthClientId(builder.Configuration["Google:ClientId"]!);
        //c.OAuthClientSecret(builder.Configuration["Google:ClientSecret"]!);
        //c.OAuthUsePkce(); // Enable PKCE
        //c.OAuthScopeSeparator(" "); // Use space-separated scopes
        //c.OAuth2RedirectUrl("https://localhost:7127/swagger/oauth2-redirect.html");
    });
}

app.UseHttpsRedirection();
app.MapControllers();
app.UseRouting();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.Run();
