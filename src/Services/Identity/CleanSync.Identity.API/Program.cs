using CleanSync.Identity.Application.Interfaces.Services;
using CleanSync.Identity.Application.Services;
using CleanSync.Identity.Domain.Entities;
using CleanSync.Identity.Infrastructure.Data;
using CleanSync.Identity.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Authentication.Google;
using System.Text;

var logPath = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
Directory.CreateDirectory(logPath);
var logFile = Path.Combine(logPath, "startup-errors.txt");

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Enhanced logging
    builder.Logging.ClearProviders();
    builder.Logging.AddConsole();
    builder.Logging.AddDebug();

    Console.WriteLine("=== 🚀 CleanSync Identity API Starting ===");

    // 👉 Configure large file upload limits
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(@"C:\CleanSyncKeys"))
        .SetApplicationName("CleanSync.Identity");

    // OTP Service 
    builder.Services.AddSingleton<OtpService>();

    // 👉 Configure form options for large file uploads
    builder.Services.Configure<FormOptions>(options =>
    {
        options.MultipartBodyLengthLimit = 50 * 1024 * 1024; // 50 MB
        options.ValueLengthLimit = int.MaxValue;
        options.MultipartHeadersLengthLimit = int.MaxValue;
        options.MultipartBoundaryLengthLimit = int.MaxValue;
        options.MemoryBufferThreshold = 64 * 1024; // 64KB
    });

    // 👉 EF Core
    builder.Services.AddDbContext<IdentityDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityDb")));

    // 👉 Identity
    builder.Services.AddIdentity<User, Role>(options =>
    {
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
    })
    .AddEntityFrameworkStores<IdentityDbContext>()
    .AddDefaultTokenProviders();

    // 👉 App + Infrastructure Services
    builder.Services.AddScoped<UserService>();
    builder.Services.AddScoped<TokenService>();
    builder.Services.AddScoped<IAuthService, AuthService>();
    builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

    // 👉 HttpClient for internal API calls
    builder.Services.AddHttpClient("CleanSyncApi", client =>
    {
        client.BaseAddress = new Uri(builder.Configuration["ApiSettings:IdentityApi"] ?? "https://localhost:5001/");
    });

    // 👉 Session
    builder.Services.AddDistributedMemoryCache();
    builder.Services.AddSession(options =>
    {
        options.IdleTimeout = TimeSpan.FromMinutes(30);
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
    });

    // 🔐 FIXED: Single Authentication Configuration
    builder.Services.AddAuthentication(options =>
    {
        // Default for API endpoints
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        // Default for Google OAuth
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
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
            ValidAudience = builder.Configuration["Jwt:Issuer"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
            ClockSkew = TimeSpan.Zero
        };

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
                // Check for token in cookie first
                var token = context.Request.Cookies["accessToken"];
                if (!string.IsNullOrEmpty(token))
                {
                    context.Token = token;
                }
                return Task.CompletedTask;
            }
        };
    })
    .AddGoogle("Google", options =>
    {
        options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
        options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
        options.CallbackPath = "/signin-google"; // Optional, this is the default
    });

    // 👉 CORS
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowFrontend", policy =>
        {
            policy.WithOrigins("https://localhost:5101")
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials();
        });
    });

    // 👉 Swagger
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Version = "v1",
            Title = "CleanSync Identity API",
            Description = "Authentication and user management API"
        });

        c.SupportNonNullableReferenceTypes();

        c.MapType<IFormFile>(() => new OpenApiSchema
        {
            Type = "string",
            Format = "binary"
        });

        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            In = ParameterLocation.Header,
            Description = "Enter JWT token like: Bearer {token}",
            Name = "Authorization",
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer"
        });

        c.AddSecurityRequirement(new OpenApiSecurityRequirement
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
                new string[] {}
            }
        });
    });

    builder.Services.AddControllers();

    var app = builder.Build();

    // 🔥 Developer error page and crash logging
    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();

        app.Use(async (context, next) =>
        {
            try
            {
                await next();
            }
            catch (Exception ex)
            {
                Console.WriteLine("🔥 Unhandled Exception: " + ex.Message);
                Console.WriteLine("🧵 StackTrace: " + ex.StackTrace);
                throw;
            }
        });

        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "CleanSync Identity API v1");
        });

        Console.WriteLine("📖 Swagger UI available at: https://localhost:5001/swagger");
    }

    // ❗ Global exception handler fallback
    app.UseExceptionHandler("/Error");

    app.UseHttpsRedirection();
    app.UseStaticFiles();
    app.UseRouting();
    app.UseCors("AllowFrontend");

    // 🔹 Authentication & Authorization Order is Important!
    app.UseAuthentication();
    app.UseAuthorization();

    app.UseSession();
    app.MapControllers();

    // ✅ Seed roles on startup
    using (var scope = app.Services.CreateScope())
    {
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<Role>>();

        string[] roles = { "Admin", "Customer", "Worker" };
        foreach (var roleName in roles)
        {
            var exists = await roleManager.RoleExistsAsync(roleName);
            if (!exists)
            {
                var role = new Role
                {
                    Name = roleName,
                    NormalizedName = roleName.ToUpper(),
                    Description = $"{roleName} role created at startup"
                };

                var result = await roleManager.CreateAsync(role);
                if (!result.Succeeded)
                {
                    Console.WriteLine($"❌ Failed to create role '{roleName}': {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
                else
                {
                    Console.WriteLine($"✅ Role '{roleName}' created.");
                }
            }
        }
    }

    Console.WriteLine("🚀 CleanSync Identity Server started successfully!");
    Console.WriteLine("🔐 Google OAuth configured on /signin-google");
    Console.WriteLine("📱 API running on ports 5000 (HTTP) and 5001 (HTTPS)");
    Console.WriteLine("🔗 Google Redirect URI: https://localhost:5001/signin-google");

    app.Run();
}
catch (Exception ex)
{
    await File.WriteAllTextAsync(logFile, $"Startup Error: {ex}\n");
    Console.WriteLine("❌ Startup error logged to " + logFile);
    Console.WriteLine(ex.ToString());
    throw;
}
