using AutoMapper;
using BusinessLogic.Contracts;
using BusinessLogic.Mapping;
using BusinessLogic.Services;
using DataAccess.Contracts;
using DataAccess.DBContext;
using DataAccess.Repositories;
using Domain.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace UI
{
    public class RegisterServices
    {
        public static void RegisterServicesUi(WebApplicationBuilder builder)
        {
            builder.Services.AddControllersWithViews();

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(option =>
            {
                option.LoginPath = "/Login";
                option.AccessDeniedPath = "/AccessDenied";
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

            

            builder.Services.AddAuthorization();

            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console().WriteTo.MSSqlServer(
                connectionString: builder.Configuration.GetConnectionString("DefaultConnection"),
                tableName: "Log",
                autoCreateSqlTable: true).CreateLogger();
            builder.Host.UseSerilog();

            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<ISubscriptionPackages, SubscriptionPackagesServices>();
            builder.Services.AddScoped<ICity, CityServices>();
            builder.Services.AddScoped<ICountry , CountryServices>();
            builder.Services.AddScoped<IHomeSlider , HomeSliderServices>();
            builder.Services.AddScoped<IPaymentMethod , PaymentMethodServices>();
            builder.Services.AddScoped<ISetting ,  SettingServices>();
            builder.Services.AddScoped<ICarrier, CarrierServices>();
            builder.Services.AddScoped<IShipment, ShipmentServices>();
            builder.Services.AddScoped<IShipmentStatus,ShipmentStatusServices>();
            builder.Services.AddScoped<IShipmentType, ShipmentTypeServices>();
            builder.Services.AddScoped<ISubscriptionPackages,SubscriptionPackagesServices>();
            builder.Services.AddScoped<IUsersReceiver,UsersReceiverServices>();
            builder.Services.AddScoped<IUsersSender, UsersSenderServices>();
            builder.Services.AddScoped<IUserSubscription, UserSubscriptionServices>();
            builder.Services.AddScoped<IUser, UserServices>();

            //builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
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
