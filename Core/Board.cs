using System;
using System.Collections.Generic;
using System.Drawing;
using MeowTris.Abstractions;
using MeowTris.Pieces;

namespace MeowTris.Core
{
    /// <summary>
    /// Represents the game board. Encapsulates the grid state.
    /// Demonstrates: Encapsulation (private grid, public methods only).
    /// </summary>
    public class Board
    {
        // --- Constants ---
        public const int Columns = 10;
        public const int Rows = 20;

        // --- Encapsulated state ---
        private Color?[,] _grid = new Color?[Rows, Columns];

        // --- Events ---
        public event Action<int>? LinesCleared;

        // --- Public read-only access ---
        public Color? GetCell(int row, int col)
        {
            if (row < 0 || row >= Rows || col < 0 || col >= Columns) return null;
            return _grid[row, col];
        }

        public void Clear()
        {
            _grid = new Color?[Rows, Columns];
        }

        /// <summary>Checks if a piece collides with the board boundaries or filled cells.</summary>
        public bool IsCollision(Piece piece)
        {
            foreach (var cell in piece.GetCells())
            {
                if (cell.X < 0 || cell.X >= Columns) return true;
                if (cell.Y >= Rows) return true;
                if (cell.Y >= 0 && _grid[cell.Y, cell.X].HasValue) return true;
            }
            return false;
        }

        /// <summary>Locks a piece onto the board grid permanently.</summary>
        public void PlacePiece(Piece piece)
        {
            foreach (var cell in piece.GetCells())
            {
                if (cell.Y >= 0 && cell.Y < Rows && cell.X >= 0 && cell.X < Columns)
                    _grid[cell.Y, cell.X] = piece.PieceColor;
            }
        }

        /// <summary>Clears completed lines and returns the count cleared.</summary>
        public int ClearLines()
        {
            int cleared = 0;
            for (int r = Rows - 1; r >= 0; r--)
            {
                if (IsRowFull(r))
                {
                    RemoveRow(r);
                    r++;          // re-check same row index after shift
                    cleared++;
                }
            }
            if (cleared > 0) LinesCleared?.Invoke(cleared);
            return cleared;
        }

        /// <summary>Returns true if the top rows contain any filled cells (game over condition).</summary>
        public bool IsGameOver()
        {
            for (int c = 0; c < Columns; c++)
                if (_grid[0, c].HasValue) return true;
            return false;
        }

        // --- Private helpers ---
        private bool IsRowFull(int row)
        {
            for (int c = 0; c < Columns; c++)
                if (!_grid[row, c].HasValue) return false;
            return true;
        }

        private void RemoveRow(int row)
        {
            for (int r = row; r > 0; r--)
                for (int c = 0; c < Columns; c++)
                    _grid[r, c] = _grid[r - 1, c];
            for (int c = 0; c < Columns; c++)
                _grid[0, c] = null;
        }
    }
}
