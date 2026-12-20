using System;
using System.Collections.Generic;
using System.Text;

public static class IdGenerator
{
    private static int counter = 0;

    public static string Next(string prefix)
    {
        counter++;

        return $"{prefix}-{counter:D3}";
    }
}
