using FakeBook.Domain.Enums;

namespace FakeBook.Application.ViewModels.FriendRequest;

public class FriendRequestViewModel
{
    public int Id { get; set; }
    public string SenderId { get; set; } = string.Empty;
    public string SenderUsername { get; set; } = string.Empty;
    public string SenderFullName { get; set; } = string.Empty;
    public string SenderProfilePicture { get; set; } = string.Empty;
    public string ReceiverId { get; set; } = string.Empty;
    public string ReceiverUsername { get; set; } = string.Empty;
    public string ReceiverFullName { get; set; } = string.Empty;
    public string ReceiverProfilePicture { get; set; } = string.Empty;
    public FriendRequestStatus Status { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public int MutualFriendsCount { get; set; }
}