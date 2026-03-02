using FakeBook.Application.DTOs.BattleShip;
using FakeBook.Application.DTOs.BattleShip.Board;

namespace FakeBook.Application.Interfaces.Services;

public interface IBattleshipGameService
{
    Task<BattleshipGameDto> CreateGameAsync(CreateGameDto dto);
    Task<bool> PositionShipAsync(PositionShipDto dto);
    Task<AttackResultDto> AttackAsync(AttackDto dto);
    Task<bool> SurrenderAsync(int gameId, string userId);
    Task<BattleshipGameDto> GetGameByIdAsync(int gameId);
    Task<List<BattleshipGameDto>> GetActiveGamesAsync(string userId);
    Task<List<BattleshipGameDto>> GetFinishedGamesAsync(string userId);
    Task<GameStatsDto> GetUserStatsAsync(string userId);
    Task<GameBoardDto> GetAttackBoardAsync(int gameId, string userId);
    Task<GameBoardDto> GetShipBoardAsync(int gameId, string userId);
    Task<List<ShipDto>> GetUnpositionedShipsAsync(int gameId, string userId);
    Task<ValidatePositionResponse> ValidateShipPositionAsync(ValidatePositionDto dto);
    Task ProcessAbandonedGamesAsync();
}