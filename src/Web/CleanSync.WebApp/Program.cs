using CleanSync.WebApp.MappingProfiles;
using CleanSync.WebApp.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// --------------------------
// 1. Add Services
// --------------------------

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<UserService>();
// Add memory cache
builder.Services.AddMemoryCache();
// ===================================
// 🌐 HTTP Client Configuration
// ===================================

// Identity API HttpClient
builder.Services.AddHttpClient("IdentityApi", client =>
{
    client.BaseAddress = new Uri("https://localhost:5001/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.Timeout = TimeSpan.FromSeconds(30);
})
.ConfigurePrimaryHttpMessageHandler(() =>
{
    var handler = new HttpClientHandler();
    if (builder.Environment.IsDevelopment())
    {
        handler.ServerCertificateCustomValidationCallback =
          HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
    }
    return handler;
});

// Booking API HttpClient
builder.Services.AddHttpClient("BookingApi", client =>
{
    client.BaseAddress = new Uri("https://localhost:6001/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.Timeout = TimeSpan.FromSeconds(30);
})
.ConfigurePrimaryHttpMessageHandler(() =>
{
    var handler = new HttpClientHandler();
    if (builder.Environment.IsDevelopment())
    {
        handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
    }
    return handler;
});

// Legacy CleanSyncApi (for backward compatibility)
builder.Services.AddHttpClient("CleanSyncApi", client =>
{
    client.BaseAddress = new Uri("https://localhost:5001/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.Timeout = TimeSpan.FromSeconds(30);
});

// ===================================
// 📦 Custom Services Registration
// ===================================

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<BookingApiService>();
builder.Services.AddScoped<PricingCalculationService>();
builder.Services.AddScoped<PaymentApiService>();

// ===================================
// 🔐 JWT Authentication Configuration (Read Only)
// ===================================

var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];

if (!string.IsNullOrEmpty(jwtKey) && !string.IsNullOrEmpty(jwtIssuer))
{
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtIssuer,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.Zero
        };

        // Handle JWT token from cookie
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                // Try to get token from cookie first
                var token = context.Request.Cookies["accessToken"];

                // Then try Authorization header
                if (string.IsNullOrEmpty(token))
                {
                    var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
                    if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
                    {
                        token = authHeader.Replace("Bearer ", "");
                    }
                }

                // Finally try query string (for OAuth redirects)
                if (string.IsNullOrEmpty(token))
                {
                    token = context.Request.Query["accessToken"];
                }

                if (!string.IsNullOrEmpty(token))
                {
                    context.Token = token;
                }
                return Task.CompletedTask;
            },
            OnChallenge = context =>
            {
                // Redirect to login page for web requests
                if (!context.Request.Path.StartsWithSegments("/api"))
                {
                    context.HandleResponse();
                    context.Response.Redirect("/Account/Login");
                }
                return Task.CompletedTask;
            },
            OnAuthenticationFailed = context =>
            {
                Console.WriteLine($"🔒 JWT Authentication failed: {context.Exception.Message}");
                return Task.CompletedTask;
            }
        };
    });

    builder.Services.AddAuthorization();
    Console.WriteLine("✅ JWT Authentication configured for WebApp");
}

// ===================================
// 🎨 Other Services
// ===================================

// AutoMapper
builder.Services.AddAutoMapper(cfg => {
    // Example mapping configuration, adjust based on your profiles
    cfg.AddProfile<WebAppMappingProfile>();
});
// It should already be there from your current Program.cs:
builder.Services.AddMemoryCache();

// Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

// Data Protection
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(@"C:\CleanSyncKeys"))
    .SetApplicationName("CleanSync.Web");

// Form Options
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 50 * 1024 * 1024; // Allow 50 MB files
    options.MemoryBufferThreshold = int.MaxValue;
});

// ====================
// ⚡ Updated CORS
// ====================

// This allows your frontend at 5101 to call APIs with credentials
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("https://localhost:5101") // frontend origin
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials(); // required for cookies or auth headers
    });

    // Optional: public endpoints can still use AllowAnyOrigin
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddHttpClient("IdentityApi", client =>
{
    client.BaseAddress = new Uri("https://localhost:5001/");
});

// --------------------------
// 2. Build App
// --------------------------

var app = builder.Build();

// --------------------------
// 3. Middleware Pipeline
// --------------------------

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Use the updated CORS
app.UseCors("AllowFrontend");

// Session BEFORE authentication
app.UseSession();

// Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// --------------------------
// 4. Route Configuration
// --------------------------

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Additional routes
app.MapControllerRoute(
    name: "customer",
    pattern: "customer/{action=Dashboard}",
    defaults: new { controller = "Customer" });

app.MapControllerRoute(
    name: "worker",
    pattern: "worker/{action=Dashboard}",
    defaults: new { controller = "Worker" });

app.MapControllerRoute(
    name: "booking",
    pattern: "booking/{action=BookingForm}",
    defaults: new { controller = "Customer" });

app.MapControllerRoute(
name: "auth",
pattern: "auth/{action=ExternalCallback}",
defaults: new { controller = "Auth" });

app.MapControllerRoute(
    name: "payment-success",
    pattern: "customer/paymentsuccess",
    defaults: new { controller = "Customer", action = "PaymentSuccess" });

app.MapControllerRoute(
    name: "payment-cancel",
    pattern: "customer/paymentcancel",
    defaults: new { controller = "Customer", action = "PaymentCancel" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ===================================
// 🚀 Startup Information
// ===================================

if (app.Environment.IsDevelopment())
{
    Console.WriteLine("=== 🚀 CleanSync WebApp Starting ===");
    Console.WriteLine($"🌍 Environment: {app.Environment.EnvironmentName}");
    Console.WriteLine($"🌐 WebApp: https://localhost:5101 (or configured port)");
    Console.WriteLine($"👤 Identity API: https://localhost:5001");
    Console.WriteLine($"📦 Booking API: https://localhost:6001");
    Console.WriteLine($"🔐 JWT Authentication: Enabled");
    Console.WriteLine("========================================");
}

app.Run();
