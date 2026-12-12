using System;
using System.Collections.Generic;

public static class Headlines
{
    public static bool TryParseCount(string value, out int count)
    {
        return int.TryParse(value, out count) && count >= 1;
    }

    public static List<string> Format(string fileName, int count, IEnumerable<string> lines)
    {
        var output = new List<string> { "== " + fileName };
        var taken = 0;
        foreach (var line in lines)
        {
            if (taken == count)
            {
                break;
            }

            output.Add(line);
            taken++;
        }

        return output;
    }
}
