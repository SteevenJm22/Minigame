# 🎮 Sudoku Unity — Semana 1: Guía de Setup

## 📁 Estructura de Archivos

```
Scripts/
├── Core/
│   ├── SudokuGrid.cs         ← DÍA 1: Estructura de datos (matriz 9x9)
│   ├── SudokuValidator.cs    ← DÍA 2: Validación de fila/columna/cuadrante
│   └── SudokuGenerator.cs   ← DÍA 3+4: Backtracking + Generador de puzzles
├── UI/
│   └── SudokuUIManager.cs   ← DÍA 5+6+7: UI, colores y victoria
└── Data/
    └── SudokuConfig.cs      ← Pro Tip: ScriptableObject de configuración
```

---

## 🔧 Setup en Unity (paso a paso)

### 1. Crear la escena principal
- File > New Scene → `GameScene`

### 2. Canvas y Grid Layout Group
```
Canvas
└── GridParent (vacío)
    └── Añadir componente: Grid Layout Group
        Cell Size:    (60, 60)
        Spacing:      (2, 2)
        Constraint:   Fixed Column Count = 9
```

### 3. Cell Prefab
```
Button (cellPrefab)
├── Image (fondo blanco)
├── Text - TextMeshPro (centro, tamaño 24)
└── Script: ninguno (el clic lo maneja UIManager)
```

### 4. Panel de números (1-9)
```
Panel > HorizontalLayoutGroup
└── 9x Button  (cada uno con texto "1".."9")
```

### 5. Asignar en SudokuUIManager
- `Grid Parent`      → el GameObject con Grid Layout Group
- `Cell Prefab`      → tu prefab de celda
- `Number Buttons`   → array de 9 botones
- `New Game Button`  → botón "Nuevo Juego"
- `Erase Button`     → botón "Borrar"
- `Difficulty Dropdown` → opciones: Fácil / Medio / Difícil
- `Win Panel`        → panel oculto de victoria

---

## 🧠 Flujo del Código

```
StartNewGame()
    └── SudokuGenerator.GeneratePuzzle(difficulty)
            ├── Solve(board)         ← Backtracking DÍA 3
            └── Borrar celdas        ← Generador DÍA 4
    └── _grid.LoadPuzzle(puzzle, solution)
    └── RefreshAllCells()

OnCellClicked(row, col)
    └── SelectNumber(num)
        └── PlaceNumber(num)
            ├── _grid.SetCell()
            ├── RefreshCell()        ← Colores DÍA 6
            │   ├── Azul  = fijo
            │   ├── Negro = correcto
            │   └── Rojo  = error
            └── _grid.IsSolved()    ← Victoria DÍA 7
```

---

## ✅ Checklist por día

- [ ] **Día 1** — `SudokuGrid` cargado, 81 celdas visibles en Canvas
- [ ] **Día 2** — `SudokuValidator.IsValid()` probado en consola
- [ ] **Día 3** — `SudokuGenerator.Solve()` llena el tablero correctamente
- [ ] **Día 4** — `GeneratePuzzle(Easy/Medium/Hard)` funciona
- [ ] **Día 5** — Clic en celda la selecciona; clic en número lo coloca
- [ ] **Día 6** — Azul/Negro/Rojo se aplican correctamente
- [ ] **Día 7** — `winPanel` aparece al resolver el puzzle; botón reinicia

---

## 💡 Tips rápidos

| Problema | Solución |
|---|---|
| Las celdas no se alinean | Verifica Cell Size y columnas en Grid Layout Group |
| El Backtracking tarda | Es normal en Debug; en Release es instantáneo |
| Los colores no cambian | Revisa que `TextMeshProUGUI` (no `Text` legacy) esté asignado |
| El puzzle tiene solución duplicada | Para Semana 2: implementar verificación de unicidad |
