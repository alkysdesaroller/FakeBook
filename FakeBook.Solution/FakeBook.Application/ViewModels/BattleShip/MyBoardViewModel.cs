namespace FakeBook.Application.ViewModels.BattleShip;

public class MyBoardViewModel
{
    public int GameId { get; set; }
    public List<List<MyBoardCellViewModel>> Board { get; set; }
    public bool GameFinished { get; set; }

    public MyBoardViewModel()
    {
        Board = new List<List<MyBoardCellViewModel>>();
        for (int i = 0; i < 12; i++)
        {
            var row = new List<MyBoardCellViewModel>();
            for (int j = 0; j < 12; j++)
            {
                row.Add(new MyBoardCellViewModel 
                { 
                    Row = i, 
                    Column = j, 
                    HasShip = false,
                    IsHit = false
                });
            }
            Board.Add(row);
        }
    }
}