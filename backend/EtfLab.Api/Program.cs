using EtfLab.Api.Services;
using EtfLab.Core;
using EtfLab.Identity.Services;
using EtfLab.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient<MarketService>();
builder.Services.AddScoped<BacktestService>();
builder.Services.AddScoped<JwtService>();

var useInMemory = builder.Configuration.GetValue<bool>("UseInMemoryRepository", true);
if (useInMemory)
{
    builder.Services.AddSingleton<IBacktestRepository, InMemoryBacktestRepository>();
}
else
{
    builder.Services.AddScoped<IDbConnection>(_ =>
        new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));
    builder.Services.AddScoped<IBacktestRepository, BacktestRepository>();
}

var jwtKey = builder.Configuration["Jwt:Key"] ?? "dev-secret-key-change-me";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "EtfLab";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "EtfLab.Client";

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:3000", "http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
