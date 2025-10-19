using System.Collections.Specialized;
using System.Text;

public class Title : IGameObject
{
    Snake? snake;

    int points;

    public void Start()
    {
        foreach (IGameObject gameObject in Program.GameObjects)
        {
            if (gameObject is Snake snakeFound)
            {
                snake = snakeFound;
                break;
            }
        }
    }
    public void Update()
    {
        ClearTitle();
        if (snake != null)
        {
            points = snake.tails.Count;
        }
        PrintTitle();
    }

    void PrintTitle()
    {
        string pointsText = points.ToString();
        string defaultPoints = "0000";

        // Create a StringBuilder for defaultPoints to modify it
        StringBuilder result = new StringBuilder(defaultPoints);

        // Loop to fill the StringBuilder with the correct characters
        for (int i = 0; i < pointsText.Length; i++)
        {
            result[defaultPoints.Length - 1 - i] = pointsText[pointsText.Length - 1 - i];
        }

        // Convert the StringBuilder back to a string
        string finalPoints = result.ToString();

        Terminal.PrintAt(0, 0, "Points: ", backColor: ConsoleColor.DarkGray);
        Terminal.PrintAt("Points: ".Length, 0, finalPoints, foreColor: ConsoleColor.Yellow, backColor: ConsoleColor.DarkGray);
        string fillerText = "";
        string playerText = String.Empty;
        if (SaveManager.usingSave && SaveManager.currentSave != null)
        {
            playerText = " " + SaveManager.currentSave.person + $" PB: {SaveManager.currentSave.highScore}";
        }

        Terminal.PrintAt("Points: ".Length + finalPoints.Length, 0, playerText, backColor: ConsoleColor.DarkGray, foreColor: ConsoleColor.Cyan);


        for (int i = "Points: ".Length + finalPoints.Length + playerText.Length; i < Terminal.GetConsoleDimensions().X; i++)
        {
            fillerText += " ";
        }

        Terminal.PrintAt("Points: ".Length + finalPoints.Length + playerText.Length, 0, fillerText, backColor: ConsoleColor.DarkGray);


    }

    void ClearTitle()
    {
        string text = string.Empty;
        for (int i = 0; i < Terminal.GetConsoleDimensions().Y; i++)
        {
            text += " ";
        }

        Terminal.PrintAt(0,0, text);
    }


}