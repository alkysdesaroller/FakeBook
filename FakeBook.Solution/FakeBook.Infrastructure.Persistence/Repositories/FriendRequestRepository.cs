using FakeBook.Application.Interfaces;
using FakeBook.Domain.Entities;
using FakeBook.Domain.Enums;
using FakeBook.Infrastructure.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;

namespace FakeBook.Infrastructure.Persistence.Repositories;

public class FriendRequestRepository(FakeBookDbContext context)
    : GenericRepository<FriendRequest>(context), IFriendRequestRepository
{
    public async Task<List<FriendRequest>> GetPendingRequestsForUserAsync(string userId)
    {
        return await _entities
            .Include(fr => fr.Sender)
            .Include(fr => fr.Receiver)
            .Where(fr => fr.ReceiverId == userId && fr.Status == FriendRequestStatus.Pending)
            .OrderByDescending(fr => fr.CreatedDate)
            .ToListAsync();
    }

    public async Task<List<FriendRequest>> GetSentRequestsByUserAsync(string userId)
    {
        return await _entities
            .Include(fr => fr.Sender)
            .Include(fr => fr.Receiver)
            .Where(fr => fr.SenderId == userId)
            .OrderByDescending(fr => fr.CreatedDate)
            .ToListAsync();
    }

    public async Task<int> GetPendingRequestsCountAsync(string userId)
    {
        return await _entities
            .CountAsync(fr => fr.ReceiverId == userId && fr.Status == FriendRequestStatus.Pending);
    }

    public async Task<FriendRequest> GetRequestBetweenUsersAsync(string senderId, string receiverId)
    {
        return (await _entities
            .FirstOrDefaultAsync(fr => fr.SenderId == senderId && fr.ReceiverId == receiverId))!;
    }

    public async Task<bool> HasActiveFriendRequestAsync(string user1Id, string user2Id)
    {
        return await _entities.AnyAsync(fr =>
            ((fr.SenderId == user1Id && fr.ReceiverId == user2Id) ||
             (fr.SenderId == user2Id && fr.ReceiverId == user1Id)) &&
            fr.Status == FriendRequestStatus.Pending);
    }
}