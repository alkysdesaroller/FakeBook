
using FakeBook.Application.Interfaces;
using FakeBook.Domain.Entities;
using FakeBook.Infrastructure.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;

namespace FakeBook.Infrastructure.Persistence.Repositories;

public class PostRepository(FakeBookDbContext context) :  GenericRepository<Post>(context), IPostRepository
{
    private readonly FakeBookDbContext _context = context;
    
     public async Task<List<Post>> GetUserPostsAsync(string userId)
        {
            return await _entities
                .Include(p => p.User)
                .Include(p => p.Comments)!
                .ThenInclude(c => c.User)
                .Include(p => p.Comments)!
                    .ThenInclude(c => c.Replies)
                        .ThenInclude(r => r.User)
                .Include(p => p.Reactions)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();
        }

        public async Task<List<Post>> GetPostsWithCommentsAsync(string userId)
        {
            return await _entities
                .Include(p => p.User)
                .Include(p => p.Comments)!
                .ThenInclude(c => c.User)
                .Include(p => p.Comments)!
                    .ThenInclude(c => c.Replies)
                        .ThenInclude(r => r.User)
                .Include(p => p.Reactions)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();
        }

        public async Task<List<Post>> GetFriendsPostsAsync(string userId)
        {
            // Obtener IDs de los amigos del usuario(SI EH QUE TIENE!!)
            var friendIds = await _context.Friendships
                .Where(f => f.User1Id == userId || f.User2Id == userId)
                .Select(f => f.User1Id == userId ? f.User2Id : f.User1Id)
                .ToListAsync();

            return await _entities
                .Include(p => p.User)
                .Include(p => p.Comments)!
                .ThenInclude(c => c.User)
                .Include(p => p.Comments)!
                    .ThenInclude(c => c.Replies)
                        .ThenInclude(r => r.User)
                .Include(p => p.Reactions)
                .Where(p => friendIds.Contains(p.UserId))
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();
        }

        public async Task<Post> GetPostWithDetailsAsync(int postId)
        {
            return (await _entities
                .Include(p => p.User)
                .Include(p => p.Comments)!
                .ThenInclude(c => c.User)
                .Include(p => p.Comments)!
                .ThenInclude(c => c.Replies)
                .ThenInclude(r => r.User)
                .Include(p => p.Reactions)
                .FirstOrDefaultAsync(p => p.Id == postId))!;
        }
    }
