using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using PLM.Data;
using PLM.Repositories;
using PLM.Services;
using PLM.Helpers;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ----------------------
// 1. DbContext
// ----------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ----------------------
// 2. Repositories & Services
// ----------------------
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<JwtHelper>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

// ----------------------
// 3. CORS (NOUVEAU : Autorise Angular)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy => policy.WithOrigins("http://localhost:4200")
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});
// ----------------------
// 4. Controllers
// ----------------------
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // 1. Transforme l'Enum en texte ("Styliste") au lieu de 0
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        
        // 2. Garde le nom EXACT des propriétés (Role au lieu de role)
        options.JsonSerializerOptions.PropertyNamingPolicy = null; 
    });

// ----------------------
// 5. Swagger + JWT
// ----------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "PLM API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Entrer le token JWT"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            new string[] {}
        }
    });
});

// ----------------------
// 6. JWT Authentication
// ----------------------
var jwtKey = builder.Configuration["Jwt:Key"] ?? "Cle_Super_Secrete_De_Mon_Projet_PFE_2026";
var key = Encoding.UTF8.GetBytes(jwtKey);
var issuer = builder.Configuration["Jwt:Issuer"] ?? "PLM";
var audience = builder.Configuration["Jwt:Audience"] ?? "PLM";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// ----------------------
// 7. Middleware (L'ordre est CRITIQUE)
// ----------------------
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "PLM API V1");
    c.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();

// NOUVEAU : Doit être AVANT Authentication et Authorization
app.UseCors("AllowAngular"); 

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();