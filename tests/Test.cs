using System;
using System.Collections.Generic;

public static class Test
{
    public static int Main()
    {
        try
        {
            SingleFileFirstNLines();
            MultipleFilesHaveHeaders();
            CountLargerThanFileReturnsAllLines();
            RejectsInvalidCounts();
            EmptyFileProducesHeaderOnly();
            Console.WriteLine("headlines-cs tests passed");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.Message);
            return 1;
        }
    }

    private static void SingleFileFirstNLines()
    {
        var output = Headlines.Format("sample.txt", 2, new[] { "first", "second", "third" });
        AssertSequence(output, "== sample.txt", "first", "second");
    }

    private static void MultipleFilesHaveHeaders()
    {
        var first = Headlines.Format("a.txt", 1, new[] { "a" });
        var second = Headlines.Format("b.txt", 1, new[] { "b" });
        var output = new List<string>(first);
        output.AddRange(second);
        AssertSequence(output, "== a.txt", "a", "== b.txt", "b");
    }

    private static void CountLargerThanFileReturnsAllLines()
    {
        var output = Headlines.Format("short.txt", 5, new[] { "only", "two" });
        AssertSequence(output, "== short.txt", "only", "two");
    }

    private static void RejectsInvalidCounts()
    {
        Assert(!Headlines.TryParseCount("0", out _), "zero count accepted");
        Assert(!Headlines.TryParseCount("-1", out _), "negative count accepted");
        Assert(!Headlines.TryParseCount("nope", out _), "non-numeric count accepted");
        Assert(Headlines.TryParseCount("3", out var count) && count == 3, "valid count rejected");
    }

    private static void EmptyFileProducesHeaderOnly()
    {
        var output = Headlines.Format("empty.txt", 2, Array.Empty<string>());
        AssertSequence(output, "== empty.txt");
    }

    private static void AssertSequence(IReadOnlyList<string> actual, params string[] expected)
    {
        Assert(actual.Count == expected.Length, "unexpected output line count");
        for (var index = 0; index < expected.Length; index++)
        {
            Assert(actual[index] == expected[index], "unexpected output at line " + index);
        }
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new Exception("failed: " + message);
        }
    }
}
