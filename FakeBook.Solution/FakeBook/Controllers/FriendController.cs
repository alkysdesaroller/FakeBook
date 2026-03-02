using System.Security.Claims;
using AutoMapper;
using FakeBook.Application.Interfaces.Services;
using FakeBook.Application.ViewModels.Friend;
using FakeBook.Application.ViewModels.Post;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FakeBook_.Controllers;

 [Authorize]
    public class FriendController(
        IFriendshipService friendshipService,
        IPostService postService,
        IReactionService reactionService,
        IMapper mapper)
        : Controller
    {
        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();

            // Obtener amigos
            var friendsDto = await friendshipService.GetUserFriendsAsync(userId);
            var friends = mapper.Map<List<FriendViewModel>>(friendsDto);

            // Obtener publicaciones de amigos
            var postsDto = await postService.GetFriendsPostsAsync(userId);
            var posts = mapper.Map<List<PostViewModel>>(postsDto);

            // Cargar reacciones del usuario
            foreach (var post in posts)
            {
                post.IsOwner = false; // No son propias
                var reaction = await reactionService.GetUserReactionOnPostAsync(userId, post.Id);
                post.CurrentUserReaction = reaction.Type;

                // Marcar comentarios y replies como propios si corresponde
                foreach (var comment in post.Comments)
                {
                    comment.IsOwner = comment.UserId == userId;

                    foreach (var reply in comment.Replies!)
                    {
                        reply.IsOwner = reply.UserId == userId;
                    }
                }
            }

            var viewModel = new FriendPageViewModel
            {
                Friends = friends,
                FriendsPosts = posts
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> FriendPosts(string friendId)
        {
            if (string.IsNullOrEmpty(friendId))
            {
                return RedirectToAction(nameof(Index));
            }

            var userId = GetCurrentUserId();

            // Verificar que son amigos
            var areFriends = await friendshipService.AreFriendsAsync(userId, friendId);
            if (!areFriends)
            {
                return RedirectToAction(nameof(Index));
            }

            // Obtener publicaciones del amigo
            var postsDto = await postService.GetFriendPostsAsync(userId, friendId);
            var posts = mapper.Map<List<PostViewModel>>(postsDto);

            // Cargar reacciones del usuario
            foreach (var post in posts)
            {
                post.IsOwner = false;
                var reaction = await reactionService.GetUserReactionOnPostAsync(userId, post.Id);
                post.CurrentUserReaction = reaction.Type;

                foreach (var comment in post.Comments)
                {
                    comment.IsOwner = comment.UserId == userId;

                    foreach (var reply in comment.Replies!)
                    {
                        reply.IsOwner = reply.UserId == userId;
                    }
                }
            }

            ViewBag.FriendName = posts.FirstOrDefault()?.UserFullName ?? "Amigo";
            ViewBag.FriendUsername = posts.FirstOrDefault()?.Username ?? "";

            return View(posts);
        }

        [HttpPost]
        public async Task<IActionResult> RemoveFriend(string friendId)
        {
            if (string.IsNullOrEmpty(friendId))
            {
                return RedirectToAction(nameof(Index));
            }

            var userId = GetCurrentUserId();
            await friendshipService.RemoveFriendshipAsync(userId, friendId);

            return RedirectToAction(nameof(Index));
        }
    }