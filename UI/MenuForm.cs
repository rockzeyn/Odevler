using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MeowTris.Core;

namespace MeowTris.UI
{
    /// <summary>
    /// Start menu with cute pastel design.
    /// </summary>
    public class MenuForm : Form
    {
        public MenuForm()
        {
            Text            = "🐱 MeowTris";
            BackColor       = Renderer.BackgroundColor;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox     = false;
            StartPosition   = FormStartPosition.CenterScreen;
            ClientSize      = new Size(400, 480);

            // Title
            var lblTitle = new Label
            {
                Text      = "🐱 MeowTris",
                Font      = new Font("Segoe UI", 32f, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 60, 120),
                AutoSize  = false,
                Size      = new Size(400, 70),
                Location  = new Point(0, 60),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblSub = new Label
            {
                Text      = "A cute twist on a classic!",
                Font      = new Font("Segoe UI", 11f, FontStyle.Italic),
                ForeColor = Color.FromArgb(160, 100, 140),
                AutoSize  = false,
                Size      = new Size(400, 30),
                Location  = new Point(0, 130),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var btnPlay = MakePrettyButton("▶  Play", 155, 200, Color.FromArgb(255, 105, 180));
            var btnQuit = MakePrettyButton("✕  Quit", 155, 280, Color.FromArgb(186, 85, 211));

            var lblControls = new Label
            {
                Text      = "← → Move    ↑ Rotate    ↓ Soft Drop\nSpace Hard Drop    P Pause    R Restart",
                Font      = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(140, 90, 120),
                AutoSize  = false,
                Size      = new Size(380, 50),
                Location  = new Point(10, 390),
                TextAlign = ContentAlignment.MiddleCenter
            };

            btnPlay.Click += (_, _) =>
            {
                Hide();
                var game = new GameForm();
                game.FormClosed += (_, _) => Show();
                game.Show();
            };
            btnQuit.Click += (_, _) => Application.Exit();

            Controls.AddRange(new Control[] { lblTitle, lblSub, btnPlay, btnQuit, lblControls });
        }

        private static Button MakePrettyButton(string text, int x, int y, Color accent)
        {
            var btn = new Button
            {
                Text      = text,
                Size      = new Size(160, 48),
                Location  = new Point(x, y),
                FlatStyle = FlatStyle.Flat,
                BackColor = accent,
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 13f, FontStyle.Bold),
                Cursor    = Cursors.Hand,
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, 160, 48, 12, 12));

            // Hover effect
            btn.MouseEnter += (_, _) =>
            {
                btn.BackColor = ControlPaint.Light(accent, 0.2f);
            };
            btn.MouseLeave += (_, _) =>
            {
                btn.BackColor = accent;
            };

            return btn;
        }

        [System.Runtime.InteropServices.DllImport("Gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int left, int top, int right, int bottom, int rx, int ry);

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // Decorative paw-print circles
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            DrawDecoration(g);
        }

        private static void DrawDecoration(Graphics g)
        {
            var rng = new Random(99);
            Color[] accents = { Color.FromArgb(30, 255, 105, 180), Color.FromArgb(30, 186, 85, 211), Color.FromArgb(30, 100, 149, 237) };
            for (int i = 0; i < 12; i++)
            {
                int x = rng.Next(400), y = rng.Next(480), r = rng.Next(10, 40);
                using var b = new SolidBrush(accents[i % 3]);
                g.FillEllipse(b, x, y, r, r);
            }
        }
    }
}
