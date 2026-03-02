using FakeBook.Domain.Enums;

namespace FakeBook.Application.DTOs.BattleShip.Board;

public class GameBoardDto
{
    public int GameId { get; set; }
    public string UserId { get; set; }
    public BoardCellDto[,] Board { get; set; }
    public bool IsMyTurn { get; set; }
    public string? CurrentTurnUsername { get; set; }

    public GameBoardDto()
    {
        Board = new BoardCellDto[12, 12];
            
        // Inicializar tablero
        for (int i = 0; i < 12; i++)
        {
            for (int j = 0; j < 12; j++)
            {
                Board[i, j] = new BoardCellDto 
                { 
                    Row = i, 
                    Column = j,
                    CellState = CellState.Empty
                };
            }
        }
    }
}




