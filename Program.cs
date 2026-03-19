using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ShopSphere.Data;
using ShopSphere.Services.Auth;
using ShopSphere.Services.Security;
using ShopSphere.Services.Seller;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

/*--------------------------Add Services to the container---------------------------*/

builder.Services.AddControllers();

/*---------------------Register ShopSphereDbContext with SQL Server------------------*/

builder.Services.AddDbContext<ShopSphereDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConnectionString")));

/*--------------Register Services for Dependency Injection-------------------*/

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<ISellerService, SellerService>();
//builder.Services.AddScoped<IProductService, ProductService>(); 
//builder.Services.AddScoped<IInventoryService, InventoryService>();
//builder.Services.AddScoped<IOrderService, OrderService>();
//builder.Services.AddScoped<IReturnsService, ReturnsService>();
//builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
//builder.Services.AddScoped<INotificationService, NotificationService>();

/*-------------------------------Configure JWT Authentication-------------------------------*/

var Key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(Options =>
{
    Options.TokenValidationParameters = new TokenValidationParameters
    {
        // Validate Token Issuer
        ValidateIssuer = false,                    // Disable issuer validation

        // Validate Token Audiance
        ValidateAudience = false,                 // Disable Audiance validation

        // Validate Token Expiry
        ValidateLifetime = true,

        // Validate Security Key
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audiance"],

        IssuerSigningKey = new SymmetricSecurityKey(Key)
    };
});


var app = builder.Build();

/*---------------Middleware Pipeline------------------------*/

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();//

app.Run();