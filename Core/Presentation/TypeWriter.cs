namespace CybunnyMQ.Core.Presentation;

public static class TypeWriterEffect
{
    public static void Write(string text, int delay = 1, int newLineDelay = 750)
    {
        foreach (char c in text)
        {
            Console.Write(c);
            Thread.Sleep(c == '\n' ? newLineDelay : delay);
        }

        Console.WriteLine();
    }
}