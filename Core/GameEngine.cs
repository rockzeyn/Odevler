using System;
using System.Drawing;
using System.Windows.Forms;
using MeowTris.Abstractions;
using MeowTris.Pieces;

namespace MeowTris.Core
{
    /// <summary>
    /// Controls the game loop, scoring, and level progression.
    /// Demonstrates: Encapsulation of game state, event-driven communication.
    /// </summary>
    public class GameEngine
    {
        // --- Dependencies ---
        private readonly Board _board;
        private readonly System.Windows.Forms.Timer _timer;
        private readonly Random _rng = new();

        // --- Encapsulated state ---
        private Piece? _currentPiece;
        private Piece? _nextPiece;
        private int _score;
        private int _level;
        private int _linesTotal;
        private bool _isPaused;
        private bool _isGameOver;

        // --- Public read-only properties ---
        public Piece? CurrentPiece => _currentPiece;
        public Piece? NextPiece => _nextPiece;
        public int Score => _score;
        public int Level => _level;
        public int LinesTotal => _linesTotal;
        public bool IsPaused => _isPaused;
        public bool IsGameOver => _isGameOver;

        // --- Events ---
        public event Action? StateChanged;
        public event Action<int>? LineCleared;   // fires with count of lines
        public event Action? GameOver;

        // --- Constructors ---
        public GameEngine(Board board)
        {
            _board = board;
            _board.LinesCleared += OnBoardLinesCleared;
            _timer = new System.Windows.Forms.Timer();
            _timer.Tick += OnTick;
        }

        // --- Public API ---
        public void Start()
        {
            _board.Clear();
            _score = 0; _level = 1; _linesTotal = 0;
            _isGameOver = false; _isPaused = false;
            _nextPiece = SpawnRandomPiece();
            SpawnNext();
            UpdateTimerInterval();
            _timer.Start();
            StateChanged?.Invoke();
        }

        public void TogglePause()
        {
            if (_isGameOver) return;
            _isPaused = !_isPaused;
            if (_isPaused) _timer.Stop(); else _timer.Start();
            StateChanged?.Invoke();
        }

        public void MoveLeft() => TryMove(-1, 0);
        public void MoveRight() => TryMove(1, 0);
        public void MoveDown()
        {
            if (!TryMove(0, 1)) Lock();
        }

        public void Rotate()
        {
            if (_currentPiece == null || _isPaused || _isGameOver) return;
            _currentPiece.RotateClockwise();
            if (_board.IsCollision(_currentPiece))
            {
                // Wall-kick: try shifting left or right
                _currentPiece.Position = new System.Drawing.Point(_currentPiece.Position.X - 1, _currentPiece.Position.Y);
                if (_board.IsCollision(_currentPiece))
                {
                    _currentPiece.Position = new System.Drawing.Point(_currentPiece.Position.X + 2, _currentPiece.Position.Y);
                    if (_board.IsCollision(_currentPiece))
                    {
                        _currentPiece.Position = new System.Drawing.Point(_currentPiece.Position.X - 1, _currentPiece.Position.Y);
                        _currentPiece.RotateCounterClockwise(); // revert
                    }
                }
            }
            StateChanged?.Invoke();
        }

        public void HardDrop()
        {
            if (_currentPiece == null || _isPaused || _isGameOver) return;
            while (TryMove(0, 1)) { }
            Lock();
        }

        // --- Ghost piece calculation ---
        public Piece? GetGhostPiece()
        {
            if (_currentPiece == null) return null;
            var ghost = _currentPiece.Clone();
            while (true)
            {
                ghost.Position = new System.Drawing.Point(ghost.Position.X, ghost.Position.Y + 1);
                if (_board.IsCollision(ghost))
                {
                    ghost.Position = new System.Drawing.Point(ghost.Position.X, ghost.Position.Y - 1);
                    return ghost;
                }
            }
        }

        // --- Private helpers ---
        private void OnTick(object? sender, EventArgs e)
        {
            if (_isPaused || _isGameOver) return;
            MoveDown();
        }

        private bool TryMove(int dx, int dy)
        {
            if (_currentPiece == null || _isPaused || _isGameOver) return false;
            _currentPiece.Position = new System.Drawing.Point(
                _currentPiece.Position.X + dx,
                _currentPiece.Position.Y + dy);
            if (_board.IsCollision(_currentPiece))
            {
                _currentPiece.Position = new System.Drawing.Point(
                    _currentPiece.Position.X - dx,
                    _currentPiece.Position.Y - dy);
                return false;
            }
            StateChanged?.Invoke();
            return true;
        }

        private void Lock()
        {
            if (_currentPiece == null) return;
            _board.PlacePiece(_currentPiece);
            _board.ClearLines();          // fires LinesCleared event → OnBoardLinesCleared
            if (_board.IsGameOver())
            {
                _isGameOver = true;
                _timer.Stop();
                GameOver?.Invoke();
                StateChanged?.Invoke();
                return;
            }
            SpawnNext();
            StateChanged?.Invoke();
        }

        private void SpawnNext()
        {
            _currentPiece = _nextPiece;
            _nextPiece = SpawnRandomPiece();
            if (_currentPiece != null)
                _currentPiece.Position = new System.Drawing.Point(Board.Columns / 2 - 2, -1);
            if (_board.IsCollision(_currentPiece!))
            {
                _isGameOver = true;
                _timer.Stop();
                GameOver?.Invoke();
            }
        }

        private void OnBoardLinesCleared(int count)
        {
            _linesTotal += count;
            _score += count switch
            {
                1 => 100 * _level,
                2 => 300 * _level,
                3 => 500 * _level,
                4 => 800 * _level,
                _ => 100 * _level
            };
            _level = Math.Max(1, _linesTotal / 10 + 1);
            UpdateTimerInterval();
            LineCleared?.Invoke(count);
        }

        private void UpdateTimerInterval()
        {
            // Speed up with level; minimum 80ms
            int ms = Math.Max(80, 500 - (_level - 1) * 45);
            _timer.Interval = ms;
        }

        private Piece SpawnRandomPiece()
        {
            Piece[] pool =
            {
                new TetrominoI(), new TetrominoO(), new TetrominoT(),
                new TetrominoS(), new TetrominoZ(), new TetrominoL(), new TetrominoJ()
            };
            return pool[_rng.Next(pool.Length)];
        }
    }
}
