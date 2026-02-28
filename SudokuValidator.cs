// ============================================================
// DÍA 2 - LÓGICA DE VALIDACIÓN
// SudokuValidator.cs — Reglas del juego
// ============================================================
using UnityEngine;

public static class SudokuValidator
{
    private const int SIZE     = SudokuGrid.SIZE;
    private const int BOX_SIZE = SudokuGrid.BOX_SIZE;

    /// <summary>
    /// Devuelve true si 'value' puede colocarse en (row, col) del tablero dado.
    /// Verifica fila, columna y cuadrante 3x3.
    /// </summary>
    public static bool IsValid(int[,] board, int row, int col, int value)
    {
        if (value < 1 || value > 9) return false;

        // Verificar fila
        for (int c = 0; c < SIZE; c++)
            if (board[row, c] == value) return false;

        // Verificar columna
        for (int r = 0; r < SIZE; r++)
            if (board[r, col] == value) return false;

        // Verificar cuadrante 3x3
        int startRow = (row / BOX_SIZE) * BOX_SIZE;
        int startCol = (col / BOX_SIZE) * BOX_SIZE;

        for (int r = startRow; r < startRow + BOX_SIZE; r++)
            for (int c = startCol; c < startCol + BOX_SIZE; c++)
                if (board[r, c] == value) return false;

        return true;
    }

    /// <summary>
    /// Verifica si el valor que el usuario ingresó coincide con la solución.
    /// </summary>
    public static bool MatchesSolution(SudokuGrid grid, int row, int col)
    {
        return grid.GetCell(row, col) == grid.GetSolution(row, col);
    }
}
