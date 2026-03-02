namespace FakeBook.Application.ViewModels.FriendRequest;

public class SelectUserViewModel
{
    public string Id { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string ProfilePicture { get; set; } = string.Empty;
    public int MutualFriendsCount { get; set; }
    public string FullName => $"{FirstName} {LastName}";
}