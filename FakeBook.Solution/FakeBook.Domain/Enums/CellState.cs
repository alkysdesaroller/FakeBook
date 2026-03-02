namespace FakeBook.Domain.Enums;

public enum CellState
{
    Empty = 0,          // Celda vacía sin atacar
    Ship = 1,           // Tiene un barco (solo visible en mi tablero)
    Hit = 2,            // Ataque acertado (rojo)
    Miss = 3,           // Ataque fallido (verde)
    Occupied = 4        // Ocupada (durante posicionamiento)
}