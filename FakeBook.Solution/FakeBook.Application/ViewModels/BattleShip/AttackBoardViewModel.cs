using FakeBook.Domain.Enums;

namespace FakeBook.Application.ViewModels.BattleShip;

public class AttackBoardViewModel
{
    public int GameId { get; set; }
    public string OpponentUsername { get; set; }
    public bool IsMyTurn { get; set; }
    public string CurrentTurnUsername { get; set; }
    public List<List<AttackCellViewModel>> Board { get; set; }

    public AttackBoardViewModel()
    {
        Board = new List<List<AttackCellViewModel>>();
        for (int i = 0; i < 12; i++)
        {
            var row = new List<AttackCellViewModel>();
            for (int j = 0; j < 12; j++)
            {
                row.Add(new AttackCellViewModel 
                { 
                    Row = i, 
                    Column = j, 
                    State = CellState.Empty 
                });
            }
            Board.Add(row);
        }
    }
}