using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using MeowTris.Core;

namespace MeowTris.UI
{
    /// <summary>
    /// Main game window: double-buffered panel, keyboard input, MEOW overlay animation.
    /// Demonstrates: Encapsulation, event-driven UI, composition with GameEngine and Renderer.
    /// </summary>
    public class GameForm : Form
    {
        // --- Layout constants ---
        private const int SidebarWidth = 160;
        private const int BoardPadding = 16;

        // --- Core objects ---
        private readonly Board       _board;
        private readonly GameEngine  _engine;
        private readonly Renderer    _renderer;

        // --- UI components ---
        private readonly BufferedPanel _gamePanel;
        private readonly Label _lblScore, _lblLevel, _lblLines, _lblNext, _lblPause;

        // --- MEOW overlay ---
        private int _meowAlpha;
        private int _meowCount;
        private readonly System.Windows.Forms.Timer _meowTimer;

        // --- Board rect (computed once) ---
        private Rectangle _boardRect;

        public GameForm()
        {
            _board    = new Board();
            _engine   = new GameEngine(_board);
            _renderer = new Renderer(_board, _engine);

            // Form setup
            Text            = "🐱 MeowTris";
            BackColor       = Renderer.BackgroundColor;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox     = false;
            StartPosition   = FormStartPosition.CenterScreen;
            Font            = new Font("Segoe UI", 10f, FontStyle.Regular);

            int boardW = Renderer.BoardPixelW;
            int boardH = Renderer.BoardPixelH;
            int totalW = BoardPadding + boardW + BoardPadding + SidebarWidth + BoardPadding;
            int totalH = BoardPadding + boardH + BoardPadding;
            ClientSize = new Size(totalW, totalH);

            _boardRect = new Rectangle(BoardPadding, BoardPadding, boardW, boardH);

            // Double-buffered game panel
            _gamePanel = new BufferedPanel
            {
                Location = new Point(0, 0),
                Size     = new Size(totalW, totalH),
                BackColor = Color.Transparent
            };
            _gamePanel.Paint += GamePanel_Paint;
            Controls.Add(_gamePanel);

            // --- Sidebar labels ---
            int sx = BoardPadding + boardW + BoardPadding;

            _lblNext = MakeLabel("NEXT", sx, BoardPadding, SidebarWidth - BoardPadding, 20);
            _lblScore = MakeLabel("SCORE\n0", sx, BoardPadding + 150, SidebarWidth - BoardPadding, 60);
            _lblLevel = MakeLabel("LEVEL\n1", sx, BoardPadding + 225, SidebarWidth - BoardPadding, 60);
            _lblLines = MakeLabel("LINES\n0", sx, BoardPadding + 300, SidebarWidth - BoardPadding, 60);
            _lblPause = MakeLabel("[P] Pause\n[↑] Rotate\n[Space] Drop", sx, totalH - 100, SidebarWidth - BoardPadding, 90);
            _lblPause.ForeColor = Color.FromArgb(160, 100, 130);
            _lblPause.Font = new Font("Segoe UI", 8f);

            // MEOW timer
            _meowTimer = new System.Windows.Forms.Timer { Interval = 25 };
            _meowTimer.Tick += MeowTick;

            // Wire engine events
            _engine.StateChanged  += () => { UpdateHUD(); _gamePanel.Invalidate(); };
            _engine.LineCleared   += OnLineCleared;
            _engine.GameOver      += OnGameOver;

            KeyDown     += GameForm_KeyDown;
            KeyPreview  = true;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _engine.Start();
        }

        // ------------------------------------------------------------------ //
        //  Input
        // ------------------------------------------------------------------ //
        private void GameForm_KeyDown(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Left:             _engine.MoveLeft();      break;
                case Keys.Right:            _engine.MoveRight();     break;
                case Keys.Down:             _engine.MoveDown();      break;
                case Keys.Up:               _engine.Rotate();        break;
                case Keys.Space:            _engine.HardDrop();      break;
                case Keys.P when !_engine.IsGameOver: _engine.TogglePause(); break;
                case Keys.R when _engine.IsGameOver:  _engine.Start();       break;
                case Keys.Escape:           Close();                  break;
            }
        }

        // ------------------------------------------------------------------ //
        //  Paint
        // ------------------------------------------------------------------ //
        private void GamePanel_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode      = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint  = TextRenderingHint.ClearTypeGridFit;

            // Board background card
            DrawRoundedCard(g, _boardRect, Color.FromArgb(255, 240, 248));

            // Game renderer
            _renderer.Paint(g, _boardRect);

            // Next piece preview box
            var previewRect = new Rectangle(
                _boardRect.Right + BoardPadding,
                BoardPadding + 22,
                SidebarWidth - BoardPadding,
                110);
            DrawRoundedCard(g, previewRect, Renderer.PanelColor);
            _renderer.PaintNextPiece(g, previewRect);

            // Pause overlay
            if (_engine.IsPaused)
                DrawCenteredText(g, "PAUSED", _boardRect, 36, Color.FromArgb(180, 80, 50, 80));

