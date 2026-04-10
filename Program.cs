using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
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
builder.Services.AddSwaggerGen();

// 🔐 JWT Authentication
var key = Encoding.ASCII.GetBytes("YourSuperSecretKey123!");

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
        ValidateIssuer = false,
        ValidateAudience = false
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

builder.Services.AddScoped<IDocumentProcessor, TextProcessor>();
builder.Services.AddScoped<IDocumentProcessor, PdfProcessor>();
builder.Services.AddScoped<IDocumentProcessor, WordProcessor>();
builder.Services.AddScoped<IDocumentProcessor, HtmlProcessor>();
builder.Services.AddScoped<IDocumentProcessor, MarkdownProcessor>();

var app = builder.Build();

// Middleware pipeline
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

//app.UseRateLimiter();

app.MapControllers();

app.Run();
