using System.Security.Claims;
using AutoMapper;
using FakeBook.Application.DTOs.FriendShip;
using FakeBook.Application.Interfaces.Services;
using FakeBook.Application.ViewModels.FriendRequest;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FakeBook_.Controllers;

 [Authorize]
    public class FriendRequestController(
        IFriendRequestService friendRequestService,
        IUserService userService,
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

            // Obtener solicitudes pendientes (recibidas)
            var pendingDto = await friendRequestService.GetPendingRequestsAsync(userId);
            var pendingRequests = mapper.Map<List<FriendRequestViewModel>>(pendingDto);

            // Obtener solicitudes enviadas
            var sentDto = await friendRequestService.GetSentRequestsAsync(userId);
            var sentRequests = mapper.Map<List<FriendRequestViewModel>>(sentDto);

            var viewModel = new FriendRequestPageViewModel
            {
                PendingRequests = pendingRequests,
                SentRequests = sentRequests
            };

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult AcceptRequest(int id, string senderUsername)
        {
            ViewBag.RequestId = id;
            ViewBag.SenderUsername = senderUsername;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmAcceptRequest(int id)
        {
            var userId = GetCurrentUserId();
            var result = await friendRequestService.AcceptFriendRequestAsync(id, userId);

            if (!result)
            {
                TempData["Error"] = "No se pudo aceptar la solicitud";
            }
            else
            {
                TempData["Success"] = "Solicitud aceptada exitosamente";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult RejectRequest(int id, string senderUsername)
        {
            ViewBag.RequestId = id;
            ViewBag.SenderUsername = senderUsername;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmRejectRequest(int id)
        {
            var userId = GetCurrentUserId();
            var result = await friendRequestService.RejectFriendRequestAsync(id, userId);

            if (!result)
            {
                TempData["Error"] = "No se pudo rechazar la solicitud";
            }
            else
            {
                TempData["Success"] = "Solicitud rechazada";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult DeleteRequest(int id, string receiverUsername)
        {
            ViewBag.RequestId = id;
            ViewBag.ReceiverUsername = receiverUsername;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmDeleteRequest(int id)
        {
            var userId = GetCurrentUserId();
            var result = await friendRequestService.DeleteFriendRequestAsync(id, userId);

            if (!result)
            {
                TempData["Error"] = "No se pudo eliminar la solicitud";
            }
            else
            {
                TempData["Success"] = "Solicitud eliminada";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> SelectUser(string search = "")
        {
            var userId = GetCurrentUserId();
            var availableUsers = await userService.GetAvailableUsersForFriendRequestAsync(userId);

            var users = mapper.Map<List<SelectUserViewModel>>(availableUsers);

            // Filtrar por búsqueda si existe
            if (!string.IsNullOrWhiteSpace(search))
            {
                users = users.Where(u => u.Username.Contains(search, StringComparison.OrdinalIgnoreCase))
                            .ToList();
            }

            ViewBag.Search = search;

            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> SendRequest(string selectedUserId)
        {
            if (string.IsNullOrEmpty(selectedUserId))
            {
                TempData["Error"] = "Debe seleccionar un usuario";
                return RedirectToAction(nameof(SelectUser));
            }

            var userId = GetCurrentUserId();

            var dto = new CreateFriendRequestDto
            {
                SenderId = userId,
                ReceiverId = selectedUserId
            };

            var result = await friendRequestService.SendFriendRequestAsync(dto);

            if (result == null!)
            {
                TempData["Error"] = "No se pudo enviar la solicitud. Ya existe una solicitud activa o son amigos.";
            }
            else
            {
                TempData["Success"] = "Solicitud de amistad enviada exitosamente";
            }

            return RedirectToAction(nameof(Index));
        }
    }