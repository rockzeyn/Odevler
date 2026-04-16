using System.Drawing;
using MeowTris.Abstractions;

namespace MeowTris.Pieces
{
    /// <summary>I-piece – Baby Blue (#89CFF0)</summary>
    public class TetrominoI : Piece
    {
        public override Color PieceColor => Color.FromArgb(137, 207, 240);
        public override string PieceName => "I";

        public override int[][,] Rotations => new[]
        {
            new int[,] { { 0,0,0,0 }, { 1,1,1,1 }, { 0,0,0,0 }, { 0,0,0,0 } },
            new int[,] { { 0,0,1,0 }, { 0,0,1,0 }, { 0,0,1,0 }, { 0,0,1,0 } },
            new int[,] { { 0,0,0,0 }, { 0,0,0,0 }, { 1,1,1,1 }, { 0,0,0,0 } },
            new int[,] { { 0,1,0,0 }, { 0,1,0,0 }, { 0,1,0,0 }, { 0,1,0,0 } }
        };

        public override Piece Clone()
        {
            var c = new TetrominoI();
            c.Position = this.Position;
            for (int i = 0; i < this.RotationIndex; i++) c.RotateClockwise();
            return c;
        }
    }

    /// <summary>O-piece – Hot Pink (#FF9EBC)</summary>
    public class TetrominoO : Piece
    {
        public override Color PieceColor => Color.FromArgb(255, 158, 188);
        public override string PieceName => "O";

        public override int[][,] Rotations => new[]
        {
            new int[,] { { 1,1 }, { 1,1 } }
        };

        public override Piece Clone()
        {
            var c = new TetrominoO();
            c.Position = this.Position;
            return c;
        }
    }

    /// <summary>T-piece – Lavender Purple (#C3A0D8)</summary>
    public class TetrominoT : Piece
    {
        public override Color PieceColor => Color.FromArgb(195, 160, 216);
        public override string PieceName => "T";

        public override int[][,] Rotations => new[]
        {
            new int[,] { { 0,1,0 }, { 1,1,1 }, { 0,0,0 } },
            new int[,] { { 0,1,0 }, { 0,1,1 }, { 0,1,0 } },
            new int[,] { { 0,0,0 }, { 1,1,1 }, { 0,1,0 } },
            new int[,] { { 0,1,0 }, { 1,1,0 }, { 0,1,0 } }
        };

        public override Piece Clone()
        {
            var c = new TetrominoT();
            c.Position = this.Position;
            for (int i = 0; i < this.RotationIndex; i++) c.RotateClockwise();
            return c;
        }
    }

    /// <summary>S-piece – Rose Pink (#F4B8D1)</summary>
    public class TetrominoS : Piece
    {
        public override Color PieceColor => Color.FromArgb(244, 184, 209);
        public override string PieceName => "S";

        public override int[][,] Rotations => new[]
        {
            new int[,] { { 0,1,1 }, { 1,1,0 }, { 0,0,0 } },
            new int[,] { { 0,1,0 }, { 0,1,1 }, { 0,0,1 } },
            new int[,] { { 0,0,0 }, { 0,1,1 }, { 1,1,0 } },
            new int[,] { { 1,0,0 }, { 1,1,0 }, { 0,1,0 } }
        };

        public override Piece Clone()
        {
            var c = new TetrominoS();
            c.Position = this.Position;
            for (int i = 0; i < this.RotationIndex; i++) c.RotateClockwise();
            return c;
        }
    }

    /// <summary>Z-piece – Medium Purple (#9B89C4)</summary>
    public class TetrominoZ : Piece
    {
        public override Color PieceColor => Color.FromArgb(155, 137, 196);
        public override string PieceName => "Z";

        public override int[][,] Rotations => new[]
        {
            new int[,] { { 1,1,0 }, { 0,1,1 }, { 0,0,0 } },
            new int[,] { { 0,0,1 }, { 0,1,1 }, { 0,1,0 } },
            new int[,] { { 0,0,0 }, { 1,1,0 }, { 0,1,1 } },
            new int[,] { { 0,1,0 }, { 1,1,0 }, { 1,0,0 } }
        };

        public override Piece Clone()
        {
            var c = new TetrominoZ();
            c.Position = this.Position;
            for (int i = 0; i < this.RotationIndex; i++) c.RotateClockwise();
            return c;
        }
    }

    /// <summary>L-piece – Cornflower Blue (#6CB4E4)</summary>
    public class TetrominoL : Piece
    {
        public override Color PieceColor => Color.FromArgb(108, 180, 228);
        public override string PieceName => "L";

        public override int[][,] Rotations => new[]
        {
            new int[,] { { 0,0,1 }, { 1,1,1 }, { 0,0,0 } },
            new int[,] { { 0,1,0 }, { 0,1,0 }, { 0,1,1 } },
            new int[,] { { 0,0,0 }, { 1,1,1 }, { 1,0,0 } },
            new int[,] { { 1,1,0 }, { 0,1,0 }, { 0,1,0 } }
        };

        public override Piece Clone()
        {
            var c = new TetrominoL();
            c.Position = this.Position;
            for (int i = 0; i < this.RotationIndex; i++) c.RotateClockwise();
            return c;
        }
    }

    /// <summary>J-piece – Orchid Pink (#D48BBF)</summary>
    public class TetrominoJ : Piece
    {
        public override Color PieceColor => Color.FromArgb(212, 139, 191);
        public override string PieceName => "J";

        public override int[][,] Rotations => new[]
        {
            new int[,] { { 1,0,0 }, { 1,1,1 }, { 0,0,0 } },
            new int[,] { { 0,1,1 }, { 0,1,0 }, { 0,1,0 } },
            new int[,] { { 0,0,0 }, { 1,1,1 }, { 0,0,1 } },
            new int[,] { { 0,1,0 }, { 0,1,0 }, { 1,1,0 } }
        };

        public override Piece Clone()
        {
            var c = new TetrominoJ();
            c.Position = this.Position;
            for (int i = 0; i < this.RotationIndex; i++) c.RotateClockwise();
            return c;
        }
    }
}
