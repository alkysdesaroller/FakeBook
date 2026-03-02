using System.Reflection;
using FakeBook.Application.Interfaces.Services;
using FakeBook.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FakeBook.Application;

public static class ServiceRegistration
{
    public static void AddApplicationLayer(this IServiceCollection services)
    {
        #region AutoMapper
        // AutoMapper
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        #endregion
        
        #region Services

        // Servicios Específicos
        //services.AddTransient<IAccountService, AccountService>();
        services.AddTransient<IUserService, UserService>();
        services.AddTransient<IPostService, PostService>();
        services.AddTransient<ICommentService, CommentService>();
        services.AddTransient<IReplyService, ReplyService>();
        services.AddTransient<IReactionService, ReactionService>();
        services.AddTransient<IFriendshipService, FriendshipService>();
        services.AddTransient<IFriendRequestService, FriendRequestService>();
        services.AddTransient<IBattleshipGameService, BattleshipGameService>();
        services.AddTransient<IAccountService, AccountService>();

        #endregion
    }
}