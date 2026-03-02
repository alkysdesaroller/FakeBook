using AutoMapper;
using FakeBook.Application.DTOs.BattleShip;
using FakeBook.Application.DTOs.BattleShip.Board;
using FakeBook.Application.DTOs.Comment;
using FakeBook.Application.DTOs.FriendShip;
using FakeBook.Application.DTOs.Post;
using FakeBook.Application.DTOs.Reaction;
using FakeBook.Application.DTOs.Register;
using FakeBook.Application.DTOs.Reply;
using FakeBook.Application.DTOs.User;
using FakeBook.Application.ViewModels;
using FakeBook.Application.ViewModels.BattleShip;
using FakeBook.Application.ViewModels.Comment;
using FakeBook.Application.ViewModels.Friend;
using FakeBook.Application.ViewModels.FriendRequest;
using FakeBook.Application.ViewModels.Login;
using FakeBook.Application.ViewModels.Post;
using FakeBook.Application.ViewModels.Reply;
using FakeBook.Domain.Entities;
using FakeBook.Domain.Enums;

namespace FakeBook.Application.Mappings
{
    public class GeneralProfile : Profile
    {
        public GeneralProfile()
        {
            #region User Mappings

            CreateMap<User, UserDto>()
                .ForMember(dest => dest.MutualFriendsCount, opt => opt.Ignore());

            CreateMap<RegisterDto, User>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Username))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now));

            CreateMap<UpdateUserDTO, User>();

            #endregion

            #region Post Mappings

            CreateMap<Post, PostDto>()
                .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => $"{src.User!.Name} {src.User.LastName}"))
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User!.UserName))
                .ForMember(dest => dest.UserProfilePicture, opt => opt.MapFrom(src => src.User!.ProfilePicture))
                .ForMember(dest => dest.LikesCount, opt => opt.Ignore())
                .ForMember(dest => dest.DislikesCount, opt => opt.Ignore())
                .ForMember(dest => dest.Comments, opt => opt.MapFrom(src => src.Comments));

            CreateMap<CreatePostDto, Post>()
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now));

            CreateMap<UpdatePostDto, Post>();

            #endregion

            #region Comment Mappings

            CreateMap<Comment, CommentDto>()
                .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => $"{src.User!.Name} {src.User.LastName}"))
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User!.UserName))
                .ForMember(dest => dest.UserProfilePicture, opt => opt.MapFrom(src => src.User!.ProfilePicture))
                .ForMember(dest => dest.Replies, opt => opt.MapFrom(src => src.Replies));

            CreateMap<CreateCommentDto, Comment>()
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now));

            CreateMap<UpdateCommentDto, Comment>();

            #endregion

            #region Reply Mappings

            CreateMap<Reply, ReplyDTO>()
                .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => $"{src.User!.Name} {src.User.LastName}"))
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User!.UserName))
                .ForMember(dest => dest.UserProfilePicture, opt => opt.MapFrom(src => src.User!.ProfilePicture));

            CreateMap<CreateReplyDTO, Reply>()
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now));

            CreateMap<UpdateReplyDTO, Reply>();

            #endregion

            #region Reaction Mappings

            CreateMap<Reaction, ReactionDto>();

            CreateMap<CreateReactionDto, Reaction>()
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now));

            #endregion

            #region Friendship Mappings

            CreateMap<User, FriendDto>();

            #endregion

            #region FriendRequest Mappings

            CreateMap<FriendRequest, FriendRequestDto>()
                .ForMember(dest => dest.SenderUsername, opt => opt.MapFrom(src => src.Sender.UserName))
                .ForMember(dest => dest.SenderFullName, opt => opt.MapFrom(src => $"{src.Sender.Name} {src.Sender.LastName}"))
                .ForMember(dest => dest.ReceiverUsername, opt => opt.MapFrom(src => src.Receiver.UserName))
                .ForMember(dest => dest.ReceiverFullName, opt => opt.MapFrom(src => $"{src.Receiver.Name} {src.Receiver.LastName}"))
                .ForMember(dest => dest.StatusText, opt => opt.MapFrom(src => GetFriendRequestStatusText(src.Status)))
                .ForMember(dest => dest.MutualFriendsCount, opt => opt.Ignore());

            CreateMap<CreateFriendRequestDto, FriendRequest>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => FriendRequestStatus.Pending))
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now));

            #endregion

            #region Battleship Game Mappings

            CreateMap<BattleshipGame, BattleshipGameDto>()
                .ForMember(dest => dest.Player1Username, opt => opt.MapFrom(src => src.Player1!.UserName))
                .ForMember(dest => dest.Player1FullName, opt => opt.MapFrom(src => $"{src.Player1!.Name} {src.Player1.LastName}"))
                .ForMember(dest => dest.Player2Username, opt => opt.MapFrom(src => src.Player2!.UserName))
                .ForMember(dest => dest.Player2FullName, opt => opt.MapFrom(src => $"{src.Player2!.Name} {src.Player2.LastName}"))
                .ForMember(dest => dest.WinnerUsername, opt => opt.MapFrom(src => src.Winner != null ? src.Winner.UserName : null))
                .ForMember(dest => dest.CurrentTurnUsername, opt => opt.MapFrom(src => 
                    src.CurrentTurnUserId == src.Player1Id ? src.Player1!.UserName : src.Player2!.UserName))
                .ForMember(dest => dest.StatusText, opt => opt.MapFrom(src => GetGameStatusText(src.Status)))
                .ForMember(dest => dest.GameDuration, opt => opt.MapFrom(src => 
                    src.FinishedDate.HasValue 
                        ? src.FinishedDate.Value - src.CreatedDate 
                        : DateTime.Now - src.CreatedDate))
                .ForMember(dest => dest.IsWinner, opt => opt.Ignore())
                .ForMember(dest => dest.IsMyTurn, opt => opt.Ignore());

            CreateMap<CreateGameDto, BattleshipGame>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => GameStatus.Setup))
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.LastActivityDate, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Player1Ready, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.Player2Ready, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.CurrentTurnUserId, opt => opt.MapFrom(src => src.Player1Id));

            CreateMap<Ship, ShipDto>()
                .ForMember(dest => dest.TypeText, opt => opt.MapFrom(src => GetShipTypeText(src.Type)))
                .ForMember(dest => dest.IsPositioned, opt => opt.MapFrom(src => src.Positions!.Any()))
                .ForMember(dest => dest.Positions, opt => opt.MapFrom(src => src.Positions));

            CreateMap<ShipPosition, ShipPositionDto>();

            CreateMap<AttackDto, Attack>()
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now));

            CreateMap<GameStatsDto, GameStatsViewModel>();

            #endregion

            #region Account ViewModels

            CreateMap<LoginViewModel, LoginDto>();

            CreateMap<RegisterViewModel, RegisterDto>();

            CreateMap<ForgotPasswordViewModel, ForgotPasswordDto>();

            CreateMap<ResetPasswordViewModel, ResetPasswordDto>();

            #endregion

            #region Post ViewModels

            CreateMap<PostDto, PostViewModel>()
                .ForMember(dest => dest.IsOwner, opt => opt.Ignore())
                .ForMember(dest => dest.CurrentUserReaction, opt => opt.Ignore());

            CreateMap<CreatePostViewModel, CreatePostDto>();

            CreateMap<EditPostViewModel, UpdatePostDto>();

            #endregion

            #region Comment ViewModels

            CreateMap<CommentDto, CommentViewModel>()
                .ForMember(dest => dest.IsOwner, opt => opt.Ignore());

            CreateMap<CreateCommentViewModel, CreateCommentDto>();

            #endregion

            #region Reply ViewModels

            CreateMap<ReplyDTO, ReplyViewModel>()
                .ForMember(dest => dest.IsOwner, opt => opt.Ignore());

            CreateMap<CreateReplyViewModel, CreateReplyDTO>();

            #endregion

            #region Friend ViewModels

            CreateMap<FriendDto, FriendViewModel>();

            #endregion

            #region FriendRequest ViewModels

            CreateMap<FriendRequestDto, FriendRequestViewModel>();

            CreateMap<UserDto, SelectUserViewModel>();

            #endregion

            #region Battleship ViewModels

            CreateMap<UserDto, SelectOpponentViewModel>();

            #endregion
        }

        #region Helper Methods

        private string GetFriendRequestStatusText(FriendRequestStatus status)
        {
            return status switch
            {
                FriendRequestStatus.Pending => "En espera de respuesta",
                FriendRequestStatus.Accepted => "Aceptada",
                FriendRequestStatus.Rejected => "Rechazada",
                _ => "Desconocido"
            };
        }

        private string GetGameStatusText(GameStatus status)
        {
            return status switch
            {
                GameStatus.Setup => "Configurando barcos",
                GameStatus.InProgress => "En progreso",
                GameStatus.Finished => "Finalizado",
                _ => "Desconocido"
            };
        }

        private string GetShipTypeText(ShipType type)
        {
            return type switch
            {
                ShipType.TwoPosition => "Barco de 2 posiciones",
                ShipType.ThreePosition1 => "Barco de 3 posiciones (1)",
                ShipType.ThreePosition2 => "Barco de 3 posiciones (2)",
                ShipType.FourPosition => "Barco de 4 posiciones",
                ShipType.FivePosition => "Barco de 5 posiciones",
                _ => "Barco desconocido"
            };
        }

        #endregion
    }
}