using System.ComponentModel.DataAnnotations;
using FakeBook.Domain.Enums;

namespace FakeBook.Application.ViewModels.BattleShip;

public class SelectDirectionViewModel
{
    public int GameId { get; set; }
    public int ShipId { get; set; }
    public ShipType ShipType { get; set; } 
    public string ShipTypeText { get; set; } = string.Empty;
    public int ShipSize { get; set; }
    public int StartRow { get; set; }
    public int StartColumn { get; set; }

    [Required(ErrorMessage = "Debe seleccionar una dirección")]
    public Direction? Direction { get; set; }

    public string ErrorMessage { get; set; } = string.Empty;
}