// Offline regression test. Compile with Parse.cs only.
using System;
using System.Collections.Generic;
using FM27MediaMod;

class DateTest
{
    static void Check(string input, string expected)
    {
        var row = Parse.Row(new List<Cell> { new Cell { Text = input }, new Cell { Text = "A twisted knee" } });
        if (row.Date != expected || Parse.NormDate(input) != (expected.Length > 0 ? expected : input))
            throw new Exception(input + " parsed as " + row.Describe());
        if (expected.Length > 0 && row.Injury != "A twisted knee")
            throw new Exception(input + " parsed as " + row.Describe());
    }

    static void Main()
    {
        Check("19/11/2028", "19/11/2028");
        Check("5/4/2028", "5/4/2028");
        Check("05/04/2028", "5/4/2028");
        Check("17-11-2028", "17/11/2028");
        Check("05-04-2028", "5/4/2028");
        Check("2028-11-19", "19/11/2028");
        Check("2028-04-05", "5/4/2028");
        Check("2028-02-29", "29/2/2028");
        Check("2027-02-29", "");
        Check("2028-13-01", "");
        Check("2028-11", "");
        Console.WriteLine("Treatment Room date tests passed.");
    }
}
