using System.Text;
using EventMgmt.Api.Data;
using EventMgmt.Api.Models;
using EventMgmt.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var useInMemoryDb = builder.Configuration.GetValue<bool>("UseInMemoryDb");
if (useInMemoryDb)
{
    var inMemoryDbName = builder.Configuration["InMemoryDbName"] ?? "event-mgmt-tests";
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseInMemoryDatabase(inMemoryDbName));
}
else
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
}

builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<PasswordService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT key missing");
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var passwordService = scope.ServiceProvider.GetRequiredService<PasswordService>();
    db.Database.EnsureCreated();
    await SeedAsync(db, passwordService);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseCors("frontend");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

static async Task SeedAsync(AppDbContext db, PasswordService passwordService)
{
    if (!await db.Users.AnyAsync())
    {
        db.Users.AddRange(
            new User
            {
                Username = "admin",
                PasswordHash = passwordService.HashPassword("Admin@123"),
                Role = "Admin"
            },
            new User
            {
                Username = "organizer",
                PasswordHash = passwordService.HashPassword("Organizer@123"),
                Role = "Organizer"
            },
            new User
            {
                Username = "attendee",
                PasswordHash = passwordService.HashPassword("Attendee@123"),
                Role = "Attendee"
            }
        );
    }

    if (!await db.Events.AnyAsync())
    {
        db.Events.AddRange(
            new Event
            {
                Title = "Modern Web Summit",
                Date = DateTime.UtcNow.AddDays(14),
                Location = "Bengaluru",
                Description = "A conference on web and API trends.",
                Capacity = 200
            },
            new Event
            {
                Title = "Cloud and DevOps Expo",
                Date = DateTime.UtcNow.AddDays(30),
                Location = "Hyderabad",
                Description = "Hands-on sessions for cloud-native teams.",
                Capacity = 150
            }
        );
    }

    await db.SaveChangesAsync();
}

public partial class Program;
