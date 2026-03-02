using FakeBook.Application.Interfaces;
using FakeBook.Infrastructure.Persistence.DbContext;
using FakeBook.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FakeBook.Infrastructure.Persistence;

public static class ServiceRegistration
{
    public static void AddPersistenceInfraesctruture(this IServiceCollection services, IConfiguration config)
    {
        #region Dbcontext

//DbContext E'te ejel regitro😣😣😣😣
        if (config.GetValue<bool>("UseInMemoryDatabase"))
        {
            services.AddDbContext<FakeBookDbContext>(opt =>
                opt.UseInMemoryDatabase("AppDb"));
        }
        else
        {
            var connectionString = config.GetConnectionString("DefaultConnection");
            services.AddDbContext<FakeBookDbContext>(
                (serviceProvider, opt) =>
                {
                    opt.EnableSensitiveDataLogging();
                    opt.UseSqlServer(connectionString,
                        m => m.MigrationsAssembly(typeof(FakeBookDbContext).Assembly.FullName));
                },
                contextLifetime: ServiceLifetime.Scoped,
                optionsLifetime: ServiceLifetime.Scoped
            );
        }

        #endregion
        
        #region Repositories
        services.AddTransient(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddTransient<IUserRepository, UserRepository>();
        services.AddTransient<IPostRepository, PostRepository>();
        services.AddTransient<ICommentRespository, CommentRepository>();
        services.AddTransient<IReplyRepository, ReplyRepository>();
        services.AddTransient<IReactionRepository, ReactionRepository>();
        services.AddTransient<IFriendShipRepository, FriendshipRepository>();
        services.AddTransient<IFriendRequestRepository, FriendRequestRepository>();
        services.AddTransient<IBattleshipGameRepository, BattleshipRepository>();
        services.AddTransient<IShipRepository, ShipRepository>();
        services.AddTransient<IShipPositionRepository, ShipPosittionRepository>();
        services.AddTransient<IAttackRepository, AttackRepository>();
        services.AddTransient<IUserTokenRepository, UserTokenRepository>();
        #endregion
    }
}