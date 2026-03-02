using System.Security.Claims;
using AutoMapper;
using FakeBook.Application.DTOs.BattleShip;
using FakeBook.Application.Interfaces.Services;
using FakeBook.Application.ViewModels.BattleShip;
using FakeBook.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FakeBook_.Controllers;

 [Authorize]
    public class BattleshipController(
        IBattleshipGameService gameService,
        IUserService userService,
        IMapper mapper)
        : Controller
    {
        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }

        #region INDEX - Listado de Partidas

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();

            // Obtener partidas activas
            var activeGamesDto = await gameService.GetActiveGamesAsync(userId);
            var activeGames = new List<GameListViewModel>();

            foreach (var game in activeGamesDto)
            {
                var vm = new GameListViewModel
                {
                    Id = game.Id,
                    OpponentId = game.Player1Id == userId ? game.Player2Id : game.Player1Id,
                    OpponentUsername = game.Player1Id == userId ? game.Player2Username : game.Player1Username,
                    OpponentFullName = game.Player1Id == userId ? game.Player2FullName : game.Player1FullName,
                    CreatedDate = game.CreatedDate,
                    GameDuration = game.GameDuration,
                    Status = game.Status,
                    StatusText = game.StatusText,
                    IsMyTurn = game.CurrentTurnUserId == userId
                };
                activeGames.Add(vm);
            }

            // Obtener partidas finalizadas
            var finishedGamesDto = await gameService.GetFinishedGamesAsync(userId);
            var finishedGames = new List<GameListViewModel>();

            foreach (var game in finishedGamesDto)
            {
                var vm = new GameListViewModel
                {
                    Id = game.Id,
                    OpponentId = game.Player1Id == userId ? game.Player2Id : game.Player1Id,
                    OpponentUsername = game.Player1Id == userId ? game.Player2Username : game.Player1Username,
                    OpponentFullName = game.Player1Id == userId ? game.Player2FullName : game.Player1FullName,
                    CreatedDate = game.CreatedDate,
                    GameDuration = game.GameDuration,
                    Status = game.Status,
                    StatusText = game.StatusText,
                    WinnerId = game.WinnerId,
                    IsWinner = game.WinnerId == userId
                };
                finishedGames.Add(vm);
            }

            // Obtener estadísticas
            var statsDto = await gameService.GetUserStatsAsync(userId);
            var stats = mapper.Map<GameStatsViewModel>(statsDto);

            var viewModel = new GamePageViewModel
            {
                ActiveGames = activeGames,
                FinishedGames = finishedGames,
                Stats = stats
            };

            return View(viewModel);
        }

        #endregion

        #region CREAR PARTIDA

        [HttpGet]
        public async Task<IActionResult> SelectOpponent(string search = "")
        {
            var userId = GetCurrentUserId();
            var availableUsers = await userService.GetAvailableUsersForBattleshipAsync(userId);

            var users = mapper.Map<List<SelectOpponentViewModel>>(availableUsers);

            // Filtrar por búsqueda
            if (!string.IsNullOrWhiteSpace(search))
            {
                users = users.Where(u => u.Username.Contains(search, StringComparison.OrdinalIgnoreCase))
                            .ToList();
            }

            ViewBag.Search = search;
            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> CreateGame(string opponentId)
        {
            if (string.IsNullOrEmpty(opponentId))
            {
                TempData["Error"] = "Debe seleccionar un oponente";
                return RedirectToAction(nameof(SelectOpponent));
            }

            var userId = GetCurrentUserId();

            var dto = new CreateGameDto
            {
                Player1Id = userId,
                Player2Id = opponentId
            };

            var game = await gameService.CreateGameAsync(dto);

            if (game == null!)
            {
                TempData["Error"] = "No se pudo crear la partida";
                return RedirectToAction(nameof(SelectOpponent));
            }

            TempData["Success"] = "Partida creada exitosamente";
            return RedirectToAction(nameof(ShipSelection), new { gameId = game.Id });
        }

        #endregion

        #region POSICIONAR BARCOS

        [HttpGet]
        public async Task<IActionResult> ShipSelection(int gameId)
        {
            var userId = GetCurrentUserId();
            var game = await gameService.GetGameByIdAsync(gameId);

            if (game == null!)
            {
                return RedirectToAction(nameof(Index));
            }

            // Verificar que es jugador de la partida
            if (game.Player1Id != userId && game.Player2Id != userId)
            {
                return RedirectToAction(nameof(Index));
            }

            // Obtener barcos no posicionados
            var shipsDto = await gameService.GetUnpositionedShipsAsync(gameId, userId);
            
            // Si no hay barcos sin posicionar, redirigir
            if (!shipsDto.Any())
            {
                // Verificar si el otro jugador también terminó
                bool player1Ready = game.Player1Id == userId ? game.Player1Ready : game.Player2Ready;
                bool player2Ready = game.Player1Id == userId ? game.Player2Ready : game.Player1Ready;

                if (player1Ready && player2Ready)
                {
                    // Ambos listos, ir a atacar
                    return RedirectToAction(nameof(AttackBoard), new { gameId });
                }
                else
                {
                    // Esperando al otro jugador
                    return RedirectToAction(nameof(WaitingOpponent), new { gameId });
                }
            }

            var ships = shipsDto.Select(s => new ShipViewModel
            {
                Id = s.Id,
                Type = s.Type,
                TypeText = s.TypeText,
                Size = s.Size,
                IsPositioned = s.IsPositioned
            }).ToList();

            var viewModel = new ShipSelectionViewModel
            {
                GameId = gameId,
                AvailableShips = ships
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> PlaceShip(int gameId, int shipId)
        {
            var userId = GetCurrentUserId();
            
            // Obtener barco
            var ships = await gameService.GetUnpositionedShipsAsync(gameId, userId);
            var ship = ships.FirstOrDefault(s => s.Id == shipId);

            if (ship == null)
            {
                return RedirectToAction(nameof(ShipSelection), new { gameId });
            }

            // Obtener tablero con posiciones ocupadas
            var boardDto = await gameService.GetShipBoardAsync(gameId, userId);

            var viewModel = new PlaceShipViewModel
            {
                GameId = gameId,
                ShipId = shipId,
                ShipType = ship.Type,
                ShipTypeText = ship.TypeText,
                ShipSize = ship.Size
            };

            // Marcar celdas ocupadas
            for (int i = 0; i < 12; i++)
            {
                for (int j = 0; j < 12; j++)
                {
                    viewModel.Board[i][j].IsOccupied = boardDto.Board[i, j].HasShip;
                }
            }

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult SelectCell(int gameId, int shipId, int row, int column)
        {
            return RedirectToAction(nameof(SelectDirection), new { gameId, shipId, row, column });
        }

        [HttpGet]
        public async Task<IActionResult> SelectDirection(int gameId, int shipId, int row, int column)
        {
            var userId = GetCurrentUserId();
            
            var ships = await gameService.GetUnpositionedShipsAsync(gameId, userId);
            var ship = ships.FirstOrDefault(s => s.Id == shipId);

            if (ship == null)
            {
                return RedirectToAction(nameof(ShipSelection), new { gameId });
            }

            var viewModel = new SelectDirectionViewModel
            {
                GameId = gameId,
                ShipId = shipId,
                ShipType = ship.Type,
                ShipTypeText = ship.TypeText,
                ShipSize = ship.Size,
                StartRow = row,
                StartColumn = column
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmPosition(SelectDirectionViewModel vm)
        {
            if (!ModelState.IsValid || !vm.Direction.HasValue)
            {
                vm.ErrorMessage = "Debe seleccionar una dirección";
                return View("SelectDirection", vm);
            }

            var userId = GetCurrentUserId();

            // Validar posición
            var validationDto = new ValidatePositionDto
            {
                GameId = vm.GameId,
                UserId = userId,
                StartRow = vm.StartRow,
                StartColumn = vm.StartColumn,
                Direction = vm.Direction.Value,
                ShipSize = vm.ShipSize
            };

            var validation = await gameService.ValidateShipPositionAsync(validationDto);

            if (!validation.IsValid)
            {
                vm.ErrorMessage = validation.ErrorMessage;
                return View("SelectDirection", vm);
            }

            // Posicionar barco
            var positionDto = new PositionShipDto
            {
                GameId = vm.GameId,
                UserId = userId,
                ShipType = vm.ShipType,
                StartRow = vm.StartRow,
                StartColumn = vm.StartColumn,
                Direction = vm.Direction.Value
            };

            await gameService.PositionShipAsync(positionDto);

            return RedirectToAction(nameof(ShipSelection), new { gameId = vm.GameId });
        }

        [HttpGet]
        public async Task<IActionResult> WaitingOpponent(int gameId)
        {
            var userId = GetCurrentUserId();
            var game = await gameService.GetGameByIdAsync(gameId);

            if (game == null!)
            {
                return RedirectToAction(nameof(Index));
            }

            // Verificar si el otro jugador ya terminó
            bool bothReady = game.Player1Ready && game.Player2Ready;

            if (bothReady)
            {
                return RedirectToAction(nameof(AttackBoard), new { gameId });
            }

            var boardDto = await gameService.GetShipBoardAsync(gameId, userId);

            var viewModel = new MyBoardViewModel
            {
                GameId = gameId,
                GameFinished = false
            };

            // Cargar posiciones de barcos
            for (int i = 0; i < 12; i++)
            {
                for (int j = 0; j < 12; j++)
                {
                    viewModel.Board[i][j].HasShip = boardDto.Board[i, j].HasShip;
                    viewModel.Board[i][j].IsHit = boardDto.Board[i, j].IsHit;
                }
            }

            return View(viewModel);
        }

        #endregion

        #region FASE DE ATAQUE

        [HttpGet]
        public async Task<IActionResult> AttackBoard(int gameId)
        {
            var userId = GetCurrentUserId();
            var game = await gameService.GetGameByIdAsync(gameId);

            if (game == null! || game.Status != GameStatus.InProgress)
            {
                return RedirectToAction(nameof(Index));
            }

            var boardDto = await gameService.GetAttackBoardAsync(gameId, userId);

            var viewModel = new AttackBoardViewModel
            {
                GameId = gameId,
                OpponentUsername = game.Player1Id == userId ? game.Player2Username : game.Player1Username,
                IsMyTurn = boardDto.IsMyTurn,
                CurrentTurnUsername = boardDto.CurrentTurnUsername!
            };

            // Cargar ataques realizados
            for (int i = 0; i < 12; i++)
            {
                for (int j = 0; j < 12; j++)
                {
                    var cell = boardDto.Board[i, j];
                    
                    if (cell.CellState == CellState.Hit)
                    {
                        viewModel.Board[i][j].State = CellState.Hit;
                    }
                    else if (cell.CellState == CellState.Miss)
                    {
                        viewModel.Board[i][j].State = CellState.Miss;
                    }
                }
            }

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Attack(int gameId, int row, int column)
        {
            var userId = GetCurrentUserId();

            var attackDto = new AttackDto
            {
                GameId = gameId,
                AttackerId = userId,
                Row = row,
                Column = column
            };

            var result = await gameService.AttackAsync(attackDto);

            if (result.GameFinished)
            {
                TempData["GameResult"] = result.Message;
                return RedirectToAction(nameof(GameResult), new { gameId });
            }

            TempData["AttackResult"] = result.Message;
            return RedirectToAction(nameof(AttackBoard), new { gameId });
        }

        [HttpGet]
        public async Task<IActionResult> MyBoard(int gameId)
        {
            var userId = GetCurrentUserId();
            var boardDto = await gameService.GetShipBoardAsync(gameId, userId);

            var viewModel = new MyBoardViewModel
            {
                GameId = gameId,
                GameFinished = false
            };

            for (int i = 0; i < 12; i++)
            {
                for (int j = 0; j < 12; j++)
                {
                    viewModel.Board[i][j].HasShip = boardDto.Board[i, j].HasShip;
                    viewModel.Board[i][j].IsHit = boardDto.Board[i, j].IsHit;
                }
            }

            return View(viewModel);
        }

        #endregion

        #region RENDIRSE Y FINALIZAR

        [HttpGet]
        public IActionResult Surrender(int gameId)
        {
            ViewBag.GameId = gameId;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmSurrender(int gameId)
        {
            var userId = GetCurrentUserId();
            await gameService.SurrenderAsync(gameId, userId);

            TempData["Info"] = "Te has rendido. El oponente ganó la partida.";
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region RESULTADOS

        [HttpGet]
        public async Task<IActionResult> GameResult(int gameId)
        {
            var userId = GetCurrentUserId();
            var game = await gameService.GetGameByIdAsync(gameId);

            if (game == null! || game.Status != GameStatus.Finished)
            {
                return RedirectToAction(nameof(Index));
            }

            // Obtener tablero de ataque propio
            var myAttackBoardDto = await gameService.GetAttackBoardAsync(gameId, userId);
            var myAttackBoard = new AttackBoardViewModel
            {
                GameId = gameId,
                OpponentUsername = game.Player1Id == userId ? game.Player2Username : game.Player1Username
            };

            for (int i = 0; i < 12; i++)
            {
                for (int j = 0; j < 12; j++)
                {
                    var cell = myAttackBoardDto.Board[i, j];
                    if (cell.CellState == CellState.Hit)
                        myAttackBoard.Board[i][j].State = CellState.Hit;
                    else if (cell.CellState == CellState.Miss)
                        myAttackBoard.Board[i][j].State = CellState.Miss;
                }
            }

            // Obtener tablero de barcos propio
            var myShipBoardDto = await gameService.GetShipBoardAsync(gameId, userId);
            var myShipBoard = new MyBoardViewModel { GameId = gameId, GameFinished = true };

            for (int i = 0; i < 12; i++)
            {
                for (int j = 0; j < 12; j++)
                {
                    myShipBoard.Board[i][j].HasShip = myShipBoardDto.Board[i, j].HasShip;
                    myShipBoard.Board[i][j].IsHit = myShipBoardDto.Board[i, j].IsHit;
                }
            }

            var viewModel = new GameResultViewModel
            {
                GameId = gameId,
                Player1Username = game.Player1Username,
                Player2Username = game.Player2Username,
                WinnerUsername = game.WinnerUsername,
                DidIWin = game.WinnerId == userId,
                CreatedDate = game.CreatedDate,
                FinishedDate = game.FinishedDate!.Value,
                GameDuration = game.GameDuration,
                MyAttackBoard = myAttackBoard,
                MyShipBoard = myShipBoard
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> OpponentAttackBoard(int gameId)
        {
            var userId = GetCurrentUserId();
            var game = await gameService.GetGameByIdAsync(gameId);

            if (game == null! || game.Status != GameStatus.Finished)
            {
                return RedirectToAction(nameof(Index));
            }

            // Obtener ID del oponente
            string opponentId = game.Player1Id == userId ? game.Player2Id : game.Player1Id;

            // Obtener tablero de ataque del oponente
            var opponentAttackBoardDto = await gameService.GetAttackBoardAsync(gameId, opponentId);
            var opponentAttackBoard = new AttackBoardViewModel
            {
                GameId = gameId,
                OpponentUsername = game.Player1Id == opponentId ? game.Player2Username : game.Player1Username
            };

            for (int i = 0; i < 12; i++)
            {
                for (int j = 0; j < 12; j++)
                {
                    var cell = opponentAttackBoardDto.Board[i, j];
                    if (cell.CellState == CellState.Hit)
                        opponentAttackBoard.Board[i][j].State = CellState.Hit;
                    else if (cell.CellState == CellState.Miss)
                        opponentAttackBoard.Board[i][j].State = CellState.Miss;
                }
            }

            return View(opponentAttackBoard);
        }

        #endregion
    }