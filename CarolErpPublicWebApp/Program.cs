using CarolErpPublicWebApp.Contracts;
using CarolErpPublicWebApp.DTO;
using CarolErpPublicWebApp.Extensions;
using CarolErpPublicWebApp.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using NLog.Web;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// --- Logging Setup ---
var logPath = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
NLog.GlobalDiagnosticsContext.Set("LogDirectory", logPath);
builder.Logging.AddNLog(logPath).SetMinimumLevel(LogLevel.Trace);

// --- Cleanup Service ---
var logCleanupService = new LogCleanupService(logPath);
logCleanupService.CleanupOldLogs();

// --- Controllers & Swagger ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "CarolERP WebApi",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Standard Authorization header using the Bearer scheme (\"bearer {token}\")",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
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
                }
            },
            Array.Empty<string>()
        }
    });
});

// --- JWT Authentication ---
var jwtConfig = builder.Configuration.GetSection("JWT");
var secretKey = jwtConfig["Key"] ?? throw new ArgumentNullException("JWT:Key is missing in appsettings.json");
var keyBytes = Encoding.UTF8.GetBytes(secretKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtConfig["Issuer"],
        ValidAudience = jwtConfig["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes)
    };
});

// --- IIS & CORS Configurations ---
builder.Services.Configure<IISOptions>(options =>
{
    options.AutomaticAuthentication = false;
});

builder.Services.AddCors(o => o.AddPolicy("MyPolicy", corsBuilder =>
{
    corsBuilder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader()
               .SetIsOriginAllowed((host) => true);
}));

// --- Dependency Injection ---
builder.Services.AddSingleton<ILoggerService, LoggerService>();
builder.Services.AddTransient<IjwtUtils, JwtUtils>();

var app = builder.Build();

// --- Middleware Pipeline ---
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "EmpLive API V1");
    });
}

app.UseMiddleware<ExceptionMiddleware>();

app.UseRouting();
app.UseCors("MyPolicy");
app.UseMiddleware<CorsMiddleware>();

// NOTE: Usually, you do not need a custom JWT middleware if you are using AddJwtBearer().
// Commenting this out to avoid conflicts. Uncomment only if it serves a specific manual purpose.
// app.UseMiddleware<JwtMiddlewareExtensions>();

app.UseAuthentication(); // <-- ADDED: Crucial for [Authorize] to work
app.UseAuthorization();

app.MapControllers();
app.Run();