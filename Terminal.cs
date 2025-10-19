class Terminal
{
    public static void PrintAt(int position_x, int position_y, string text, ConsoleColor backColor = ConsoleColor.Black, ConsoleColor foreColor = ConsoleColor.White)
    {
        try
        {
            Console.ForegroundColor = foreColor;
            Console.BackgroundColor = backColor;
            Console.SetCursorPosition(position_x, position_y);
            Console.Write(text);
            Console.ResetColor();
        }
        catch
        {
            //Do not print
        }

    }

    public static Vector2Int GetConsoleDimensions() // X - Width, Y - Height
    {
        int width = Console.WindowWidth;
        int height = Console.WindowHeight;

        return new Vector2Int(width, height);
    }


}