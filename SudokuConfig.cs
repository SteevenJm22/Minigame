// ============================================================
// CONSEJO PRO — ScriptableObject de configuración
// SudokuConfig.cs
// Crea un asset: Assets > Create > Sudoku > Config
// ============================================================
using UnityEngine;

[CreateAssetMenu(fileName = "SudokuConfig", menuName = "Sudoku/Config")]
public class SudokuConfig : ScriptableObject
{
    [Header("Dificultad")]
    public int cluesEasy   = 30;
    public int cluesMedium = 24;
    public int cluesHard   = 17;

    [Header("Colores")]
    public Color colorFixed  = new Color(0.12f, 0.34f, 0.85f);
    public Color colorPlayer = Color.black;
    public Color colorError  = new Color(0.90f, 0.15f, 0.15f);
    public Color colorSelected = new Color(0.85f, 0.93f, 1.00f);

    [Header("Animaciones")]
    public float cellHighlightDuration = 0.15f;
}
