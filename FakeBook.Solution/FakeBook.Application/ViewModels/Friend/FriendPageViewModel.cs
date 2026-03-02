using FakeBook.Application.ViewModels.Post;

namespace FakeBook.Application.ViewModels.Friend;

public class FriendPageViewModel
{
    public List<FriendViewModel>? Friends { get; set; }
    public List<PostViewModel>? FriendsPosts { get; set; }
}