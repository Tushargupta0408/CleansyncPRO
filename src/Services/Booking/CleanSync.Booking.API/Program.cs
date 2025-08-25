using CleanSync.Booking.Application;
using CleanSync.Booking.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// === Configuration & Port Setup ===
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(6000); // HTTP
    options.ListenLocalhost(6001, listenOptions =>
    {
        listenOptions.UseHttps(); // HTTPS
    });
});

// === Database Connection Validation ===
var connectionString = builder.Configuration.GetConnectionString("BookingDb");
if (string.IsNullOrEmpty(connectionString))
{
    Console.WriteLine("❌ ERROR: BookingDb connection string not found!");
    throw new InvalidOperationException("BookingDb connection string is missing from appsettings.json");
}

Console.WriteLine("=== 🚀 CleanSync Booking API Starting ===");
Console.WriteLine($"📊 Database: CleanSyncBookingDb");
Console.WriteLine($"🌍 Environment: {builder.Environment.EnvironmentName}");

// === Add Services to Container ===
builder.Services.AddControllers();

// === Clean Architecture Layers ===
builder.Services.AddApplicationServices();     // Application Layer (MediatR, AutoMapper, Validation)
builder.Services.AddInfrastructureServices(builder.Configuration); // Infrastructure Layer (DbContext, Services)

// === Enhanced Swagger Configuration with JWT Support ===
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "CleanSync Booking API",
        Description = "Booking management API for cleaning services",
        Contact = new OpenApiContact
        {
            Name = "CleanSync Team",
            Email = "support@cleansync.com"
        }
    });

    // Better API documentation
   
    options.CustomSchemaIds(type => type.FullName);

    // 🔐 JWT Authentication Configuration for Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = @"JWT Authorization header using the Bearer scheme. 
                        Enter 'Bearer' [space] and then your token in the text input below.
                        Example: 'Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...'",
        Name = "Authorization",
        In = ParameterLocation.Header,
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
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header,
            },
            new List<string>()
        }
    });
});

// === CORS Configuration ===
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// === Health Checks ===
builder.Services.AddHealthChecks();

// === JWT Authentication Configuration ===
builder.Services.AddAuthentication(options =>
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
        ValidIssuer = builder.Configuration["Jwt:Issuer"], // From Identity API
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
        ClockSkew = TimeSpan.Zero // Remove default 5 minute tolerance
    };

    // Enhanced JWT event handling for better debugging
    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine($"🔒 JWT Authentication failed: {context.Exception.Message}");
            return Task.CompletedTask;
        },
        OnTokenValidated = context =>
        {
            Console.WriteLine($"✅ JWT Token validated for user: {context.Principal?.Identity?.Name}");
            return Task.CompletedTask;
        },
        OnMessageReceived = context =>
        {
            Console.WriteLine($"📨 JWT Token received from: {context.Request.Headers.Authorization}");
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

// === Middleware Pipeline (CORRECT ORDER) ===
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();

    // Enhanced Swagger UI with JWT Support
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "CleanSync Booking API v1");
        options.RoutePrefix = "swagger"; // Access at /swagger
        options.DocumentTitle = "CleanSync Booking API";
        options.DisplayRequestDuration();
        options.EnableDeepLinking();

        // 🎨 Custom Swagger Theme
        options.InjectStylesheet("/swagger-ui/custom.css");
        options.DefaultModelsExpandDepth(-1); // Don't expand models by default
        options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
    });

    Console.WriteLine("📖 Swagger UI available at: https://localhost:6001/swagger");
    Console.WriteLine("🔐 JWT Authentication enabled in Swagger");
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("AllowAll"); // Enable CORS

// 🚨 CRITICAL: Authentication must come BEFORE Authorization
app.UseAuthentication();  // ← This was missing!
app.UseAuthorization();

// === Health Check Endpoint ===
app.MapHealthChecks("/health");

// === API Controllers ===
app.MapControllers();

// === Root Endpoint (API Info) ===
app.MapGet("/", () => new
{
    service = "CleanSync Booking API",
    version = "1.0.0",
    status = "Running",
    timestamp = DateTime.UtcNow,
    documentation = "/swagger",
    health = "/health",
    authentication = "JWT Bearer Token Required",
    endpoints = new
    {
        calculate_price = "POST /api/bookings/pricing",
        create_booking = "POST /api/bookings",
        get_bookings = "GET /api/bookings",
        get_booking_by_id = "GET /api/bookings/{id}",
        update_booking = "PUT /api/bookings/{id}",
        delete_booking = "DELETE /api/bookings/{id}"
    }
}).WithTags("Info");

// === Database Connection Test (Development Only) ===
if (app.Environment.IsDevelopment())
{
    try
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<CleanSync.Booking.Infrastructure.Data.BookingDbContext>();

        Console.WriteLine("🔄 Testing database connection...");
        var canConnect = await context.Database.CanConnectAsync();

        if (canConnect)
        {
            Console.WriteLine("✅ Database connection successful");
        }
        else
        {
            Console.WriteLine("❌ Database connection failed");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Database error: {ex.Message}");
        Console.WriteLine("💡 Tip: Run 'dotnet ef database update' to apply migrations");
    }
}

// === Startup Complete ===
Console.WriteLine("\n=== 🎯 API Successfully Started ===");
Console.WriteLine($"🌐 HTTPS: https://localhost:6001");
Console.WriteLine($"🌐 HTTP:  http://localhost:6000");
Console.WriteLine($"📖 Swagger: https://localhost:6001/swagger");
Console.WriteLine($"🔐 JWT Auth: Bearer Token Required");
Console.WriteLine($"🏥 Health: https://localhost:6001/health");
Console.WriteLine($"📊 Info: https://localhost:6001/");
Console.WriteLine("========================================");
Console.WriteLine("🔒 Authentication: JWT Bearer Token");
Console.WriteLine("🔑 Get token from Identity API (port 5000)");
Console.WriteLine("🚀 Ready for requests! Press Ctrl+C to stop");

app.Run();