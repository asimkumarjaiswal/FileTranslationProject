using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SingleFileTranslationAPI.Application.Interfaces;
using SingleFileTranslationAPI.Application.Services;
using SingleFileTranslationAPI.Infrastructure.Azure;
using SingleFileTranslationAPI.Infrastructure.DocumentProcessors;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1",
        new OpenApiInfo
        {
            Title = "Translation API",
            Version = "v1"
        });

    options.AddSecurityDefinition("Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter JWT Token"
        });

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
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

// 🔐 JWT Authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");

var keyString = jwtSettings["Key"];
if (string.IsNullOrEmpty(keyString))
{
    throw new InvalidOperationException("JWT Key is not configured.");
}
var key = Encoding.ASCII.GetBytes(keyString);

builder.Services.AddAuthentication(options =>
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
        ValidateIssuerSigningKey = true,

        IssuerSigningKey = new SymmetricSecurityKey(key),

        ValidateIssuer = true,
        ValidIssuer = jwtSettings["Issuer"],

        ValidateAudience = true,
        ValidAudience = jwtSettings["Audience"],

        ValidateLifetime = true,

        ClockSkew = TimeSpan.Zero
    };
});

// ⚡ Rate Limiting (Fixed Window)
//builder.Services.AddRateLimiter(options =>
//{
//    options.AddFixedWindowLimiter("fixed", opt =>
//    {
//        opt.Window = TimeSpan.FromMinutes(1);
//        opt.PermitLimit = 10;
//        opt.QueueLimit = 2;
//    });
//});

// 🔧 Dependency Injection
builder.Services.AddScoped<ITranslationService, TranslationService>();
builder.Services.AddScoped<ITranslationProvider, AzureTranslatorProvider>();
builder.Services.AddScoped<DocumentIntelligenceService>();
builder.Services.AddScoped<IDocumentProcessor, TextProcessor>();
builder.Services.AddScoped<IDocumentProcessor, PdfProcessor>();
builder.Services.AddScoped<IDocumentProcessor, WordProcessor>();
builder.Services.AddScoped<IDocumentProcessor, HtmlProcessor>();
builder.Services.AddScoped<IDocumentProcessor, MarkdownProcessor>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:5174")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});
builder.Services.AddHttpClient();
var app = builder.Build();

// Middleware pipeline
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("AllowReactApp");
app.UseAuthentication();
app.UseAuthorization();

//app.UseRateLimiter();

app.MapControllers();

app.Run();
