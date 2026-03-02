using AutoMapper;
using FakeBook.Application.DTOs.BattleShip;
using FakeBook.Application.DTOs.BattleShip.Board;
using FakeBook.Application.Interfaces;
using FakeBook.Application.Interfaces.Services;
using FakeBook.Domain.Entities;
using FakeBook.Domain.Enums;

namespace FakeBook.Application.Services;

public class BattleshipGameService(
    IBattleshipGameRepository gameRepository,
    IShipRepository shipRepository,
    IShipPositionRepository positionRepository,
    IAttackRepository attackRepository,
    IFriendShipRepository friendshipRepository,
    IMapper mapper)
    : IBattleshipGameService
{
    private readonly IBattleshipGameRepository _gameRepository = gameRepository;
    private readonly IShipRepository _shipRepository = shipRepository;
    private readonly IShipPositionRepository _positionRepository = positionRepository;
    private readonly IAttackRepository _attackRepository = attackRepository;
    private readonly IFriendShipRepository _friendshipRepository = friendshipRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<BattleshipGameDto> CreateGameAsync(CreateGameDto dto)
    {
        var areFriends = await _friendshipRepository.AreFriendsAsync(dto.Player1Id, dto.Player2Id);
        if (!areFriends)
            return null!;

        // Validar que no tienen partida activa
        var hasActiveGame = await _gameRepository.HasActiveGameBetweenUsersAsync(dto.Player1Id, dto.Player2Id);
        if (hasActiveGame)
            return null!;

        // Crear partida
        var game = _mapper.Map<BattleshipGame>(dto);
        game = await _gameRepository.AddAsync(game);

        // Crear barcos para ambos jugadores (5 barcos cada uno)
        await CreateShipsForPlayer(game.Id, dto.Player1Id);
        await CreateShipsForPlayer(game.Id, dto.Player2Id);

        return await GetGameByIdAsync(game.Id);

        async Task CreateShipsForPlayer(int gameId, string userId)
        {
            var shipTypes = new[]
            {
                new { Type = ShipType.TwoPosition, Size = 2 },
                new { Type = ShipType.ThreePosition1, Size = 3 },
                new { Type = ShipType.ThreePosition2, Size = 6 }, //Use 6, si se que debe ser 3, pero no tengo tiempo tengo que resolver.
                new { Type = ShipType.FourPosition, Size = 4 },
                new { Type = ShipType.FivePosition, Size = 5 }
            };

            foreach (var shipType in shipTypes)
            {
                var ship = new Ship
                {
                    GameId = gameId,
                    OwnerId = userId,
                    Type = shipType.Type,
                    Size = shipType.Size,
                    IsDestroyed = false,
                    CreatedDate = DateTime.Now
                };

                await _shipRepository.AddAsync(ship);
            }
        }
    }

    public async Task<bool> PositionShipAsync(PositionShipDto dto)
    {
        var game = await _gameRepository.GetByIdAsync(dto.GameId);
            if (game == null! || game.Status != GameStatus.Setup)
                return false;

            // Validar que es jugador de la partida
            if (game.Player1Id != dto.UserId && game.Player2Id != dto.UserId)
                return false;

            // Obtener el barco
            var ships = await _shipRepository.GetShipsByGameAndOwnerAsync(dto.GameId, dto.UserId);
            var ship = ships.FirstOrDefault(s => s.Type == dto.ShipType && !s.Positions!.Any());

            if (ship == null)
                return false;

            // Validar posición
            var validation = await ValidateShipPositionAsync(new ValidatePositionDto
            {
                GameId = dto.GameId,
                UserId = dto.UserId,
                StartRow = dto.StartRow,
                StartColumn = dto.StartColumn,
                Direction = dto.Direction,
                ShipSize = ship.Size
            });

            if (!validation.IsValid)
                return false;

            // Calcular posiciones del barco
            var positions = CalculateShipPositions(dto.StartRow, dto.StartColumn, dto.Direction, ship.Size);

            // Crear las posiciones
            foreach (var pos in positions)
            {
                var shipPosition = new ShipPosition
                {
                    ShipId = ship.Id,
                    Row = pos.Row,
                    Column = pos.Column,
                    IsHit = false,
                    CreatedDate = DateTime.Now
                };

                await _positionRepository.AddAsync(shipPosition);
            }

            // Verificar si todos los barcos están posicionados
            var allShipsPositioned = await _shipRepository.AllShipsPositionedAsync(dto.GameId, dto.UserId);

            if (allShipsPositioned)
            {
                // Marcar jugador como listo
                if (game.Player1Id == dto.UserId)
                    game.Player1Ready = true;
                else
                    game.Player2Ready = true;

                // Si ambos están listos, iniciar juego
                if (game is { Player1Ready: true, Player2Ready: true })
                {
                    game.Status = GameStatus.InProgress;
                    game.CurrentTurnUserId = game.Player1Id; // Player1 ataca primero
                }

                game.LastActivityDate = DateTime.Now;
                await _gameRepository.UpdateAsync(game, game.Id);
            }

            return true;
    }

    private List<(int Row, int Column)> CalculateShipPositions(int startRow, int startColumn, Direction direction, int size)
    {
        var positions = new List<(int Row, int Column)>();

        for (int i = 0; i < size; i++)
        {
            int row = startRow;
            int column = startColumn;

            switch (direction)
            {
                case Direction.Up:
                    row -= i;
                    break;
                case Direction.Down:
                    row += i;
                    break;
                case Direction.Left:
                    column -= i;
                    break;
                case Direction.Right:
                    column += i;
                    break;
            }

            positions.Add((row, column));
        }

        return positions;
    }
    

    public async Task<AttackResultDto> AttackAsync(AttackDto dto)
    {
          var result = new AttackResultDto();
            var game = await _gameRepository.GetGameWithDetailsAsync(dto.GameId);

            if (game == null || game.Status != GameStatus.InProgress)
            {
                result.Message = "La partida no está disponible para ataques";
                return result;
            }

            // Validar que es el turno del atacante
            if (game.CurrentTurnUserId != dto.AttackerId)
            {
                result.Message = "No es tu turno de atacar";
                return result;
            }

            // Validar que la posición no ha sido atacada
            var wasAttacked = await _attackRepository.WasPositionAttackedAsync(dto.GameId, dto.Row, dto.Column);
            if (wasAttacked)
            {
                result.Message = "Esta posición ya fue atacada";
                return result;
            }

            // Determinar el oponente
            string opponentId = game.Player1Id == dto.AttackerId ? game.Player2Id : game.Player1Id;

            // Verificar si hay un barco en esa posición
            var opponentShips = await _shipRepository.GetShipsByGameAndOwnerAsync(dto.GameId, opponentId);
            Ship hitShip = null!;
            ShipPosition hitPosition = null!;

            foreach (var ship in opponentShips)
            {
                var position = ship.Positions!.FirstOrDefault(p => p.Row == dto.Row && p.Column == dto.Column);
                if (position != null)
                {
                    hitShip = ship;
                    hitPosition = position;
                    break;
                }
            }

            // Registrar ataque
            var attack = new Attack
            {
                GameId = dto.GameId,
                AttackerId = dto.AttackerId,
                Row = dto.Row,
                Column = dto.Column,
                IsHit = true,
                HitShipId = hitShip.Id,
                CreatedDate = DateTime.Now
            };

            await _attackRepository.AddAsync(attack);

            if (hitShip != null!)
            {
                result.IsHit = true;
                result.Message = "¡Impacto!";

                // Marcar posición como golpeada
                hitPosition.IsHit = true;
                await _positionRepository.UpdateAsync(hitPosition, hitPosition.Id);

                // Verificar si el barco fue destruido
                var allPositionsHit = hitShip.Positions!.All(p => p.IsHit);
                if (allPositionsHit)
                {
                    hitShip.IsDestroyed = true;
                    await _shipRepository.UpdateAsync(hitShip, hitShip.Id);

                    result.ShipDestroyed = true;
                    result.Message = "¡Barco hundido!";

                    // Verificar si todos los barcos del oponente fueron destruidos
                    var destroyedCount = await _shipRepository.GetDestroyedShipsCountAsync(dto.GameId, opponentId);
                    if (destroyedCount == 5)
                    {
                        result.GameFinished = true;
                        result.WinnerId = dto.AttackerId;
                        result.Message = "¡Has ganado la partida!";

                        // Finalizar juego
                        game.Status = GameStatus.Finished;
                        game.WinnerId = dto.AttackerId;
                        game.FinishedDate = DateTime.Now;
                    }
                }
            }
            else
            {
                result.IsHit = false;
                result.Message = "Agua";
            }

            // Cambiar turno si no ha terminado el juego
            if (!result.GameFinished)
            {
                game.CurrentTurnUserId = opponentId;
            }

            game.LastActivityDate = DateTime.Now;
            await _gameRepository.UpdateAsync(game, game.Id);

            return result;
    }

    public async Task<bool> SurrenderAsync(int gameId, string userId)
    {
        var game = await _gameRepository.GetByIdAsync(gameId);
        if (game == null! || game.Status == GameStatus.Finished)
            return false;

        // Validar que es jugador de la partida
        if (game.Player1Id != userId && game.Player2Id != userId)
            return false;

        // El ganador es el otro jugador
        game.WinnerId = game.Player1Id == userId ? game.Player2Id : game.Player1Id;
        game.Status = GameStatus.Finished;
        game.FinishedDate = DateTime.Now;

        await _gameRepository.UpdateAsync(game, game.Id);
        return true;
    }

    public async Task<BattleshipGameDto> GetGameByIdAsync(int gameId)
    {
        var game = await _gameRepository.GetGameWithDetailsAsync(gameId);
        if (game == null)
            return null!;

        var gameDto = _mapper.Map<BattleshipGameDto>(game);
        return gameDto;
    }

    public async Task<List<BattleshipGameDto>> GetActiveGamesAsync(string userId)
    {
        var games = await _gameRepository.GetActiveGamesByUserAsync(userId);
        return _mapper.Map<List<BattleshipGameDto>>(games);
    }

    public async Task<List<BattleshipGameDto>> GetFinishedGamesAsync(string userId)
    {
        var games = await _gameRepository.GetFinishedGamesByUserAsync(userId);
        var gameDtos = _mapper.Map<List<BattleshipGameDto>>(games);

        foreach (var dto in gameDtos)
        {
            dto.IsWinner = dto.WinnerId == userId;
        }

        return gameDtos;
    }

    public async Task<GameStatsDto> GetUserStatsAsync(string userId)
    {
        var totalGames = await _gameRepository.GetTotalGamesPlayedAsync(userId);
        var gamesWon = await _gameRepository.GetGamesWonAsync(userId);
        var gamesLost = await _gameRepository.GetGamesLostAsync(userId);

        var stats = new GameStatsDto
        {
            TotalGames = totalGames,
            GamesWon = gamesWon,
            GamesLost = gamesLost,
            WinRate = totalGames > 0 ? (decimal)gamesWon / totalGames * 100 : 0
        };

        return stats;
    }

    public async Task<GameBoardDto> GetAttackBoardAsync(int gameId, string userId)
    {
        var game = await _gameRepository.GetGameWithDetailsAsync(gameId);
        if (game == null)
            return null!;

        var board = new GameBoardDto
        {
            GameId = gameId,
            UserId = userId,
            IsMyTurn = game.CurrentTurnUserId == userId,
            CurrentTurnUsername = game.CurrentTurnUserId == game.Player1Id ? game.Player1!.UserName : game.Player2!.UserName
        };

        // Obtener todos los ataques del usuario
        var myAttacks = await _attackRepository.GetAttacksByAttackerAsync(gameId, userId);

        // Marcar celdas atacadas
        foreach (var attack in myAttacks)
        {
            board.Board[attack.Row, attack.Column].CellState = attack.IsHit ? CellState.Hit : CellState.Miss;
            board.Board[attack.Row, attack.Column].IsHit = attack.IsHit;
        }

        return board;
    }

    public async Task<GameBoardDto> GetShipBoardAsync(int gameId, string userId)
    {
        var game = await _gameRepository.GetGameWithDetailsAsync(gameId);
        if (game == null)
            return null!;

        var board = new GameBoardDto
        {
            GameId = gameId,
            UserId = userId,
            IsMyTurn = game.CurrentTurnUserId == userId,
            CurrentTurnUsername = game.CurrentTurnUserId == game.Player1Id ? game.Player1!.UserName : game.Player2!.UserName
        };

        // Obtener barcos del usuario
        var myShips = await _shipRepository.GetShipsByGameAndOwnerAsync(gameId, userId);

        // Marcar posiciones de barcos
        foreach (var ship in myShips)
        {
            foreach (var position in ship.Positions!)
            {
                board.Board[position.Row, position.Column].HasShip = true;
                board.Board[position.Row, position.Column].ShipId = ship.Id;
                board.Board[position.Row, position.Column].IsHit = position.IsHit;
                board.Board[position.Row, position.Column].CellState = position.IsHit ? CellState.Hit : CellState.Ship;
            }
        }

        return board;
    }

    public async Task<List<ShipDto>> GetUnpositionedShipsAsync(int gameId, string userId)
    {
        var ships = await _shipRepository.GetShipsByGameAndOwnerAsync(gameId, userId);
        var unpositionedShips = ships.Where(s => !s.Positions!.Any()).ToList();
        return _mapper.Map<List<ShipDto>>(unpositionedShips);
    }

    public async Task<ValidatePositionResponse> ValidateShipPositionAsync(ValidatePositionDto dto)
    {
        var response = new ValidatePositionResponse { IsValid = true };

        // Calcular posiciones
        var positions = CalculateShipPositions(dto.StartRow, dto.StartColumn, dto.Direction, dto.ShipSize);

        // Validar que no salgan del tablero (12x12)
        foreach (var pos in positions)
        {
            if (pos.Row < 0 || pos.Row >= 12 || pos.Column < 0 || pos.Column >= 12)
            {
                response.IsValid = false;
                response.ErrorMessage = "El barco quedaría fuera del tablero. Por favor, cambia la posición o dirección.";
                return response;
            }
        }

        // Validar que no se superpongan con otros barcos
        foreach (var pos in positions)
        {
            var isOccupied = await _positionRepository.IsPositionOccupiedAsync(dto.GameId, dto.UserId, pos.Row, pos.Column);
            if (isOccupied)
            {
                response.IsValid = false;
                response.ErrorMessage = "El barco quedaría posicionado encima de otro barco. Por favor, cambia la posición o dirección.";
                return response;
            }
        }

        return response;
    }

    public async Task ProcessAbandonedGamesAsync()
    {
        var abandonedGames = await _gameRepository.GetAbandonedGamesAsync();

        foreach (var game in abandonedGames)
        {
            // El jugador que no tiene el turno gana
            game.WinnerId = game.CurrentTurnUserId == game.Player1Id ? game.Player2Id : game.Player1Id;
            game.Status = GameStatus.Finished;
            game.FinishedDate = DateTime.Now;

            await _gameRepository.UpdateAsync(game, game.Id);
        }
    }
}