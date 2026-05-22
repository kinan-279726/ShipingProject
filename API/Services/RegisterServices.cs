using AutoMapper;
using BusinessLogic.Contracts;
using BusinessLogic.Mapping;
using BusinessLogic.Services;
using DataAccess.Contracts;
using DataAccess.DBContext;
using DataAccess.Repositories;
using Domain.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;

namespace API.Services
{
    public class RegisterServices
    {
        public static void RegisterServicesAPI(WebApplicationBuilder builder)
        {
            builder.Services.AddControllers();

            builder.Services.AddControllersWithViews();

            builder.Services.AddEndpointsApiExplorer();

            // var key = Encoding.ASCII.GetBytes("secretKey");

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme; // للـ Web UI
            })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["JWTSettings:Issuer"], // ✅ أضف هذا في appsettings.json
            ValidateAudience = true,
            ValidAudience = builder.Configuration["JWTSettings:Audience"], // ✅ أضف هذا في appsettings.json
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.ASCII.GetBytes(builder.Configuration["JWTSettings:SecretKey"]))
        };
    })
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
    {
        options.LoginPath = "/Login";
        options.AccessDeniedPath = "/AccessDenied";
        options.SlidingExpiration = true;
        options.Cookie.IsEssential = true;
        options.ExpireTimeSpan = TimeSpan.FromDays(1);
    });
            builder.Services.AddDistributedMemoryCache(); // للتخزين المؤقت
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            builder.Services.AddDbContext<ShippingProjectContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddIdentity<TbBaseUsers, IdentityRole<Guid>>(options =>
            {
                // Configure Identity options if needed
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;

                // Lockout settings
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

                // User settings
                options.User.RequireUniqueEmail = true;
            }).AddEntityFrameworkStores<ShippingProjectContext>()  // ✅ This registers IUserStore and IRoleStore
                .AddDefaultTokenProviders();

            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console().WriteTo.MSSqlServer(
                connectionString: builder.Configuration.GetConnectionString("DefaultConnection"),
                tableName: "Log",
                autoCreateSqlTable: true).CreateLogger();
            builder.Host.UseSerilog();

            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<ISubscriptionPackages, SubscriptionPackagesServices>();
            builder.Services.AddScoped<ICity, CityServices>();
            builder.Services.AddScoped<ICountry, CountryServices>();
            builder.Services.AddScoped<IHomeSlider, HomeSliderServices>();
            builder.Services.AddScoped<IPaymentMethod, PaymentMethodServices>();
            builder.Services.AddScoped<ISetting, SettingServices>();
            builder.Services.AddScoped<ICarrier, CarrierServices>();
            builder.Services.AddScoped<IShipment, ShipmentServices>();
            builder.Services.AddScoped<IShipmentStatus, ShipmentStatusServices>();
            builder.Services.AddScoped<IShipmentType, ShipmentTypeServices>();
            builder.Services.AddScoped<ISubscriptionPackages, SubscriptionPackagesServices>();
            builder.Services.AddScoped<IUsersReceiver, UsersReceiverServices>();
            builder.Services.AddScoped<IUsersSender, UsersSenderServices>();
            builder.Services.AddScoped<IUserSubscription, UserSubscriptionServices>();
            builder.Services.AddScoped<IUser, UserServices>();
            builder.Services.AddScoped<IRefreshtoken, RefreshTokenServices>();
            builder.Services.AddScoped<TokenService>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            //builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
            //autoMappper
            builder.Services.AddSingleton(provider =>
            {
                // 1. الحصول على LoggerFactory من Service Provider
                var loggerFactory = provider.GetRequiredService<ILoggerFactory>();

                // 2. إنشاء تعبير التهيئة
                var configExpression = new MapperConfigurationExpression();
                configExpression.AddProfile<MappingProfile>(); // أضف الـ Profile الخاص بك

                // 3. إنشاء MapperConfiguration مع تمرير المعاملات الصحيحة
                var mapperConfig = new MapperConfiguration(configExpression, loggerFactory);

                return mapperConfig.CreateMapper();
            });
        }
    }
}
