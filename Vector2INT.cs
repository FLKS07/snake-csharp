public struct Vector2Int
{
    public int X;
    public int Y;

    // Constructor to initialize vector
    public Vector2Int(int x, int y)
    {
        X = x;
        Y = y;
    }

    // ToString override for easier display
    public override string ToString()
    {
        return $"({X}, {Y})";
    }

    // Adding two Vector2Int instances
    public static Vector2Int operator +(Vector2Int v1, Vector2Int v2)
    {
        return new Vector2Int(v1.X + v2.X, v1.Y + v2.Y);
    }

    // Subtracting two Vector2Int instances
    public static Vector2Int operator -(Vector2Int v1, Vector2Int v2)
    {
        return new Vector2Int(v1.X - v2.X, v1.Y - v2.Y);
    }

    public static bool operator ==(Vector2Int v1, Vector2Int v2)
    {
        return v1.X == v2.X && v1.Y == v2.Y;
    }

    public static bool operator !=(Vector2Int v1, Vector2Int v2)
    {
        return !(v1 == v2);
    }

    public override bool Equals(object? obj)
    {
        if (obj is Vector2Int other)
        {
            return this == other;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y);
    }

    // Example method for scaling the vector
    public Vector2Int Scale(int scalar)
    {
        return new Vector2Int(X * scalar, Y * scalar);
    }
}