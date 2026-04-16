using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using MeowTris.Abstractions;
using MeowTris.Core;

namespace MeowTris.Core
{
    /// <summary>
    /// Handles all drawing of the game board, active piece, ghost, next piece preview and HUD.
    /// Demonstrates: Single Responsibility Principle.
    /// </summary>
    public class Renderer
    {
        // --- Colours ---
        public static readonly Color BackgroundColor   = Color.FromArgb(255, 214, 231); // #FFD6E7 pastel pink
        public static readonly Color GridLineColor     = Color.FromArgb(247, 168, 196); // #F7A8C4 subtle grid
        public static readonly Color PanelColor        = Color.FromArgb(251, 233, 243); // sidebar panel
        public static readonly Color TextColor         = Color.FromArgb(130, 60, 100);  // deep mauve
        public static readonly Color GhostAlpha        = Color.FromArgb(60, 180, 180, 220);

        // --- Layout ---
        public const int CellSize = 32;
        public const int BoardPixelW = Board.Columns * CellSize;
        public const int BoardPixelH = Board.Rows    * CellSize;

        private readonly Board _board;
        private readonly GameEngine _engine;

        public Renderer(Board board, GameEngine engine)
        {
            _board  = board;
            _engine = engine;
        }

        // ------------------------------------------------------------------ //
        //  Main paint entry point
        // ------------------------------------------------------------------ //
        public void Paint(Graphics g, Rectangle boardRect)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Background
            using var bgBrush = new SolidBrush(BackgroundColor);
            g.FillRectangle(bgBrush, boardRect);

            // Grid cells (placed pieces)
            PaintBoard(g, boardRect);

            // Ghost piece
            PaintGhost(g, boardRect);

            // Active piece
            if (_engine.CurrentPiece != null)
                PaintPiece(g, _engine.CurrentPiece, boardRect, 255);

            // Grid lines
            PaintGridLines(g, boardRect);
        }

        public void PaintNextPiece(Graphics g, Rectangle previewRect)
        {
            using var bg = new SolidBrush(PanelColor);
            g.FillRectangle(bg, previewRect);

            if (_engine.NextPiece == null) return;
            var shape = _engine.NextPiece.CurrentShape;
            int rows  = shape.GetLength(0), cols = shape.GetLength(1);
            int cs    = 28;
            int offX  = previewRect.X + (previewRect.Width  - cols * cs) / 2;
            int offY  = previewRect.Y + (previewRect.Height - rows * cs) / 2;

            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    if (shape[r, c] != 0)
                        DrawCell(g, offX + c * cs, offY + r * cs, cs, _engine.NextPiece.PieceColor, 255);
        }

        // ------------------------------------------------------------------ //
        //  Internal drawing helpers
        // ------------------------------------------------------------------ //
        private void PaintBoard(Graphics g, Rectangle boardRect)
        {
            for (int r = 0; r < Board.Rows; r++)
                for (int c = 0; c < Board.Columns; c++)
                {
                    var color = _board.GetCell(r, c);
                    if (color.HasValue)
                        DrawCell(g,
                            boardRect.X + c * CellSize,
                            boardRect.Y + r * CellSize,
                            CellSize, color.Value, 255);
                }
        }

        private void PaintGhost(Graphics g, Rectangle boardRect)
        {
            var ghost = _engine.GetGhostPiece();
            if (ghost == null) return;
            PaintPiece(g, ghost, boardRect, 55);  // very transparent
        }

        private void PaintPiece(Graphics g, Piece piece, Rectangle boardRect, int alpha)
        {
            foreach (var cell in piece.GetCells())
            {
                if (cell.Y < 0) continue;
                DrawCell(g,
                    boardRect.X + cell.X * CellSize,
                    boardRect.Y + cell.Y * CellSize,
                    CellSize, piece.PieceColor, alpha);
            }
        }

        private static void DrawCell(Graphics g, int x, int y, int size, Color color, int alpha)
        {
            var fillColor = Color.FromArgb(alpha, color);
            var rect = new Rectangle(x + 1, y + 1, size - 2, size - 2);

            // Fill gradient for 3-D look
            using var path = new GraphicsPath();
            path.AddRoundedRectangle(rect, 4);

            using var brush = new LinearGradientBrush(
                new Point(x, y), new Point(x + size, y + size),
                Color.FromArgb(alpha, Lighten(color, 60)),
                Color.FromArgb(alpha, Darken(color, 30)));
            g.FillPath(brush, path);

            // Border
            using var pen = new Pen(Color.FromArgb(alpha, Darken(color, 50)), 1.5f);
            g.DrawPath(pen, path);
        }

        private void PaintGridLines(Graphics g, Rectangle boardRect)
        {
            using var pen = new Pen(GridLineColor, 0.5f);
            for (int c = 0; c <= Board.Columns; c++)
                g.DrawLine(pen, boardRect.X + c * CellSize, boardRect.Y,
                                boardRect.X + c * CellSize, boardRect.Y + BoardPixelH);
            for (int r = 0; r <= Board.Rows; r++)
                g.DrawLine(pen, boardRect.X, boardRect.Y + r * CellSize,
                                boardRect.X + BoardPixelW, boardRect.Y + r * CellSize);
        }

        // ------------------------------------------------------------------ //
        //  Colour utilities
        // ------------------------------------------------------------------ //
        private static Color Lighten(Color c, int amount) =>
            Color.FromArgb(c.A,
                Math.Min(255, c.R + amount),
                Math.Min(255, c.G + amount),
                Math.Min(255, c.B + amount));

        private static Color Darken(Color c, int amount) =>
            Color.FromArgb(c.A,
                Math.Max(0, c.R - amount),
                Math.Max(0, c.G - amount),
                Math.Max(0, c.B - amount));
    }

    // Extension helper kept local to avoid polluting global namespace
    internal static class GraphicsExtensions
    {
        public static void AddRoundedRectangle(this GraphicsPath path, Rectangle rect, int radius)
        {
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
        }
    }
}
