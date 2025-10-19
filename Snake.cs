using System.Numerics;
using System.Runtime.InteropServices;

class Snake : IGameObject
{
    Vector2Int heading = new(0, 1);
    public Vector2Int position = new(1, 1);
    Vector2Int lastPosition = new(1, 1);

    public List<Tail> tails = [];

    public void Start()
    {
        for (int i = 0; i < 100; i++)
        {
            tails.Add(new Tail(position));
        }

        AppleManager.SpawnRandomApple();
    }

    public void Update()
    {

        ClearLastFrame();


        tails[tails.Count - 1].ClearItOnScreen();


        UpdateHeading();

        UpdatePosition();
        UpdateTailsPosition();

        if (AppleManager.applePositions.Contains(this.position))
        {
            AppleManager.AteApple(position, this);
            tails.Add(new Tail(tails[tails.Count - 1].position));
        }


        ShowItOnScreen();

        foreach (Tail tail in tails)
        {
            tail.ShowItOnScreen();
        }

        if (CheckDead())
        {
            Program.gameOver = true;
            if (SaveManager.currentSave != null)
            {
                if (SaveManager.currentSave.highScore < tails.Count)
                {
                    SaveManager.currentSave.highScore = tails.Count;
                }
            }
        }
    }

    bool CheckDead()
    {
        foreach (Tail tail in tails)
        {
            if (tail.position == position)
            {
                return true;
            }
        }
        return false;
    }

    void UpdateTailsPosition()
    {
        for (int i = 0; i < tails.Count; i++)
        {
            if (i == 0)
            {
                tails[0].UpdatePosition(lastPosition);
            }
            else
            {
                tails[i].UpdatePosition(tails[i - 1].lastPostion);
            }
        }
    }

    void UpdatePosition()
    {
        Vector2Int consoleDimensions = Terminal.GetConsoleDimensions();

        lastPosition = position;

        position += heading;

        if (position.X >= consoleDimensions.X)
        {
            position.X = 0;
        }
        else if (position.X <= 0)
        {
            position.X = consoleDimensions.X - 1;
        }

        if (position.Y >= consoleDimensions.Y)
        {
            position.Y = 1;
        }
        else if (position.Y <= 0)
        {
            position.Y = consoleDimensions.Y - 1;
        }
    }

    void ShowItOnScreen()
    {
        Terminal.PrintAt(position.X, position.Y, "█", foreColor: ConsoleColor.White);
    }

    void ClearLastFrame()
    {
        Terminal.PrintAt(position.X, position.Y, " ");
    }

    void UpdateHeading()
    {
        char key = KeyboardInput.GetCurrentKey().KeyChar;
        Vector2Int lastHeading = heading;
        switch (key)
        {
            case 'w':
                heading = new(0, -1);
                break;
            case 'a':
                heading = new(-1, 0);
                break;
            case 'd':
                heading = new(1, 0);
                break;
            case 's':
                heading = new(0, 1);
                break;
            default:
                break;
        }

        if (lastHeading.Scale(-1) == heading)
        {
            heading = lastHeading;
        }
    }
}

class Tail
{
    public Vector2Int position;
    public Vector2Int lastPostion;

    public Tail(Vector2Int initialPosition)
    {
        position = initialPosition;
    }

    public void UpdatePosition(Vector2Int lastPos)
    {
        lastPostion = position;
        position = lastPos;
    }

    public void ShowItOnScreen()
    {
        Terminal.PrintAt(position.X, position.Y, "█", foreColor: ConsoleColor.Green);
    }

    public void ClearItOnScreen()
    {
        Terminal.PrintAt(position.X, position.Y, " ");
    }
}