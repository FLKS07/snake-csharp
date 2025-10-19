class KeyboardInput
{
    public static ConsoleKeyInfo GetCurrentKey()
    {
        if (Console.KeyAvailable)
        {
            return Console.ReadKey(intercept: true); 
        }
        return default;
    }   
}