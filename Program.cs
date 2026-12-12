using System;
using System.IO;

public static class Program
{
    public static int Main(string[] args)
    {
        if (args.Length < 2 || !Headlines.TryParseCount(args[0], out var count))
        {
            Console.Error.WriteLine("usage: headlines-cs <positive-count> <file...>");
            return 2;
        }

        var hadError = false;
        for (var index = 1; index < args.Length; index++)
        {
            var fileName = args[index];
            try
            {
                foreach (var line in Headlines.Format(fileName, count, File.ReadLines(fileName)))
                {
                    Console.WriteLine(line);
                }
            }
            catch (Exception exception) when (
                exception is IOException ||
                exception is UnauthorizedAccessException ||
                exception is ArgumentException ||
                exception is NotSupportedException)
            {
                Console.Error.WriteLine($"headlines-cs: cannot read file: {fileName}");
                hadError = true;
            }
        }

        return hadError ? 1 : 0;
    }
}
