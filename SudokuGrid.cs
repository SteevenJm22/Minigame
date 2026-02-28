// ============================================================
// DÍA 1 - ESTRUCTURA DE DATOS
// SudokuGrid.cs — Núcleo del tablero 9x9
// ============================================================
using UnityEngine;

public class SudokuGrid
{
    public const int SIZE = 9;
    public const int BOX_SIZE = 3;

    // Tablero completo (solución generada)
    private int[,] _solution = new int[SIZE, SIZE];

    // Tablero visible al jugador (0 = celda vacía)
    private int[,] _puzzle = new int[SIZE, SIZE];

    // Máscara de celdas fijas (true = no editable por el usuario)
    private bool[,] _fixed = new bool[SIZE, SIZE];

    // ── Accesores ──────────────────────────────────────────
    public int GetSolution(int row, int col) => _solution[row, col];
    public int GetCell(int row, int col)     => _puzzle[row, col];
    public bool IsFixed(int row, int col)    => _fixed[row, col];

    public void SetCell(int row, int col, int value)
    {
        if (!_fixed[row, col])
            _puzzle[row, col] = value;
    }

    // Copia la solución al puzzle y define qué celdas son fijas
    public void LoadPuzzle(int[,] puzzle, int[,] solution)
    {
        for (int r = 0; r < SIZE; r++)
            for (int c = 0; c < SIZE; c++)
            {
                _solution[r, c] = solution[r, c];
                _puzzle[r, c]   = puzzle[r, c];
                _fixed[r, c]    = puzzle[r, c] != 0;
            }
    }

    // Verificar si el tablero está completamente resuelto
    public bool IsSolved()
    {
        for (int r = 0; r < SIZE; r++)
            for (int c = 0; c < SIZE; c++)
                if (_puzzle[r, c] != _solution[r, c])
                    return false;
        return true;
    }

    public void Clear()
    {
        System.Array.Clear(_solution, 0, _solution.Length);
        System.Array.Clear(_puzzle,   0, _puzzle.Length);
        System.Array.Clear(_fixed,    0, _fixed.Length);
    }
}
