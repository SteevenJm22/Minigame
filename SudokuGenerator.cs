// ============================================================
// DÍA 3 - ALGORITMO DE LLENADO  (Backtracking)
// DÍA 4 - GENERADOR DE PUZZLES
// SudokuGenerator.cs
// ============================================================
using System.Collections.Generic;
using UnityEngine;

public static class SudokuGenerator
{
    private const int SIZE = SudokuGrid.SIZE;

    // ── Niveles de dificultad ───────────────────────────────
    public enum Difficulty { Easy = 30, Medium = 24, Hard = 17 }

    // ── DÍA 3: Backtracking ────────────────────────────────

    /// <summary>
    /// Llena el tablero con una solución válida usando Backtracking recursivo.
    /// Retorna true si encontró solución.
    /// </summary>
    public static bool Solve(int[,] board)
    {
        for (int row = 0; row < SIZE; row++)
        {
            for (int col = 0; col < SIZE; col++)
            {
                if (board[row, col] != 0) continue; // Celda ya ocupada

                // Intentar cada número en orden aleatorio (para variedad)
                List<int> numbers = ShuffledNumbers();

                foreach (int num in numbers)
                {
                    if (SudokuValidator.IsValid(board, row, col, num))
                    {
                        board[row, col] = num;         // Colocar número

                        if (Solve(board))              // Continuar
                            return true;

                        board[row, col] = 0;           // Deshacer (backtrack)
                    }
                }

                return false; // Ningún número funcionó → retroceder
            }
        }
        return true; // Todas las celdas llenas ✓
    }

    // ── DÍA 4: Generador de Puzzles ────────────────────────

    /// <summary>
    /// Genera un puzzle nuevo.
    /// Devuelve (puzzle, solution) donde puzzle tiene celdas vacías (0).
    /// </summary>
    public static (int[,] puzzle, int[,] solution) GeneratePuzzle(Difficulty difficulty)
    {
        // 1. Crear tablero vacío y llenarlo con Backtracking
        int[,] solution = new int[SIZE, SIZE];
        Solve(solution);

        // 2. Copiar la solución al puzzle
        int[,] puzzle = (int[,])solution.Clone();

        // 3. Borrar celdas para alcanzar el número de pistas deseado
        int clues = (int)difficulty;
        int cellsToRemove = (SIZE * SIZE) - clues;

        List<(int, int)> cells = AllCellsShuffled();

        int removed = 0;
        foreach (var (r, c) in cells)
        {
            if (removed >= cellsToRemove) break;
            puzzle[r, c] = 0;
            removed++;
        }

        return (puzzle, solution);
    }

    // ── Helpers ────────────────────────────────────────────

    private static List<int> ShuffledNumbers()
    {
        List<int> nums = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        for (int i = nums.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (nums[i], nums[j]) = (nums[j], nums[i]);
        }
        return nums;
    }

    private static List<(int, int)> AllCellsShuffled()
    {
        List<(int, int)> cells = new List<(int, int)>();
        for (int r = 0; r < SIZE; r++)
            for (int c = 0; c < SIZE; c++)
                cells.Add((r, c));

        // Fisher-Yates shuffle
        for (int i = cells.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (cells[i], cells[j]) = (cells[j], cells[i]);
        }
        return cells;
    }
}
