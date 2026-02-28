// ============================================================
// DÍA 5 - INTERFAZ DE USUARIO  (Panel numérico + Selección)
// DÍA 6 - SISTEMA DE MARCADO DE COLORES
// DÍA 7 - VICTORIA + REINICIO
// SudokuUIManager.cs  — Conecta la lógica con Unity
// ============================================================
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SudokuUIManager : MonoBehaviour
{
    // ── Inspector References ───────────────────────────────
    [Header("Grid")]
    [SerializeField] private Transform      gridParent;    // GameObject con Grid Layout Group
    [SerializeField] private GameObject     cellPrefab;    // Prefab: Button + TextMeshPro

    [Header("Number Panel")]
    [SerializeField] private Button[]       numberButtons; // Botones del 1-9

    [Header("Controls")]
    [SerializeField] private Button         newGameButton;
    [SerializeField] private Button         eraseButton;

    [Header("Difficulty")]
    [SerializeField] private TMP_Dropdown   difficultyDropdown;

    [Header("Win Panel")]
    [SerializeField] private GameObject     winPanel;

    // ── Colores DÍA 6 ──────────────────────────────────────
    private static readonly Color COLOR_FIXED    = new Color(0.12f, 0.34f, 0.85f); // Azul
    private static readonly Color COLOR_PLAYER   = new Color(0.10f, 0.10f, 0.10f); // Negro
    private static readonly Color COLOR_ERROR    = new Color(0.90f, 0.15f, 0.15f); // Rojo
    private static readonly Color COLOR_SELECTED = new Color(0.85f, 0.93f, 1.00f); // Fondo celda seleccionada
    private static readonly Color COLOR_NORMAL   = Color.white;

    // ── Estado ─────────────────────────────────────────────
    private SudokuGrid  _grid      = new SudokuGrid();
    private GameObject[,] _cells  = new GameObject[SudokuGrid.SIZE, SudokuGrid.SIZE];
    private int         _selectedRow = -1;
    private int         _selectedCol = -1;
    private int         _selectedNumber = 0;

    // ── Unity Lifecycle ────────────────────────────────────
    private void Awake()
    {
        newGameButton.onClick.AddListener(StartNewGame);
        eraseButton.onClick.AddListener(EraseSelectedCell);

        for (int i = 0; i < numberButtons.Length; i++)
        {
            int num = i + 1; // Captura local para el closure
            numberButtons[i].onClick.AddListener(() => SelectNumber(num));
        }

        BuildGridUI();
        StartNewGame();
    }

    // ── DÍA 1: Construir UI ────────────────────────────────
    private void BuildGridUI()
    {
        for (int r = 0; r < SudokuGrid.SIZE; r++)
        {
            for (int c = 0; c < SudokuGrid.SIZE; c++)
            {
                GameObject cell = Instantiate(cellPrefab, gridParent);
                cell.name = $"Cell_{r}_{c}";

                // Captura de variables para el listener
                int row = r, col = c;
                cell.GetComponent<Button>().onClick.AddListener(() => OnCellClicked(row, col));

                _cells[r, c] = cell;
            }
        }
    }

    // ── DÍA 7: Nuevo Juego ─────────────────────────────────
    private void StartNewGame()
    {
        winPanel?.SetActive(false);

        var difficulty = (SudokuGenerator.Difficulty)difficultyDropdown.value switch
        {
            0 => SudokuGenerator.Difficulty.Easy,
            1 => SudokuGenerator.Difficulty.Medium,
            2 => SudokuGenerator.Difficulty.Hard,
            _ => SudokuGenerator.Difficulty.Easy
        };

        var (puzzle, solution) = SudokuGenerator.GeneratePuzzle(difficulty);
        _grid.LoadPuzzle(puzzle, solution);

        _selectedRow = -1;
        _selectedCol = -1;

        RefreshAllCells();
    }

    // ── DÍA 5: Selección de celda ──────────────────────────
    private void OnCellClicked(int row, int col)
    {
        _selectedRow = row;
        _selectedCol = col;
        RefreshAllCells(); // Actualizar fondo de selección

        // Si ya hay un número seleccionado, colocarlo de inmediato
        if (_selectedNumber > 0)
            PlaceNumber(_selectedNumber);
    }

    private void SelectNumber(int num)
    {
        _selectedNumber = num;

        if (_selectedRow >= 0 && _selectedCol >= 0)
            PlaceNumber(num);
    }

    private void EraseSelectedCell()
    {
        if (_selectedRow < 0 || _selectedRow >= SudokuGrid.SIZE) return;
        if (_grid.IsFixed(_selectedRow, _selectedCol)) return;

        _grid.SetCell(_selectedRow, _selectedCol, 0);
        RefreshCell(_selectedRow, _selectedCol);
    }

    // ── Colocar número + validación en tiempo real ─────────
    private void PlaceNumber(int num)
    {
        if (_selectedRow < 0) return;
        if (_grid.IsFixed(_selectedRow, _selectedCol)) return;

        _grid.SetCell(_selectedRow, _selectedCol, num);
        RefreshCell(_selectedRow, _selectedCol);  // DÍA 6: actualizar color

        // DÍA 7: verificar victoria
        if (_grid.IsSolved())
            ShowWinScreen();
    }

    // ── DÍA 6: Sistema de colores ──────────────────────────
    private void RefreshCell(int row, int col)
    {
        GameObject cell    = _cells[row, col];
        var text           = cell.GetComponentInChildren<TextMeshProUGUI>();
        var image          = cell.GetComponent<Image>();
        int value          = _grid.GetCell(row, col);

        // Fondo: resaltar celda seleccionada
        bool isSelected = (row == _selectedRow && col == _selectedCol);
        image.color = isSelected ? COLOR_SELECTED : COLOR_NORMAL;

        if (value == 0)
        {
            text.text = "";
            return;
        }

        text.text = value.ToString();

        if (_grid.IsFixed(row, col))
        {
            text.color = COLOR_FIXED;   // Azul — números del puzzle original
        }
        else
        {
            bool correct = SudokuValidator.MatchesSolution(_grid, row, col);
            text.color = correct ? COLOR_PLAYER : COLOR_ERROR; // Negro o Rojo
        }
    }

    private void RefreshAllCells()
    {
        for (int r = 0; r < SudokuGrid.SIZE; r++)
            for (int c = 0; c < SudokuGrid.SIZE; c++)
                RefreshCell(r, c);
    }

    // ── DÍA 7: Victoria ────────────────────────────────────
    private void ShowWinScreen()
    {
        Debug.Log("🎉 ¡Puzzle resuelto!");
        winPanel?.SetActive(true);
    }
}
