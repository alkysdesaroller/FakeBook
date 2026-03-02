namespace FakeBook.Application.ViewModels.FriendRequest;

public class FriendRequestPageViewModel
{
    public List<FriendRequestViewModel>? PendingRequests { get; set; } 
    public List<FriendRequestViewModel>? SentRequests { get; set; }
}