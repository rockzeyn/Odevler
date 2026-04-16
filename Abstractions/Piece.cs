using System.Drawing;

namespace MeowTris.Abstractions
{
    /// <summary>
    /// Abstract base class for all tetromino pieces.
    /// Demonstrates: Abstraction, Encapsulation, Polymorphism.
    /// </summary>
    public abstract class Piece
    {
        // --- Encapsulated state ---
        private Point _position;
        private int _rotationIndex;

        // --- Abstract members (must be overridden by subclasses) ---
        /// <summary>All rotation states of this piece (each is a 2D grid).</summary>
        public abstract int[][,] Rotations { get; }

        /// <summary>The display color of this piece.</summary>
        public abstract Color PieceColor { get; }

        /// <summary>Name/identifier of this piece.</summary>
        public abstract string PieceName { get; }

        // --- Concrete members shared by all pieces ---
        public Point Position
        {
            get => _position;
            set => _position = value;
        }

        public int RotationIndex
        {
            get => _rotationIndex;
            protected set => _rotationIndex = value;
        }

        public int[,] CurrentShape => Rotations[_rotationIndex % Rotations.Length];

        protected Piece()
        {
            _position = new Point(0, 0);
            _rotationIndex = 0;
        }

        /// <summary>Rotates the piece clockwise by advancing the rotation index.</summary>
        public virtual void RotateClockwise()
        {
            _rotationIndex = (_rotationIndex + 1) % Rotations.Length;
        }

        /// <summary>Rotates the piece counter-clockwise.</summary>
        public virtual void RotateCounterClockwise()
        {
            _rotationIndex = (_rotationIndex + Rotations.Length - 1) % Rotations.Length;
        }

        /// <summary>Creates a deep copy of this piece (supports polymorphic cloning).</summary>
        public abstract Piece Clone();

        /// <summary>Returns the cells occupied by this piece relative to the board.</summary>
        public Point[] GetCells()
        {
            var shape = CurrentShape;
            var cells = new System.Collections.Generic.List<Point>();
            for (int r = 0; r < shape.GetLength(0); r++)
                for (int c = 0; c < shape.GetLength(1); c++)
                    if (shape[r, c] != 0)
                        cells.Add(new Point(_position.X + c, _position.Y + r));
            return cells.ToArray();
        }
    }
}
