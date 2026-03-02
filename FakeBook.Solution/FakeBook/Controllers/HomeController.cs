
using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using FakeBook.Application.DTOs.Comment;
using FakeBook.Application.DTOs.Post;
using FakeBook.Application.DTOs.Reaction;
using FakeBook.Application.DTOs.Reply;
using FakeBook.Application.Helpers;
using FakeBook.Application.Interfaces.Services;
using FakeBook.Application.ViewModels.Comment;
using FakeBook.Application.ViewModels.Post;
using FakeBook.Application.ViewModels.Reply;
using FakeBook.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace FakeBook_.Controllers;
[Authorize]
    public class HomeController(
        IPostService postService,
        ICommentService commentService,
        IReplyService replyService,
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
            var posts = await postService.GetUserPostsAsync(userId);

            var postViewModels = mapper.Map<List<PostViewModel>>(posts);

            // Marcar posts como propios y cargar reacciones del usuario
            foreach (var post in postViewModels)
            {
                post.IsOwner = post.UserId == userId;

                // Cargar reacción del usuario actual
                var reaction = await reactionService.GetUserReactionOnPostAsync(userId, post.Id);
                post.CurrentUserReaction = reaction.Type;

                // Marcar comentarios y replies como propios
                foreach (var comment in post.Comments)
                {
                    comment.IsOwner = comment.UserId == userId;

                    foreach (var reply in comment.Replies!)
                    {
                        reply.IsOwner = reply.UserId == userId;
                    }
                }
            }

            return View(postViewModels);
        }

        [HttpGet]
        public IActionResult CreatePost()
        {
            return View(new CreatePostViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> CreatePost(CreatePostViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var userId = GetCurrentUserId();
            vm.UserId = userId;

            // Validar según el tipo de medio
            if (vm.MediaType == PostMediaType.Image)
            {
                if (vm.ImageFile == null)
                {
                    vm.HasError = true;
                    vm.Error = "Debe seleccionar una imagen";
                    return View(vm);
                }

                if (!FileHelper.IsValidImage(vm.ImageFile))
                {
                    vm.HasError = true;
                    vm.Error = "El archivo debe ser una imagen válida (jpg, jpeg, png, gif)";
                    return View(vm);
                }

                if (!FileHelper.IsValidImageSize(vm.ImageFile, 10))
                {
                    vm.HasError = true;
                    vm.Error = "La imagen no debe superar los 5MB";
                    return View(vm);
                }
            }
            else if (vm.MediaType == PostMediaType.Video)
            {
                if (string.IsNullOrWhiteSpace(vm.VideoUrl))
                {
                    vm.HasError = true;
                    vm.Error = "Debe proporcionar una URL de YouTube";
                    return View(vm);
                }

                if (!YoutubeHelper.IsValidYouTubeUrl(vm.VideoUrl))
                {
                    vm.HasError = true;
                    vm.Error = "La URL de YouTube no es válida";
                    return View(vm);
                }
            }

            var dto = mapper.Map<CreatePostDto>(vm);

            // Subir imagen si existe
            if (vm.MediaType == PostMediaType.Image && vm.ImageFile != null)
            {
                dto.MediaUrl = await FileHelper.UploadFileAsync(vm.ImageFile, "posts");
            }
            else if (vm.MediaType == PostMediaType.Video)
            {
                // Extraer ID del video y crear URL embed
                var videoId = YoutubeHelper.ExtractVideoId(vm.VideoUrl);
                dto.MediaUrl = YoutubeHelper.GetEmbedUrl(videoId);
            }

            await postService.CreatePostAsync(dto);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> EditPost(int id)
        {
            var userId = GetCurrentUserId();
            var post = await postService.GetPostByIdAsync(id);

            if (post == null! || post.UserId != userId)
            {
                return RedirectToAction(nameof(Index));
            }

            var vm = new EditPostViewModel
            {
                Id = post.Id,
                Content = post.Content,
                MediaType = post.MediaType,
                CurrentImageUrl = post.MediaUrl,
                VideoUrl = post.MediaUrl,
                UserId = userId
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> EditPost(EditPostViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var userId = GetCurrentUserId();

            // Validar según el tipo de medio
            if (vm.MediaType == PostMediaType.Image)
            {
                if (vm.ImageFile != null)
                {
                    if (!FileHelper.IsValidImage(vm.ImageFile))
                    {
                        vm.HasError = true;
                        vm.Error = "El archivo debe ser una imagen válida";
                        return View(vm);
                    }

                    if (!FileHelper.IsValidImageSize(vm.ImageFile, 10))
                    {
                        vm.HasError = true;
                        vm.Error = "La imagen no debe superar los 5MB";
                        return View(vm);
                    }
                }
            }
            else if (vm.MediaType == PostMediaType.Video)
            {
                if (string.IsNullOrWhiteSpace(vm.VideoUrl))
                {
                    vm.HasError = true;
                    vm.Error = "Debe proporcionar una URL de YouTube";
                    return View(vm);
                }

                if (!YoutubeHelper.IsValidYouTubeUrl(vm.VideoUrl))
                {
                    vm.HasError = true;
                    vm.Error = "La URL de YouTube no es válida";
                    return View(vm);
                }
            }

            var dto = mapper.Map<UpdatePostDto>(vm);

            // Subir nueva imagen si existe
            if (vm.MediaType == PostMediaType.Image && vm.ImageFile != null)
            {
                dto.MediaUrl = await FileHelper.UploadFileAsync(vm.ImageFile, "posts", vm.CurrentImageUrl);
            }
            else if (vm.MediaType == PostMediaType.Video)
            {
                var videoId = YoutubeHelper.ExtractVideoId(vm.VideoUrl);
                dto.MediaUrl = YoutubeHelper.GetEmbedUrl(videoId);
            }
            else if (vm.MediaType == PostMediaType.Image)
            {
                // Mantener imagen actual
                dto.MediaUrl = vm.CurrentImageUrl;
            }

            await postService.UpdatePostAsync(dto);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> DeletePost(int id)
        {
            var userId = GetCurrentUserId();
            await postService.DeletePostAsync(id, userId);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> AddComment(CreateCommentViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction(nameof(Index));
            }

            var userId = GetCurrentUserId();
            vm.UserId = userId;

            var dto = mapper.Map<CreateCommentDto>(vm);
            await commentService.CreateCommentAsync(dto);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var userId = GetCurrentUserId();
            await commentService.DeleteCommentAsync(id, userId);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> AddReply(CreateReplyViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction(nameof(Index));
            }

            var userId = GetCurrentUserId();
            vm.UserId = userId;

            var dto = mapper.Map<CreateReplyDTO>(vm);
            await replyService.CreateReplyAsync(dto);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteReply(int id)
        {
            var userId = GetCurrentUserId();
            await replyService.DeleteReplyAsync(id, userId);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleReaction(int postId, ReactionType type)
        {
            var userId = GetCurrentUserId();

            // Verificar si ya tiene reacción
            var existingReaction = await reactionService.GetUserReactionOnPostAsync(userId, postId);

            if (existingReaction != null! && existingReaction.Type == type)
            {
                // Eliminar reacción si es la misma
                await reactionService.RemoveReactionAsync(postId, userId);
            }
            else
            {
                // Agregar o actualizar reacción
                var dto = new CreateReactionDto
                {
                    PostId = postId,
                    UserId = userId,
                    Type = type
                };

                await reactionService.AddOrUpdateReactionAsync(dto);
            }

            return RedirectToAction(nameof(Index));
        }
    }
