using FakeBook.Domain.Common;
using FakeBook.Domain.Enums;

namespace FakeBook.Domain.Entities;

public class FriendRequest : BaseEntity
{
    public string SenderId { get; set; }
    public string ReceiverId { get; set; }
    public FriendRequestStatus Status { get; set; }
    
    //Navigate, I am Really Full of write this.
    public User Sender { get; set; }
    public User Receiver { get; set; }
    
}