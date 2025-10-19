using System;
using System.Runtime.InteropServices;
using System.Text.Json;

class Program
{

    public static List<IGameObject> GameObjects = [];
    public static bool gameOver = false;

    static void Main()
    {
        Console.Clear();

        PrintMenu();



        GameObjects.Add(new Snake());
        GameObjects.Add(new Title());
        Console.Clear();
        Console.CursorVisible = false;

        Console.Write("What is your name: ");
        string? playerName = Console.ReadLine();
        if (playerName == null)
        {
            Console.WriteLine("Cannot get the player name, not using a save file");
            SaveManager.usingSave = false;

        }
        Thread.Sleep(1000);
        Sounds.PlayMusic("sounds/waterfall.mp3");

        if (playerName != null)
        {
            SaveManager.LoadSave(playerName);
        }




        foreach (IGameObject gameObject in GameObjects)
        {
            gameObject.Start();
        }



        Vector2Int lastConsoleSize = Terminal.GetConsoleDimensions();
        Vector2Int consoleSize = Terminal.GetConsoleDimensions();

        while (gameOver == false)
        {
            foreach (IGameObject gameObject in GameObjects)
            {
                gameObject.Update();

            }

            consoleSize = Terminal.GetConsoleDimensions();
            if (lastConsoleSize != consoleSize)
            {
                lastConsoleSize = consoleSize;
                Console.Clear();
                AppleManager.OnResize();
            }

            Thread.Sleep(100);
        }

        SaveManager.SaveSave();

        Thread.Sleep(500);

        Console.Clear();

        PrintMenu();

        Console.Clear();
    }

    static void PrintMenu()
    {
        int width = Terminal.GetConsoleDimensions().X;
        int anyKeyLocationTextHeight = 10;

        Directory.CreateDirectory("scores");


        try
        {
            string[] saveFileNames = Directory.GetFiles("scores");
            List<Save> saves = [];
            foreach (string saveFile in saveFileNames)
            {
                Save? save = JsonSerializer.Deserialize<Save>(File.ReadAllText(saveFile));
                if (save != null)
                {
                    saves.Add(save);
                }
            }

            List<Save> sortedByHighScore = saves.OrderByDescending(s => s.highScore).ToList();            

            Terminal.PrintAt(width / 2 - "Highscores!".Length / 2, 1, "Highscores!", backColor: ConsoleColor.DarkGray, foreColor: ConsoleColor.DarkYellow);

            for (int i = 0; i < sortedByHighScore.Count() && i <= anyKeyLocationTextHeight; i++)
            {
                int middle = (width - sortedByHighScore[i].person.Length - 3 - sortedByHighScore[i].highScore.ToString().Length) / 2;


                Terminal.PrintAt(middle, i * 2 + 3, $"{sortedByHighScore[i].person} : {sortedByHighScore[i].highScore}");

            }

            Terminal.PrintAt(width / 2 - "Press any key to continue".Length / 2, anyKeyLocationTextHeight * 2 + 5, "Press any key to continue", foreColor: ConsoleColor.Yellow);


            Console.ReadLine();
        }
        catch
        {
            Terminal.PrintAt(width / 2 - "Highscores!".Length / 2, 1, "Highscores!", backColor: ConsoleColor.DarkGray, foreColor: ConsoleColor.DarkYellow);
            
            Terminal.PrintAt(width /2 - "No Scores Found".Length * 2, 3, "No Scores Found", foreColor: ConsoleColor.Red);


            Terminal.PrintAt(width / 2 - "Press any key to continue".Length / 2, anyKeyLocationTextHeight * 2 + 5, "Press any key to continue", foreColor: ConsoleColor.Yellow);
        }
    }

}