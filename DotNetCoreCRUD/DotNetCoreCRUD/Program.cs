using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using DotNetCoreCRUD.Models;

var builder = WebApplication.CreateBuilder(args);

// ================================
// 1️⃣ Add DB Context
// ================================
builder.Services.AddDbContext<CRUDDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("cruddb")));

// ================================
// 2️⃣ Add Controllers
// ================================
builder.Services.AddControllers();

// ================================
// 3️⃣ Configure JWT Authentication
// ================================
var jwtKey = builder.Configuration["Jwt:Key"] ?? "default_super_secret_key";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "default_issuer";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "default_audience";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // ✅ for development only
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience
    };
});

// ================================
// 4️⃣ Enable Swagger
// ================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ================================
// 5️⃣ Enable CORS
// ================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// ================================
// 6️⃣ Build App
// ================================
var app = builder.Build();

// ================================
// 7️⃣ Middleware Pipeline
// ================================
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// ✅ Place Swagger BEFORE HTTPS redirection
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "DotNetCoreCRUD v1");
    c.RoutePrefix = string.Empty; // optional → makes Swagger the home page
});

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
