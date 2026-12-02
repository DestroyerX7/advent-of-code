using System.Collections.Generic;
using System.Linq;
using AdventOfCode.Lib;

namespace AdventOfCode.Year2026.Day01;

[PuzzleName("Dusty Shed")]
public class Solution : Solver
{
    public override object SolvePartOne(string[] input)
    {
        Dictionary<string, int> idToCount = [];

        foreach (string id in input)
        {
            if (idToCount.TryGetValue(id, out int value))
            {
                idToCount[id] = ++value;
            }
            else
            {
                idToCount[id] = 1;
            }
        }

        return idToCount.OrderByDescending(k => k.Value).Take(3).Select(k => int.Parse(k.Key)).Aggregate((a, b) => a * b);
    }

    public override object SolvePartTwo(string[] input)
    {
        Dictionary<string, int> idToCount = [];

        foreach (string id in input)
        {
            if (idToCount.TryGetValue(id, out int value))
            {
                idToCount[id] = ++value;
            }
            else
            {
                idToCount[id] = 1;
            }
        }

        return idToCount.OrderBy(k => k.Value).Take(3).Select(k => int.Parse(k.Key)).Aggregate((a, b) => a * b);
    }
}
