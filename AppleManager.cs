using System.Runtime.InteropServices;

static class AppleManager
{
    public static List<Vector2Int> applePositions = new();

    static public void SpawnRandomApple()
    {
        Snake? snake = GetSnake();

        if (snake != null)
        {
            Random randomGen = new();

            Vector2Int randomPosition = new(randomGen.Next(1, Terminal.GetConsoleDimensions().X), randomGen.Next(2, Terminal.GetConsoleDimensions().Y));

            while (CheckPositionOcuppied(snake, randomPosition))
            {
                randomPosition = new(randomGen.Next(1, Terminal.GetConsoleDimensions().X), randomGen.Next(2, Terminal.GetConsoleDimensions().Y));
            }

            Terminal.PrintAt(randomPosition.X, randomPosition.Y, "█", foreColor:ConsoleColor.Red);
            applePositions.Add(randomPosition);
        }
    }

    static bool CheckPositionOcuppied(Snake snake, Vector2Int position)
    {

        foreach (Vector2Int applePosition in applePositions)
        {
            if (position == applePosition)
            {
                return true;
            }
        }

        if (snake.position == position)
        {
            return true;
        }

        foreach (Tail tail in snake.tails)
        {
            if (position == tail.position)
            {
                return true;
            }
        }

        return false;
    }

    public static void AteApple(Vector2Int applePosition, Snake snake)
    {
        applePositions.Remove(applePosition);
        Sounds.PlayClip("sounds/pickup.wav");
        SpawnRandomApple();
    }

    static Snake? GetSnake()
    {
        foreach (IGameObject gameObject in Program.GameObjects)
        {
            if (gameObject is Snake snakeFound)
            {
                return snakeFound;
            }
        }
        return null;
    }

    public static void OnResize()
    {
        applePositions.Clear();
        SpawnRandomApple();
    }

}