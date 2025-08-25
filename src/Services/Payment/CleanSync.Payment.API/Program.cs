using CleanSync.Payment.Application.Services;
using CleanSync.Payment.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Stripe;
using Stripe.Checkout;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

// Enable detailed error messages for debugging
Microsoft.IdentityModel.Logging.IdentityModelEventSource.ShowPII = true;

var builder = WebApplication.CreateBuilder(args);

// 🐛 DEBUG: Check environment detection
Console.WriteLine($"🌍 Environment: {builder.Environment.EnvironmentName}");
Console.WriteLine($"🌍 Is Development: {builder.Environment.IsDevelopment()}");

// Configure Stripe API key
StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];

// Configure DbContext
builder.Services.AddHttpClient();
builder.Services.AddDbContext<PaymentDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PaymentDb")));

// IMPORTANT: Clear default inbound claim type map to prevent claim type translation
JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

// Configure JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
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
        ValidAudience = builder.Configuration["Jwt:Audience"] ?? builder.Configuration["Jwt:Issuer"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
        ClockSkew = TimeSpan.FromMinutes(5)
    };

    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine($"🔒 JWT Authentication failed:");
            Console.WriteLine($"   Exception Type: {context.Exception.GetType().Name}");
            Console.WriteLine($"   Message: {context.Exception.Message}");

            if (context.Exception is SecurityTokenExpiredException)
            {
                context.Response.Headers.Add("Token-Expired", "true");
            }

            return Task.CompletedTask;
        },
        OnTokenValidated = context =>
        {
            var userId = context.Principal?.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value;
            var userName = context.Principal?.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")?.Value;
            var userEmail = context.Principal?.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress")?.Value;
            var userRole = context.Principal?.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;

            Console.WriteLine($"✅ JWT Token validated:");
            Console.WriteLine($"   User ID: {userId}");
            Console.WriteLine($"   User Name: {userName}");
            Console.WriteLine($"   User Email: {userEmail}");
            Console.WriteLine($"   User Role: {userRole}");

            return Task.CompletedTask;
        },
        OnMessageReceived = context =>
        {
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();

            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
            {
                Console.WriteLine($"📨 JWT Token received from Authorization header");
            }

            // Check for token in cookie as fallback
            if (string.IsNullOrEmpty(context.Token))
            {
                var token = context.Request.Cookies["accessToken"];
                if (!string.IsNullOrEmpty(token))
                {
                    context.Token = token;
                    Console.WriteLine("🍪 JWT Token found in cookie");
                }
            }

            return Task.CompletedTask;
        },
        OnChallenge = context =>
        {
            Console.WriteLine($"🚫 Authentication challenge: {context.Error}, {context.ErrorDescription}");
            return Task.CompletedTask;
        }
    };
});

// Add Authorization
builder.Services.AddAuthorization();

// Register application services
builder.Services.AddScoped<Subs>();
builder.Services.AddScoped<PaymentCustomerService>();
builder.Services.AddScoped<SessionService>();
builder.Services.AddScoped<PromotionCodeService>();
builder.Services.AddScoped<SubscriptionService>();
builder.Services.AddMemoryCache();

// =====================
// ✅ CORS CONFIGURATION
// =====================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWebApp", policy =>
    {
        policy.WithOrigins("https://localhost:5101") // only your frontend
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials() // required for cookies or auth headers
              .WithExposedHeaders("Token-Expired"); // optional custom headers
    });
});

// Add Controllers and Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "CleanSync Payment API",
        Version = "v1",
        Description = "Payment processing API for CleanSync"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = @"JWT Authorization header using the Bearer scheme. 
                        Example: 'Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...' ",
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
                }
            },
            new List<string>()
        }
    });
});

var app = builder.Build();

// Developer exception page for detailed errors in Development
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
    Console.WriteLine("✅ Developer exception page enabled");
}
else
{
    app.UseExceptionHandler("/Error");
}

app.UseHttpsRedirection();

// ✅ Use the CORS policy BEFORE Authentication
app.UseCors("AllowWebApp");

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Log JWT configuration on startup
Console.WriteLine($"🔐 JWT Configuration:");
Console.WriteLine($"   Key: {builder.Configuration["Jwt:Key"]?.Substring(0, 10)}...");
Console.WriteLine($"   Issuer: {builder.Configuration["Jwt:Issuer"]}");
Console.WriteLine($"   Audience: {builder.Configuration["Jwt:Audience"] ?? builder.Configuration["Jwt:Issuer"]}");

app.Run();
