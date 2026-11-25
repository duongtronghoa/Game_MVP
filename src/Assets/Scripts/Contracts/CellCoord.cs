using System;

namespace AlcheBoom.Contracts
{
    public enum Direction : byte
    {
        None = 0,
        Up = 1,
        Right = 2,
        Down = 3,
        Left = 4
    }

    public static class DirectionExtensions
    {
        public static (int dx, int dy) ToOffset(this Direction dir)
        {
            return dir switch
            {
                Direction.Up => (0, 1),
                Direction.Right => (1, 0),
                Direction.Down => (0, -1),
                Direction.Left => (-1, 0),
                _ => (0, 0)
            };
        }

        public static Direction Opposite(this Direction dir)
        {
            return dir switch
            {
                Direction.Up => Direction.Down,
                Direction.Down => Direction.Up,
                Direction.Left => Direction.Right,
                Direction.Right => Direction.Left,
                _ => Direction.None
            };
        }
    }

    public readonly struct CellCoord : IEquatable<CellCoord>
    {
        public readonly int X;
        public readonly int Y;

        public CellCoord(int x, int y)
        {
            X = x;
            Y = y;
        }

        public CellCoord Add(int dx, int dy) => new CellCoord(X + dx, Y + dy);
        public CellCoord Step(Direction dir)
        {
            var (dx, dy) = dir.ToOffset();
            return new CellCoord(X + dx, Y + dy);
        }

        public int ManhattanDistance(CellCoord other) => Math.Abs(X - other.X) + Math.Abs(Y - other.Y);

        public bool InBounds(int width, int height) => X >= 0 && X < width && Y >= 0 && Y < height;

        public bool Equals(CellCoord other) => X == other.X && Y == other.Y;
        public override bool Equals(object obj) => obj is CellCoord other && Equals(other);
        public override int GetHashCode() => (X * 397) ^ Y;
        public override string ToString() => $"({X}, {Y})";

        public static bool operator ==(CellCoord left, CellCoord right) => left.Equals(right);
        public static bool operator !=(CellCoord left, CellCoord right) => !left.Equals(right);
    }
}

