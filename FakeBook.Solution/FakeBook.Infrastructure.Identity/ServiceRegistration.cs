
using FakeBook.Infrastructure.Identity.Entities;
using FakeBook.Infrastructure.Identity.Seeds;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FakeBook.Infrastructure.Identity;

public static class ServicesRegistration
{
   
    public static void AddIdentityLayerIocForWebApp(this IServiceCollection services, IConfiguration config)
    {
        GeneralConfiguratin(services, config);

        #region Identity

        
        services.Configure<IdentityOptions>(opt =>
        {
            opt.Password.RequiredLength = 10;
            opt.Password.RequireNonAlphanumeric = false;
            opt.Password.RequireUppercase = false;
            opt.Password.RequireLowercase = false;

            opt.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
            opt.Lockout.MaxFailedAccessAttempts = 5;

            opt.User.RequireUniqueEmail = true;
            opt.SignIn.RequireConfirmedEmail = true;
        });

        services.AddIdentity<UserApp, IdentityRole>()
            .AddEntityFrameworkStores<IdentityDbCont>()
            .AddDefaultTokenProviders();

        services.Configure<DataProtectionTokenProviderOptions>(opt => 
        { 
            opt.TokenLifespan = TimeSpan.FromHours(12); 
        });

       
        services.ConfigureApplicationCookie(opt =>
        {
            opt.ExpireTimeSpan = TimeSpan.FromMinutes(180);
            opt.LoginPath = "/Login";
            opt.AccessDeniedPath = "/AccessDenied";
            opt.SlidingExpiration = true;
        });

        #endregion
    }

    public static async Task RunIdentitySeedAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var servicesProvider = scope.ServiceProvider;
        var userManager = servicesProvider.GetRequiredService<UserManager<UserApp>>();
        var roleManager = servicesProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await DefaultRoles.SeedAsync(roleManager);
        await DefaultUser.SeedAsync(userManager);
        await DefaultAdminUser.SeedAsync(userManager);
    }

    #region Private Methods

    private static void GeneralConfiguratin(IServiceCollection services, IConfiguration config)
    {
        if (config.GetValue<bool>("UseInMemoryDatabase"))
        {
            services.AddDbContext<IdentityDbCont>(opt =>
                opt.UseInMemoryDatabase("AppDb"));
        }
        else
        {
            var connectionString = config.GetConnectionString("DefaultConnection");
            services.AddDbContext<IdentityDbCont>(
                (serviceProvider, opt) =>
                {
                    opt.EnableSensitiveDataLogging();
                    opt.UseSqlServer(connectionString,
                        m => m.MigrationsAssembly(typeof(IdentityDbCont).Assembly.FullName));
                },
                contextLifetime: ServiceLifetime.Scoped,
                optionsLifetime: ServiceLifetime.Scoped
            );
        }
    }
    #endregion
}