            // Game over overlay
            if (_engine.IsGameOver)
            {
                DrawCenteredText(g, "GAME OVER", _boardRect, 32, Color.FromArgb(200, 80, 20, 50));
                DrawCenteredText(g, "Press R to restart", new Rectangle(
                    _boardRect.X, _boardRect.Y + 60, _boardRect.Width, _boardRect.Height),
                    14, Color.FromArgb(180, 130, 60, 100));
            }

            // MEOW overlay
            if (_meowAlpha > 0)
                DrawMeow(g, _boardRect, _meowCount, _meowAlpha);
        }

        // ------------------------------------------------------------------ //
        //  MEOW overlay
        // ------------------------------------------------------------------ //
        private void OnLineCleared(int count)
        {
            _meowAlpha = 255;
            _meowCount = count;
            _meowTimer.Start();
        }

        private void MeowTick(object? sender, EventArgs e)
        {
            _meowAlpha -= 8;
            if (_meowAlpha <= 0) { _meowAlpha = 0; _meowTimer.Stop(); }
            _gamePanel.Invalidate();
        }

        private static void DrawMeow(Graphics g, Rectangle boardRect, int count, int alpha)
        {
            string text = "MEOW";

            // Rainbow-ish pastel colours cycling
            Color[] palette = {
                Color.FromArgb(255, 105, 180),
                Color.FromArgb(186, 85, 211),
                Color.FromArgb(100, 149, 237),
                Color.FromArgb(255, 20, 147)
            };

            using var font = new Font("Segoe UI", 48f, FontStyle.Bold);
            var size = g.MeasureString(text, font);
            float x = boardRect.X + (boardRect.Width - size.Width) / 2;
            float y = boardRect.Y + boardRect.Height / 2f - size.Height / 2f;

            // Shadow
            using var shadow = new SolidBrush(Color.FromArgb(alpha / 3, 0, 0, 0));
            g.DrawString(text, font, shadow, x + 3, y + 3);

            // Main text with gradient
            using var gradBrush = new LinearGradientBrush(
                new PointF(x, y), new PointF(x + size.Width, y + size.Height),
                Color.FromArgb(alpha, palette[0]),
                Color.FromArgb(alpha, palette[2]));
            g.DrawString(text, font, gradBrush, x, y);

            // Stars / sparkles
            var rng = new Random(42);
            for (int i = 0; i < 8; i++)
            {
                int sx = boardRect.X + rng.Next(boardRect.Width);
                int sy = boardRect.Y + rng.Next(boardRect.Height);
                int sz = rng.Next(6, 16);
                using var sparkBrush = new SolidBrush(Color.FromArgb(alpha, palette[i % palette.Length]));
                g.FillEllipse(sparkBrush, sx, sy, sz, sz);
            }
        }

        // ------------------------------------------------------------------ //
        //  HUD
        // ------------------------------------------------------------------ //
        private void UpdateHUD()
        {
            if (InvokeRequired) { Invoke(UpdateHUD); return; }
            _lblScore.Text = $"SCORE\n{_engine.Score}";
            _lblLevel.Text = $"LEVEL\n{_engine.Level}";
            _lblLines.Text = $"LINES\n{_engine.LinesTotal}";
        }

        private void OnGameOver()
        {
            if (InvokeRequired) { Invoke(OnGameOver); return; }
            _gamePanel.Invalidate();
        }

        // ------------------------------------------------------------------ //
        //  Helpers
        // ------------------------------------------------------------------ //
        private Label MakeLabel(string text, int x, int y, int w, int h)
        {
            var lbl = new Label
            {
                Text      = text,
                Location  = new Point(x, y),
                Size      = new Size(w, h),
                ForeColor = Renderer.TextColor,
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(lbl);
            lbl.BringToFront();
            return lbl;
        }

        private static void DrawRoundedCard(Graphics g, Rectangle rect, Color color)
        {
            using var path = new GraphicsPath();
            path.AddRoundedRectangle(new Rectangle(rect.X - 4, rect.Y - 4, rect.Width + 8, rect.Height + 8), 10);
            using var brush = new SolidBrush(color);
            g.FillPath(brush, path);
            using var pen = new Pen(Color.FromArgb(60, 200, 150, 180), 1.5f);
            g.DrawPath(pen, path);
        }

        private static void DrawCenteredText(Graphics g, string text, Rectangle rect, float size, Color color)
        {
            using var font  = new Font("Segoe UI", size, FontStyle.Bold);
            using var brush = new SolidBrush(color);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(text, font, brush, rect, sf);
        }

    }

    /// <summary>Double-buffered panel to prevent flicker.</summary>
    internal class BufferedPanel : Panel
    {
        public BufferedPanel()
        {
            DoubleBuffered   = true;
            ResizeRedraw     = true;
            SetStyle(ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.AllPaintingInWmPaint  |
                     ControlStyles.UserPaint, true);
        }
    }
}
